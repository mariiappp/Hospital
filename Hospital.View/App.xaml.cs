using System.Windows;
using Hospital.View.Managers;

namespace Hospital.View
{
    /// <summary>
    /// Точка входа приложения. 
    /// </summary>
    public partial class App : Application
    {
        private ViewManager? viewManager;

        /// <summary>Запуск приложения.</summary>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                viewManager = new ViewManager();
                viewManager.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка запуска", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }
    }
}