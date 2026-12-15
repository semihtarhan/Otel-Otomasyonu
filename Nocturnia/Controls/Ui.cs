using System.ComponentModel;
using Nocturnia.Helpers;
using Nocturnia.Services;
using Nocturnia.Theme;

namespace Nocturnia.Controls;


/// <summary>
/// Arayüz tarafı ortak işlemler: async çağrı ve hata mesajları, tablo bağlama, girdi yardımcıları.
/// Kontroller Designer'da oluşturulur; burada kontrol üretilmez.
/// </summary>
public static class Ui
{
    // ---- Girdi yardımcıları ------------------------------------------------------
    public static DateOnly Date(this DateTimePicker picker) => DateOnly.FromDateTime(picker.Value);

    public static DateOnly? OptionalDate(this DateTimePicker picker) =>
        picker.ShowCheckBox && !picker.Checked ? null : DateOnly.FromDateTime(picker.Value);

    /// <summary>NumericUpDown.Value aralık dışı değerde ArgumentOutOfRangeException fırlatır; değeri sınırlara çekerek atar.</summary>
    public static void SetValue(this NumericUpDown input, decimal value) =>
        input.Value = Math.Clamp(value, input.Minimum, input.Maximum);

    // ---- Tablolar -------------------------------------------------------------
    /// <summary>Satırları sıralanabilir liste olarak bağlar. Sütun başlıkları [DisplayName] özniteliğinden gelir.</summary>
    public static void Bind<T>(this DataGridView grid, IEnumerable<T> rows)
    {
        var sortColumn = grid.SortedColumn?.DataPropertyName;
        var direction = grid.SortOrder == SortOrder.Descending ? ListSortDirection.Descending : ListSortDirection.Ascending;
        var list = new SortableBindingList<T>(rows.ToList());
        grid.AutoGenerateColumns = false;   // Sütunlar Designer'da tanımlı; kayıttaki diğer özellikler sütun olarak eklenmez.
        grid.DataSource = list;
        foreach (DataGridViewColumn column in grid.Columns)
        {
            column.SortMode = DataGridViewColumnSortMode.Automatic;
            // Designer'da tanımlanan sütunlarda ValueType boştur; tip, bağlanan kaydın özelliğinden okunur.
            var type = column.ValueType ?? typeof(T).GetProperty(column.DataPropertyName ?? "")?.PropertyType;
            if (type != typeof(decimal)) continue;
            column.DefaultCellStyle.FormatProvider = Formatting.Tr;   // 1.234,56 biçimi
            if (string.IsNullOrEmpty(column.DefaultCellStyle.Format))
            {
                column.DefaultCellStyle.Format = "N2";
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }
        if (sortColumn is not null && grid.Columns.Cast<DataGridViewColumn>().FirstOrDefault(c => c.DataPropertyName == sortColumn) is { } col)
            grid.Sort(col, direction);
    }

    public static T? Selected<T>(this DataGridView grid) where T : class =>
        grid.CurrentRow?.DataBoundItem as T;

    // ---- Async çağrı ve hata yönetimi ----------------------------------------------
    /// <summary>
    /// Bir arayüz işlemini UI thread'ini kilitlemeden çalıştırır ve hataları kullanıcıya Türkçe gösterir:
    /// iş kuralı → uyarı, veritabanı bağlantısı → "Tekrar dene" seçeneği, diğer → genel mesaj + log.
    /// </summary>
    /// <returns>İşlem başarıyla tamamlandıysa true.</returns>
    public static async Task<bool> RunAsync(Control owner, Func<Task> action)
    {
        var form = owner.FindForm();
        while (true)
        {
            var previousCursor = form?.Cursor ?? Cursors.Default;
            try
            {
                if (form is not null) form.Cursor = Cursors.WaitCursor;
                await action();
                return true;
            }
            catch (Exception) when (owner.IsDisposed)
            {
                // Kullanıcı yükleme bitmeden başka ekrana geçti; kapanmış ekran için hata gösterilmez.
                return false;
            }
            catch (AuthorizationException ex)
            {
                Warn(owner, ex.Message, "Yetki yok");
                return false;
            }
            catch (BusinessException ex)
            {
                Warn(owner, ex.Message);
                return false;
            }
            catch (Exception ex) when (DbErrorClassifier.IsConnectionError(ex))
            {
                ErrorLogger.Log(ex, "Veritabanı bağlantı hatası");
                var answer = MessageBox.Show(owner,
                    "Veritabanına bağlanılamadı. PostgreSQL servisinin çalıştığını ve bağlantı ayarlarını kontrol edin.\n\nTekrar denemek ister misiniz?",
                    "Bağlantı hatası", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                if (answer != DialogResult.Retry) return false;
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex, "Beklenmeyen hata");
                MessageBox.Show(owner,
                    "Beklenmeyen bir hata oluştu. İşlem tamamlanmadı.\nTeknik ayrıntılar log dosyasına kaydedildi.",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                if (form is not null && !form.IsDisposed) form.Cursor = previousCursor;
            }
        }
    }

    public static void Warn(IWin32Window? owner, string message, string title = "Uyarı") =>
        MessageBox.Show(owner, message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void Info(IWin32Window? owner, string message, string title = "Bilgi") =>
        MessageBox.Show(owner, message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static bool Confirm(IWin32Window? owner, string message, string title = "Onay") =>
        MessageBox.Show(owner, message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
}
