using Hospital.BusinessLogical;
using Hospital.Console;
using Hospital.WinForms;
using Ninject;

namespace Hospital.Presenter
{
    /// <summary>
    /// Композиционный корень (точка сборки) приложения.
    /// Presenter — исполняемый проект, который запускается первым,
    /// создаёт модель, представление и связывает их.
    /// По умолчанию запускается WinForms-представление,
    /// с ключом <c>--console</c> — консольное.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            using IKernel kernel = new StandardKernel(new SimpleConfigModule());
            IModel model = kernel.Get<IModel>();

            bool consoleMode = args.Any(
                arg => string.Equals(arg, "--console", StringComparison.OrdinalIgnoreCase));

            if (consoleMode)
            {
                ConsoleView view = ConsoleViewStarter.CreateView();
                var presenter = new DoctorPresenter(view, model);
                ConsoleViewStarter.Start(view);
                GC.KeepAlive(presenter);
            }
            else
            {
                Form1 view = WinFormsStarter.CreateForm();
                var presenter = new DoctorPresenter(view, model);
                WinFormsStarter.StartForm(view);
                GC.KeepAlive(presenter);
            }
        }
    }
}
