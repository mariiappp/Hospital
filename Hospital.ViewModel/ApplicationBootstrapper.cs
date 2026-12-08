using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hospital.BusinessLogical;
using Hospital.ViewModel.Managers;
using Ninject;

namespace Hospital.ViewModel
{
    /// <summary>
    /// Точка сборки зависимостей для слоя ViewModel.
    /// Создаёт IoC-контейнер Ninject, получает модель и открывает главную ViewModel.
    /// </summary>
    public sealed class ApplicationBootstrapper : IDisposable
    {
        private IKernel? kernel;

        /// <summary>Создаёт модель и открывает главную ViewModel.</summary>
        /// <param name="viewModelManager">Менеджер ViewModel приложения.</param>
        public void Start(IViewModelManager viewModelManager)
        {
            kernel = new StandardKernel(new SimpleConfigModule());
            IModel model = kernel.Get<IModel>();

            viewModelManager.Open(new MainViewModel(model, viewModelManager));
        }

        /// <summary>Освобождает IoC-контейнер.</summary>
        public void Dispose()
        {
            kernel?.Dispose();
        }
    }
}