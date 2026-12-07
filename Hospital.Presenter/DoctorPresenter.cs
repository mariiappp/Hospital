using Hospital.BusinessLogical;
using Hospital.Model;
using Hospital.Shared;

namespace Hospital.Presenter
{
    /// <summary>
    /// Presenter главного представления.
    /// </summary>
    public class DoctorPresenter
    {
        private readonly IView view;
        private readonly IModel model;

        private const string IncorrectIdMessage =
            "Врач не выбран или ID указан неверно (ID — положительное целое число).";

        /// <summary>Создаёт Presenter и связывает события View и Model.</summary>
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

        private void OnAddDoctorRequested(object? sender, DoctorInputEventArgs e)
        {
            try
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
            catch (Exception ex)
            {
                view.ShowError(ex.Message);
            }
        }

        /// <summary>Пустые поля означают «оставить прежнее значение».</summary>
        private void OnUpdateDoctorRequested(object? sender, DoctorInputEventArgs e)
        {
            try
            {
                if (!TryParseId(e.Id, out int id))
                {
                    view.ShowError(IncorrectIdMessage);
                    return;
                }

                DoctorDto? existing = model.GetDoctorById(id);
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

                if (!model.UpdateDoctor(id, fullName, specialization, experience, phone, office))
                {
                    view.ShowError("Ошибка при обновлении данных.");
                    return;
                }

                view.ShowInfo("Данные врача успешно обновлены.");
                view.ClearDoctorInput();
            }
            catch (Exception ex)
            {
                view.ShowError(ex.Message);
            }
        }

        private void OnDeleteDoctorRequested(object? sender, DoctorIdEventArgs e)
        {
            try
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
            catch (Exception ex)
            {
                view.ShowError(ex.Message);
            }
        }

        /// <summary>Пользователь запросил список: берём его у модели.</summary>
        private void OnShowDoctorsRequested(object? sender, EventArgs e)
        {
            try
            {
                view.ShowDoctors(model.GetDoctors());
            }
            catch (Exception ex)
            {
                view.ShowError(ex.Message);
            }
        }

        private void OnGroupBySpecializationRequested(object? sender, EventArgs e)
        {
            try
            {
                view.ShowSpecializationGroups(model.GroupDoctorsBySpecialization());
            }
            catch (Exception ex)
            {
                view.ShowError(ex.Message);
            }
        }

        private void OnFindByExperienceRequested(object? sender, MinExperienceEventArgs e)
        {
            try
            {
                if (!TryParseExperience(e.MinExperience, out int minExperience))
                {
                    view.ShowError("Минимальный стаж должен быть целым неотрицательным числом.");
                    return;
                }

                view.ShowExperiencedDoctors(
                    minExperience,
                    model.GetDoctorsWithExperience(minExperience));
            }
            catch (Exception ex)
            {
                view.ShowError(ex.Message);
            }
        }

        /// <summary>
        /// Данные изменились: модель сама прислала актуальный список
        /// в аргументах события, повторно к модели не обращаемся.
        /// </summary>
        private void OnDataChanged(object? sender, DoctorsChangedEventArgs e)
        {
            view.ShowDoctors(e.Doctors);
        }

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
