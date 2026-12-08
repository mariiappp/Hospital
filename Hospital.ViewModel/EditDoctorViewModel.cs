using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hospital.BusinessLogical;
using Hospital.Model;
using Hospital.Shared;
using Hospital.ViewModel.Commands;
using Hospital.ViewModel.Managers;
using Hospital.ViewModel.Services;

namespace Hospital.ViewModel
{
    /// <summary>
    /// ViewModel окна добавления/изменения врача. Хранит введённые
    /// значения как текст, проверяет их валидатором и передаёт модели.
    /// </summary>
    public class EditDoctorViewModel : ViewModelBase
    {
        private readonly IModel model;
        private readonly IViewModelManager viewModelManager;
        private readonly int? doctorId;

        private string fullName = string.Empty;
        private string? selectedSpecialization;
        private string experienceText = string.Empty;
        private string phone = string.Empty;
        private string officeText = string.Empty;
        private string errorMessage = string.Empty;

        /// <summary>Создаёт ViewModel редактора.</summary>
        /// <param name="model">Модель.</param>
        /// <param name="viewModelManager">Менеджер для закрытия этой ViewModel.</param>
        /// <param name="doctor">Редактируемый врач или null, если врач добавляется.</param>
        public EditDoctorViewModel(IModel model, IViewModelManager viewModelManager, DoctorDto? doctor = null)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            this.viewModelManager = viewModelManager ?? throw new ArgumentNullException(nameof(viewModelManager));

            Specializations = DoctorSpecializations.All;

            if (doctor == null)
            {
                Title = "Добавление врача";
            }
            else
            {
                doctorId = doctor.Id;
                Title = "Изменение данных врача";
                fullName = doctor.FullName;
                selectedSpecialization = doctor.Specialization;
                experienceText = doctor.Experience.ToString();
                phone = doctor.Phone;
                officeText = doctor.Office.ToString();
            }

            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(Cancel);
        }

        /// <summary>Вызывается после успешного сохранения; передаёт текст сообщения.</summary>
        public event Action<string>? Saved;

        /// <inheritdoc/>
        public override ViewModelKind Kind => ViewModelKind.EditDoctor;

        /// <summary>Заголовок окна.</summary>
        public string Title { get; }

        /// <summary>Допустимые специализации (справочник из модели).</summary>
        public IReadOnlyList<string> Specializations { get; }

        /// <summary>ФИО врача.</summary>
        public string FullName
        {
            get => fullName;
            set => SetField(ref fullName, value);
        }

        /// <summary>Выбранная специализация.</summary>
        public string? SelectedSpecialization
        {
            get => selectedSpecialization;
            set => SetField(ref selectedSpecialization, value);
        }

        /// <summary>Стаж (текст, как ввёл пользователь).</summary>
        public string ExperienceText
        {
            get => experienceText;
            set => SetField(ref experienceText, value);
        }

        /// <summary>Телефон врача.</summary>
        public string Phone
        {
            get => phone;
            set => SetField(ref phone, value);
        }

        /// <summary>Номер кабинета (текст, как ввёл пользователь).</summary>
        public string OfficeText
        {
            get => officeText;
            set => SetField(ref officeText, value);
        }

        /// <summary>Сообщение об ошибке ввода.</summary>
        public string ErrorMessage
        {
            get => errorMessage;
            private set => SetField(ref errorMessage, value);
        }

        /// <summary>Команда «Сохранить».</summary>
        public RelayCommand SaveCommand { get; }

        /// <summary>Команда «Отмена».</summary>
        public RelayCommand CancelCommand { get; }

        private void Save()
        {
            DoctorValidationResult result = DoctorInputValidator.Validate(
                FullName, SelectedSpecialization, ExperienceText, Phone, OfficeText);

            if (result.Doctor == null)
            {
                ErrorMessage = result.Error ?? "Некорректные данные.";
                return;
            }

            DoctorDto doctor = result.Doctor;

            try
            {
                string message;

                if (doctorId == null)
                {
                    model.CreateDoctor(
                        doctor.FullName, doctor.Specialization, doctor.Experience,
                        doctor.Phone, doctor.Office);
                    message = "Врач успешно добавлен.";
                }
                else
                {
                    if (!model.UpdateDoctor(
                            doctorId.Value, doctor.FullName, doctor.Specialization,
                            doctor.Experience, doctor.Phone, doctor.Office))
                    {
                        ErrorMessage = "Ошибка при обновлении данных.";
                        return;
                    }

                    message = "Данные врача успешно обновлены.";
                }

                Saved?.Invoke(message);
                viewModelManager.Close(this);
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private void Cancel()
        {
            viewModelManager.Close(this);
        }
    }
}