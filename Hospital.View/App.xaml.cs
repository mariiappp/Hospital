using System.Configuration;
using System.Data;
using System.Windows;
using System.Windows;
using Hospital.View.Managers;
using Hospital.View.Views;
using Hospital.ViewModel;
using Hospital.ViewModel.Managers;

namespace Hospital.View
{
    /// <summary>
    /// Точка входа приложения. Создаёт менеджеры и запускает главную ViewModel.
    /// </summary>
    public partial class App : Application
    {
        private ApplicationBootstrapper? bootstrapper;
        private ViewManager? viewManager;

        /// <summary>Запуск приложения.</summary>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var viewModelManager = new ViewModelManager();

            viewManager = new ViewManager(viewModelManager);
            viewManager.Register(ViewModelKind.Main, () => new MainWindow());
            viewManager.Register(ViewModelKind.EditDoctor, () => new EditDoctorWindow());
            viewManager.Register(ViewModelKind.SpecializationReport, () => new SpecializationReportWindow());
            viewManager.Register(ViewModelKind.ExperiencedReport, () => new ExperiencedReportWindow());

            try
            {
                bootstrapper = new ApplicationBootstrapper();
                bootstrapper.Start(viewModelManager);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка запуска", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }

        /// <summary>Освобождение ресурсов при выходе.</summary>
        protected override void OnExit(ExitEventArgs e)
        {
            bootstrapper?.Dispose();
            base.OnExit(e);
        }
    }
}
