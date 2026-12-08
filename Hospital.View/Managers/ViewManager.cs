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
    /// Менеджер видов. Сам создаёт менеджер ViewModel,
    /// знает соответствие «вид ViewModel - окно» и по событию менеджера ViewModel создаёт окно.
    /// </summary>
    public sealed class ViewManager
    {
        private readonly IViewModelManager viewModelManager;
        private readonly Dictionary<ViewModelKind, Func<ViewBase>> factories = new();
        private readonly Dictionary<ViewModelBase, ViewBase> viewByViewModel = new();

        /// <summary>Создаёт менеджер ViewModel, регистрирует окна и подписывается на его события.</summary>
        public ViewManager()
        {
            viewModelManager = new ViewModelManager();
            viewModelManager.ViewModelOpened += ShowView;
            viewModelManager.ViewModelClosed += CloseView;

            RegisterViews();
        }

        /// <summary>Запускает приложение</summary>
        public void Start()
        {
            viewModelManager.OpenMain();
        }

        /// <summary>Единое соответствие видов ViewModel классам окон.</summary>
        private void RegisterViews()
        {
            factories[ViewModelKind.Main] = () => new MainWindow();
            factories[ViewModelKind.EditDoctor] = () => new EditDoctorWindow();
            factories[ViewModelKind.SpecializationReport] = () => new SpecializationReportWindow();
            factories[ViewModelKind.ExperiencedReport] = () => new ExperiencedReportWindow();
        }

        /// <summary>
        /// Единственный метод создания View: создаёт окно для ViewModel,
        /// назначает DataContext и показывает его.
        /// </summary>
        /// <param name="viewModel">ViewModel, для которой нужно окно.</param>
        private void ShowView(ViewModelBase viewModel)
        {
            if (!factories.TryGetValue(viewModel.Kind, out Func<ViewBase>? factory))
                throw new InvalidOperationException($"Для вида {viewModel.Kind} не зарегистрировано окно.");

            ViewBase view = factory();
            view.DataContext = viewModel;
            view.Closed += (_, _) => OnClosedByUser(viewModel);

            viewByViewModel.Add(viewModel, view);

            Window? owner = Application.Current?.MainWindow;
            if (owner != null && !ReferenceEquals(owner, view) && owner.IsVisible)
                view.Owner = owner;

            view.Show();
        }

        /// <summary>ViewModel закрыта программно.</summary>
        private void CloseView(ViewModelBase viewModel)
        {
            if (viewByViewModel.Remove(viewModel, out ViewBase? view))
                view.Close();
        }

        /// <summary>Окно закрыто пользователем, сообщаем менеджеру ViewModel.</summary>
        private void OnClosedByUser(ViewModelBase viewModel)
        {
            if (viewByViewModel.Remove(viewModel))
                viewModelManager.Close(viewModel);
        }
    }
}