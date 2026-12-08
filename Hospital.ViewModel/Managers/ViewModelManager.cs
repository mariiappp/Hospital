using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hospital.BusinessLogical;
using Hospital.Shared;
using Ninject;

namespace Hospital.ViewModel.Managers
{
    /// <summary>
    /// Реализация менеджера ViewModel. Создаёт все ViewModel приложения,
    /// получает модель через IoC-контейнер Ninject и хранит список открытых ViewModel.
    /// </summary>
    public class ViewModelManager : IViewModelManager
    {
        private readonly IModel model;
        private readonly List<ViewModelBase> openedViewModels = new();

        /// <summary>Создаёт менеджер и получает модель из контейнера Ninject.</summary>
        public ViewModelManager()
        {
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            model = kernel.Get<IModel>();
        }

        public event Action<ViewModelBase>? ViewModelOpened;

        public event Action<ViewModelBase>? ViewModelClosed;

        public void OpenMain()
        {
            Open(new MainViewModel(model, this));
        }

        public void OpenEditDoctor(DoctorDto? doctor, Action<string> onSaved)
        {
            var viewModel = new EditDoctorViewModel(model, this, doctor);
            viewModel.Saved += onSaved;
            Open(viewModel);
        }

        public void OpenSpecializationReport()
        {
            Open(new SpecializationReportViewModel(model.GroupDoctorsBySpecialization()));
        }

        public void OpenExperiencedReport(int minExperience)
        {
            Open(new ExperiencedDoctorsViewModel(
                minExperience,
                model.GetDoctorsWithExperience(minExperience)));
        }

        public void Close(ViewModelBase viewModel)
        {
            ArgumentNullException.ThrowIfNull(viewModel);

            if (!openedViewModels.Remove(viewModel))
                return;

            viewModel.OnClosed();
            ViewModelClosed?.Invoke(viewModel);
        }

        /// <summary>Инициализирует ViewModel и просит ViewManager показать для неё окно.</summary>
        private void Open(ViewModelBase viewModel)
        {
            viewModel.Initialize();
            openedViewModels.Add(viewModel);
            ViewModelOpened?.Invoke(viewModel);
        }
    }
}