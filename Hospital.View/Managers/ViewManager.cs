using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Hospital.View.Views;
using Hospital.ViewModel;
using Hospital.ViewModel.Managers;

namespace Hospital.View.Managers
{
    /// <summary>
    /// Менеджер видов. Слушает ViewModelManager и по его
    /// событиям создаёт окно для ViewModel, назначает DataContext и закрывает
    /// окно вместе с ViewModel.
    /// </summary>
    public class ViewManager
    {
        private readonly IViewModelManager viewModelManager;
        private readonly Dictionary<ViewModelKind, Func<ViewBase>> factories = new();

        private readonly Dictionary<ViewModelBase, ViewBase> viewByViewModel = new();

        /// <summary>Создаёт менеджер и подписывается на события менеджера ViewModel.</summary>
        /// <param name="viewModelManager">Менеджер ViewModel.</param>
        public ViewManager(IViewModelManager viewModelManager)
        {
            this.viewModelManager = viewModelManager ?? throw new ArgumentNullException(nameof(viewModelManager));

            this.viewModelManager.ViewModelOpened += OnViewModelOpened;
            this.viewModelManager.ViewModelClosed += OnViewModelClosed;
        }

        /// <summary>
        /// Регистрирует фабрику окна для вида. 
        /// </summary>
        /// <param name="kind">Вид окна.</param>
        /// <param name="factory">Функция создания окна.</param>
        public void Register(ViewModelKind kind, Func<ViewBase> factory)
        {
            factories[kind] = factory;
        }

        private void OnViewModelOpened(ViewModelBase viewModel)
        {
            if (!factories.TryGetValue(viewModel.Kind, out Func<ViewBase>? factory))
                throw new InvalidOperationException($"Для вида {viewModel.Kind} не зарегистрировано окно.");

            ViewBase view = factory();
            view.DataContext = viewModel;
            view.Closed += (_, _) => OnViewClosedByUser(viewModel);

            viewByViewModel.Add(viewModel, view);

            Window? owner = Application.Current?.MainWindow;
            if (owner != null && !ReferenceEquals(owner, view) && owner.IsVisible)
                view.Owner = owner;

            view.Show();
        }

        /// <summary>ViewModel закрыта программно: закрываем её окно.</summary>
        private void OnViewModelClosed(ViewModelBase viewModel)
        {
            if (viewByViewModel.Remove(viewModel, out ViewBase? view))
                view.Close();
        }

        /// <summary>Окно закрыто пользователем: сообщаем менеджеру ViewModel.</summary>
        private void OnViewClosedByUser(ViewModelBase viewModel)
        {
            if (viewByViewModel.Remove(viewModel))
                viewModelManager.Close(viewModel);
        }
    }
}
