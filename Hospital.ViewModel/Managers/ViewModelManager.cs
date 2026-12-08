using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.ViewModel.Managers
{
    /// <summary>
    /// Реализация менеджера ViewModel. Хранит список открытых ViewModel
    /// и ничего не знает о WPF.
    /// </summary>
    public class ViewModelManager : IViewModelManager
    {
        private readonly List<ViewModelBase> openedViewModels = new();

        public event Action<ViewModelBase>? ViewModelOpened;

        public event Action<ViewModelBase>? ViewModelClosed;

        public void Open(ViewModelBase viewModel)
        {
            ArgumentNullException.ThrowIfNull(viewModel);

            if (openedViewModels.Contains(viewModel))
                return;

            viewModel.Initialize();
            openedViewModels.Add(viewModel);
            ViewModelOpened?.Invoke(viewModel);
        }

        public void Close(ViewModelBase viewModel)
        {
            ArgumentNullException.ThrowIfNull(viewModel);

            if (!openedViewModels.Remove(viewModel))
                return;

            viewModel.OnClosed();
            ViewModelClosed?.Invoke(viewModel);
        }
    }
}