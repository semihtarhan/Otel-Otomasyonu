using Nocturnia.Controls;
using Nocturnia.Data.Database;
using Nocturnia.Forms.Auth;
using Nocturnia.Forms.Shells;
using Nocturnia.Helpers;
using Nocturnia.Services;

namespace Nocturnia;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Thread.CurrentThread.CurrentCulture = Formatting.Tr;
        Thread.CurrentThread.CurrentUICulture = Formatting.Tr;

        // Yakalanmamış hatalar: uygulama kullanıcıya stack trace göstermeden loglar.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => HandleFatal(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) => { if (e.ExceptionObject is Exception ex) ErrorLogger.Log(ex, "UnhandledException"); };

        string connectionString;
        try
        {
            connectionString = AppConfig.LoadConnectionString();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Yapılandırma eksik", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var db = new DbConnectionFactory(connectionString);
        var services = new AppServices(db);
        try
        {
            // Giriş → rol bazlı Shell → çıkış yapılırsa tekrar giriş ekranı.
            while (true)
            {
                using (var auth = new AuthForm(services))
                {
                    if (auth.ShowDialog() != DialogResult.OK) break;
                }

                bool logout;
                if (services.Session.IsGuest)
                {
                    using var shell = new GuestShellForm(services);
                    Application.Run(shell);
                    logout = shell.LogoutRequested;
                }
                else
                {
                    using var shell = new StaffShellForm(services);
                    Application.Run(shell);
                    logout = shell.LogoutRequested;
                }
                services.Auth.Logout();
                if (!logout) break;
            }
        }
        finally
        {
            db.DisposeAsync().AsTask().GetAwaiter().GetResult();
        }
    }

    private static void HandleFatal(Exception ex)
    {
        ErrorLogger.Log(ex, "ThreadException");
        if (ex is BusinessException business)
        {
            Ui.Warn(null, business.Message);
            return;
        }
        MessageBox.Show("Beklenmeyen bir hata oluştu. Ayrıntılar log dosyasına kaydedildi.", "Hata",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
