using Nocturnia.Data.Database;
using Nocturnia.Services;
using Npgsql;

namespace Nocturnia.ScenarioTests;

/// <summary>Her senaryodan önce veritabanını sıfırlar, sonuçları toplar ve Markdown rapor yazar.</summary>
public sealed class ScenarioRunner(string connectionString)
{
    private readonly List<(int No, string Title, bool Passed, List<string> Lines)> _results = [];

    public async Task EnsureDatabaseAsync()
    {
        var builder = new NpgsqlConnectionStringBuilder(connectionString);
        var dbName = builder.Database!;
        builder.Database = "postgres";
        await using var admin = new NpgsqlConnection(builder.ConnectionString);
        await admin.OpenAsync();
        await using var check = new NpgsqlCommand("SELECT 1 FROM pg_database WHERE datname = @n", admin);
        check.Parameters.AddWithValue("n", dbName);
        if (await check.ExecuteScalarAsync() is null)
        {
            await using var create = new NpgsqlCommand($"CREATE DATABASE \"{dbName.Replace("\"", "")}\"", admin);
            await create.ExecuteNonQueryAsync();
        }
    }

    private async Task ResetDatabaseAsync()
    {
        var sqlDir = Path.Combine(AppContext.BaseDirectory, "SQL");
        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();
        foreach (var file in new[] { "schema.sql", "seed.sql" })
        {
            await using var cmd = new NpgsqlCommand(await File.ReadAllTextAsync(Path.Combine(sqlDir, file)), conn);
            await cmd.ExecuteNonQueryAsync();
        }
    }

    public async Task Run(int no, string title, Func<TestContext, Task> scenario)
    {
        await ResetDatabaseAsync();
        await using var db = new DbConnectionFactory(connectionString);
        var ctx = new TestContext(db, connectionString);
        var passed = true;
        try
        {
            await scenario(ctx);
            passed = ctx.Lines.All(l => l.StartsWith("✔"));
        }
        catch (Exception ex)
        {
            passed = false;
            ctx.Lines.Add($"✘ beklenmeyen hata: {ex.GetType().Name}: {ex.Message}");
        }
        _results.Add((no, title, passed, ctx.Lines));
        Console.ForegroundColor = passed ? ConsoleColor.Green : ConsoleColor.Red;
        Console.WriteLine($"{(passed ? "GEÇTİ " : "KALDI ")} #{no:00} {title}");
        Console.ResetColor();
        foreach (var line in ctx.Lines) Console.WriteLine("        " + line);
    }

    public int Summarize()
    {
        var passed = _results.Count(r => r.Passed);
        Console.WriteLine();
        Console.WriteLine($"Sonuç: {passed}/{_results.Count} senaryo geçti.");

        var md = new System.Text.StringBuilder();
        md.AppendLine("# Nocturnia - Test Senaryosu Sonuçları");
        md.AppendLine();
        md.AppendLine($"Çalıştırma: {DateTime.Now:dd.MM.yyyy HH:mm} · Sonuç: **{passed}/{_results.Count} geçti**");
        md.AppendLine();
        md.AppendLine("Her senaryo, `schema.sql` + `seed.sql` ile sıfırlanmış gerçek bir PostgreSQL veritabanında, uygulamanın Service katmanı üzerinden çalıştırıldı.");
        md.AppendLine();
        md.AppendLine("| # | Senaryo | Sonuç |");
        md.AppendLine("| --- | --- | --- |");
        foreach (var r in _results)
            md.AppendLine($"| {r.No} | {r.Title} | {(r.Passed ? "Geçti" : "Kaldı")} |");
        md.AppendLine();
        md.AppendLine("## Ayrıntılar");
        foreach (var r in _results)
        {
            md.AppendLine();
            md.AppendLine($"### {r.No}. {r.Title}");
            md.AppendLine();
            foreach (var line in r.Lines) md.AppendLine($"- {line}");
        }
        var outFile = Path.Combine(Directory.GetCurrentDirectory(), "test-results.md");
        File.WriteAllText(outFile, md.ToString());
        Console.WriteLine($"Rapor: {outFile}");
        return passed == _results.Count ? 0 : 1;
    }
}

/// <summary>Bir senaryonun yardımcıları: kullanıcı oturumu, doğrulamalar ve doğrudan SQL okuma.</summary>
public sealed class TestContext(DbConnectionFactory db, string connectionString)
{
    public List<string> Lines { get; } = [];

    public AppServices NewServices() => new(db);

    public async Task<AppServices> LoginAsync(string email, string password)
    {
        var services = new AppServices(db);
        await services.Auth.LoginAsync(email, password);
        return services;
    }

    public void Assert(bool condition, string description) =>
        Lines.Add((condition ? "✔ " : "✘ ") + description);

    public async Task ExpectBusinessError(Func<Task> action, string description)
    {
        try
        {
            await action();
            Lines.Add($"✘ {description} (hata bekleniyordu, işlem başarılı oldu)");
        }
        catch (AuthorizationException ex) { Lines.Add($"✘ {description} (iş hatası yerine yetki hatası: {ex.Message})"); }
        catch (BusinessException ex) { Lines.Add($"✔ {description} → \"{ex.Message}\""); }
    }

    public async Task ExpectAuthError(Func<Task> action, string description)
    {
        try
        {
            await action();
            Lines.Add($"✘ {description} (yetki hatası bekleniyordu)");
        }
        catch (AuthorizationException ex) { Lines.Add($"✔ {description} → \"{ex.Message}\""); }
        catch (BusinessException ex) { Lines.Add($"✘ {description} (yetki yerine iş hatası: {ex.Message})"); }
    }

    public async Task ExpectAnyError(Func<Task> action, string description)
    {
        try
        {
            await action();
            Lines.Add($"✘ {description} (hata bekleniyordu)");
        }
        catch (Exception ex) { Lines.Add($"✔ {description} → {ex.GetType().Name}"); }
    }

    public async Task ExpectDbError(string sql, string description)
    {
        try
        {
            await ExecAsync(sql);
            Lines.Add($"✘ {description} (veritabanı kaydı kabul etti)");
        }
        catch (PostgresException ex) { Lines.Add($"✔ {description} → {ex.SqlState} {ex.ConstraintName}"); }
    }

    public async Task ExecAsync(string sql)
    {
        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<T> ScalarAsync<T>(string sql)
    {
        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        var value = await cmd.ExecuteScalarAsync();
        return value is T typed ? typed : (T)Convert.ChangeType(value!, typeof(T));
    }

    public Task<long> RoomIdAsync(string number) => ScalarAsync<long>($"SELECT id FROM rooms WHERE room_number = '{number}'");
    public Task<long> GuestIdAsync(string email) => ScalarAsync<long>($"SELECT id FROM guests WHERE email = '{email}'");
    public Task<long> InHouseFolioIdAsync() => ScalarAsync<long>(
        "SELECT f.id FROM folios f JOIN reservations r ON r.id = f.reservation_id WHERE r.status = 'CheckedIn' AND f.status = 'Open' ORDER BY f.id LIMIT 1");
}
