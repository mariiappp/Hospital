using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using Hospital.BusinessLogical;
using Hospital.Shared;
using Hospital.ViewModel.Commands;
using Hospital.ViewModel.Managers;
using Hospital.ViewModel.Services;

namespace Hospital.ViewModel
{
    /// <summary>
    /// ViewModel главного окна: список врачей, добавление, изменение, удаление
    /// и вызов отчётов. Работает с DTO, а с моделью общается через IModel.
    /// О виде ничего не знает: новые окна открывает через IViewModelManager.
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private readonly IModel model;
        private readonly IViewModelManager viewModelManager;

        private DoctorDto? selectedDoctor;
        private string minExperienceText = "10";
        private bool isTableVisible = true;
        private string statusMessage = string.Empty;
        private bool isStatusError;

        /// <summary>Создаёт ViewModel главного окна.</summary>
        /// <param name="model">Модель, зависимость от абстракции.</param>
        /// <param name="viewModelManager">Менеджер для открытия других ViewModel.</param>
        public MainViewModel(IModel model, IViewModelManager viewModelManager)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            this.viewModelManager = viewModelManager ?? throw new ArgumentNullException(nameof(viewModelManager));

            Doctors = new BindingList<DoctorDto>();

            AddCommand = new RelayCommand(AddDoctor);
            EditCommand = new RelayCommand(EditDoctor, () => SelectedDoctor != null);
            DeleteCommand = new RelayCommand(DeleteDoctor, () => SelectedDoctor != null);
            ToggleTableCommand = new RelayCommand(ToggleTable);
            ShowGroupsCommand = new RelayCommand(ShowGroups);
            FindExperiencedCommand = new RelayCommand(FindExperienced);

            this.model.DataChanged += OnDataChanged;
        }

        /// <inheritdoc/>
        public override ViewModelKind Kind => ViewModelKind.Main;

        /// <summary>Врачи, отображаемые в таблице (BindingList из DTO).</summary>
        public BindingList<DoctorDto> Doctors { get; }

        /// <summary>Врач, выбранный в таблице.</summary>
        public DoctorDto? SelectedDoctor
        {
            get => selectedDoctor;
            set
            {
                if (SetField(ref selectedDoctor, value))
                {
                    EditCommand.RaiseCanExecuteChanged();
                    DeleteCommand.RaiseCanExecuteChanged();
                }
            }
        }

        /// <summary>Введённый минимальный стаж для поиска (текст, как ввёл пользователь).</summary>
        public string MinExperienceText
        {
            get => minExperienceText;
            set => SetField(ref minExperienceText, value);
        }

        /// <summary>Показана ли таблица врачей.</summary>
        public bool IsTableVisible
        {
            get => isTableVisible;
            private set
            {
                if (SetField(ref isTableVisible, value))
                    OnPropertyChanged(nameof(ToggleTableText));
            }
        }

        /// <summary>Подпись кнопки показа/скрытия таблицы.</summary>
        public string ToggleTableText => IsTableVisible ? "Скрыть таблицу" : "Показать таблицу";

        /// <summary>Сообщение в строке состояния.</summary>
        public string StatusMessage
        {
            get => statusMessage;
            private set => SetField(ref statusMessage, value);
        }

        /// <summary>Является ли сообщение в строке состояния ошибкой (для окраски в View).</summary>
        public bool IsStatusError
        {
            get => isStatusError;
            private set => SetField(ref isStatusError, value);
        }

        /// <summary>Команда «Добавить».</summary>
        public RelayCommand AddCommand { get; }

        /// <summary>Команда «Изменить».</summary>
        public RelayCommand EditCommand { get; }

        /// <summary>Команда «Удалить».</summary>
        public RelayCommand DeleteCommand { get; }

        /// <summary>Команда «Показать/скрыть таблицу».</summary>
        public RelayCommand ToggleTableCommand { get; }

        /// <summary>Команда «Группировать по специализации».</summary>
        public RelayCommand ShowGroupsCommand { get; }

        /// <summary>Команда «Найти опытных».</summary>
        public RelayCommand FindExperiencedCommand { get; }

        /// <summary>Загружает врачей из модели.</summary>
        public override void Initialize()
        {
            try
            {
                DoctorListSynchronizer.Synchronize(Doctors, model.GetDoctors());
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        /// <summary>Отписывается от событий модели.</summary>
        public override void OnClosed()
        {
            model.DataChanged -= OnDataChanged;
        }

        /// <summary>
        /// Модель сообщила об изменении данных: синхронизируем список
        /// с актуальными данными из аргументов события.
        /// </summary>
        private void OnDataChanged(object? sender, DoctorsChangedEventArgs e)
        {
            DoctorListSynchronizer.Synchronize(Doctors, e.Doctors);
        }

        private void AddDoctor()
        {
            OpenEditor(null);
        }

        private void EditDoctor()
        {
            if (SelectedDoctor != null)
                OpenEditor(SelectedDoctor);
        }

        private void OpenEditor(DoctorDto? doctor)
        {
            var editor = new EditDoctorViewModel(model, viewModelManager, doctor);
            editor.Saved += ShowInfo;
            viewModelManager.Open(editor);
        }

        private void DeleteDoctor()
        {
            if (SelectedDoctor == null)
                return;

            try
            {
                if (model.DeleteDoctor(SelectedDoctor.Id))
                    ShowInfo("Врач успешно удалён.");
                else
                    ShowError("Врач с таким ID не найден.");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void ToggleTable()
        {
            IsTableVisible = !IsTableVisible;
        }

        private void ShowGroups()
        {
            try
            {
                viewModelManager.Open(
                    new SpecializationReportViewModel(model.GroupDoctorsBySpecialization()));
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void FindExperienced()
        {
            if (!DoctorInputValidator.TryParseExperience(MinExperienceText, out int minExperience))
            {
                ShowError("Минимальный стаж должен быть целым неотрицательным числом.");
                return;
            }

            try
            {
                viewModelManager.Open(new ExperiencedDoctorsViewModel(
                    minExperience,
                    model.GetDoctorsWithExperience(minExperience)));
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void ShowInfo(string message)
        {
            StatusMessage = message;
            IsStatusError = false;
        }

        private void ShowError(string message)
        {
            StatusMessage = message;
            IsStatusError = true;
        }
    }
}