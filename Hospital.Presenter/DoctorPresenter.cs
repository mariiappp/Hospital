using Hospital.BusinessLogical;
using Hospital.Model;
using Hospital.Shared;

namespace Hospital.Presenter
{
    /// <summary>
    /// Presenter главного представления.
    /// Подписан на события View, проверяет введённые данные,
    /// вызывает бизнес-логику через абстракцию <see cref="IModel"/>
    /// и перерисовывает View через методы <see cref="IView"/>.
    /// Слушает событие модели <see cref="IModel.DataChanged"/>.
    /// </summary>
    public class DoctorPresenter
    {
        private readonly IView view;
        private readonly IModel model;

        /// <summary>
        /// Создаёт Presenter и связывает события View и Model.
        /// </summary>
        /// <param name="view">Представление, которым управляет Presenter.</param>
        /// <param name="model">Бизнес-логика приложения.</param>
        public DoctorPresenter(IView view, IModel model)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.model = model ?? throw new ArgumentNullException(nameof(model));

            view.AddDoctorRequested += OnAddDoctorRequested;
            view.UpdateDoctorRequested += OnUpdateDoctorRequested;
            view.DeleteDoctorRequested += OnDeleteDoctorRequested;
            view.ShowDoctorsRequested += OnShowDoctorsRequested;
            view.GroupBySpecializationRequested += OnGroupBySpecializationRequested;
            view.FindByExperienceRequested += OnFindByExperienceRequested;

            model.DataChanged += OnDataChanged;

            view.SetSpecializations(DoctorSpecializations.All);
        }

        /// <summary>
        /// Обработка запроса на добавление врача: проверка данных
        /// и вызов бизнес-логики.
        /// </summary>
        private void OnAddDoctorRequested(object? sender, DoctorInputEventArgs e)
        {
            string fullName = e.FullName.Trim();
            if (fullName.Length == 0)
            {
                view.ShowError("Введите ФИО врача.");
                return;
            }

            string specialization = e.Specialization.Trim();
            if (!DoctorSpecializations.IsValid(specialization))
            {
                view.ShowError("Выберите специализацию из списка.");
                return;
            }

            if (!TryParseExperience(e.Experience, out int experience))
            {
                view.ShowError("Стаж должен быть целым неотрицательным числом.");
                return;
            }

            string phone = e.Phone.Trim();
            if (phone.Length == 0)
            {
                view.ShowError("Введите телефон.");
                return;
            }

            if (!TryParseOffice(e.Office, out int office))
            {
                view.ShowError("Номер кабинета должен быть положительным числом.");
                return;
            }

            model.CreateDoctor(fullName, specialization, experience, phone, office);

            view.ShowInfo("Врач успешно добавлен.");
            view.ClearDoctorInput();
        }

        /// <summary>
        /// Обработка запроса на изменение врача.
        /// Пустые поля означают «оставить прежнее значение».
        /// </summary>
        private void OnUpdateDoctorRequested(object? sender, DoctorInputEventArgs e)
        {
            if (!TryParseId(e.Id, out int id))
            {
                view.ShowError(IncorrectIdMessage);
                return;
            }

            Doctor? existing = model.GetDoctorById(id);
            if (existing == null)
            {
                view.ShowError("Врач с таким ID не найден.");
                return;
            }

            string fullName = string.IsNullOrWhiteSpace(e.FullName)
                ? existing.FullName
                : e.FullName.Trim();

            string specialization = string.IsNullOrWhiteSpace(e.Specialization)
                ? existing.Specialization
                : e.Specialization.Trim();
            if (!DoctorSpecializations.IsValid(specialization))
            {
                view.ShowError("Выберите специализацию из списка.");
                return;
            }

            int experience = existing.Experience;
            if (!string.IsNullOrWhiteSpace(e.Experience)
                && !TryParseExperience(e.Experience, out experience))
            {
                view.ShowError("Стаж должен быть целым неотрицательным числом.");
                return;
            }

            string phone = string.IsNullOrWhiteSpace(e.Phone)
                ? existing.Phone
                : e.Phone.Trim();

            int office = existing.Office;
            if (!string.IsNullOrWhiteSpace(e.Office)
                && !TryParseOffice(e.Office, out office))
            {
                view.ShowError("Номер кабинета должен быть положительным числом.");
                return;
            }

            var updated = new Doctor
            {
                Id = id,
                FullName = fullName,
                Specialization = specialization,
                Experience = experience,
                Phone = phone,
                Office = office
            };

            if (!model.UpdateDoctor(updated))
            {
                view.ShowError("Ошибка при обновлении данных.");
                return;
            }

            view.ShowInfo("Данные врача успешно обновлены.");
            view.ClearDoctorInput();
        }

        /// <summary>
        /// Обработка запроса на удаление врача.
        /// </summary>
        private void OnDeleteDoctorRequested(object? sender, DoctorIdEventArgs e)
        {
            if (!TryParseId(e.Id, out int id))
            {
                view.ShowError(IncorrectIdMessage);
                return;
            }

            if (!model.DeleteDoctor(id))
            {
                view.ShowError("Врач с таким ID не найден.");
                return;
            }

            view.ShowInfo("Врач успешно удалён.");
            view.ClearDoctorInput();
        }

        /// <summary>
        /// Обработка запроса на вывод списка врачей.
        /// </summary>
        private void OnShowDoctorsRequested(object? sender, EventArgs e)
        {
            RefreshDoctors();
        }

        /// <summary>
        /// Обработка запроса на группировку врачей по специализации.
        /// Domain-объекты преобразуются в DTO.
        /// </summary>
        private void OnGroupBySpecializationRequested(object? sender, EventArgs e)
        {
            List<SpecializationGroupDto> groups = model
                .GroupDoctorsBySpecialization()
                .OrderBy(pair => pair.Key)
                .Select(pair => new SpecializationGroupDto(
                    pair.Key,
                    pair.Value.Select(ToDto).OrderBy(d => d.Id).ToList()))
                .ToList();

            view.ShowSpecializationGroups(groups);
        }

        /// <summary>
        /// Обработка запроса на поиск врачей по минимальному стажу.
        /// </summary>
        private void OnFindByExperienceRequested(object? sender, MinExperienceEventArgs e)
        {
            if (!TryParseExperience(e.MinExperience, out int minExperience))
            {
                view.ShowError("Минимальный стаж должен быть целым неотрицательным числом.");
                return;
            }

            List<DoctorDto> doctors = model
                .GetDoctorsWithExperience(minExperience)
                .Select(ToDto)
                .OrderBy(d => d.Id)
                .ToList();

            view.ShowExperiencedDoctors(minExperience, doctors);
        }

        /// <summary>
        /// Реакция на событие модели: данные изменились,
        /// нужно перерисовать View.
        /// </summary>
        private void OnDataChanged(object? sender, EventArgs e)
        {
            RefreshDoctors();
        }

        /// <summary>
        /// Запрашивает данные у модели, преобразует их в DTO
        /// и передаёт View.
        /// </summary>
        private void RefreshDoctors()
        {
            List<DoctorDto> doctors = model
                .GetDoctors()
                .Select(ToDto)
                .OrderBy(d => d.Id)
                .ToList();

            view.ShowDoctors(doctors);
        }

        /// <summary>
        /// Преобразует доменный объект врача в DTO для View.
        /// </summary>
        private static DoctorDto ToDto(Doctor doctor)
        {
            return new DoctorDto
            {
                Id = doctor.Id,
                FullName = doctor.FullName,
                Specialization = doctor.Specialization,
                Experience = doctor.Experience,
                Phone = doctor.Phone,
                Office = doctor.Office
            };
        }

        private const string IncorrectIdMessage =
            "Врач не выбран или ID указан неверно (ID — положительное целое число).";

        private static bool TryParseId(string value, out int id)
        {
            return int.TryParse(value, out id) && id > 0;
        }

        private static bool TryParseExperience(string value, out int experience)
        {
            return int.TryParse(value, out experience) && experience >= 0;
        }

        private static bool TryParseOffice(string value, out int office)
        {
            return int.TryParse(value, out office) && office > 0;
        }
    }
}
