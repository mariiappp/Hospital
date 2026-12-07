using Hospital.Shared;
using System;
using System.Collections.Generic;

namespace Hospital.BusinessLogical
{
    /// <summary>
    /// Контракт модели (Model + Business Logic) для Presenter'а.
    /// Presenter работает только с этой абстракцией (принцип DIP).
    /// Данные наружу отдаются в виде DTO.
    /// </summary>
    public interface IModel
    {
        /// <summary>
        /// Возникает после успешного изменения данных врачей.
        /// В аргументах передаётся актуальный список врачей.
        /// </summary>
        event EventHandler<DoctorsChangedEventArgs>? DataChanged;

        /// <summary>Добавить нового врача.</summary>
        void CreateDoctor(
            string fullName,
            string specialization,
            int experience,
            string phone,
            int office);

        /// <summary>Получить список всех врачей.</summary>
        IReadOnlyList<DoctorDto> GetDoctors();

        /// <summary>Получить врача по идентификатору или null, если не найден.</summary>
        DoctorDto? GetDoctorById(int id);

        /// <summary>Удалить врача. True, если врач найден и удалён.</summary>
        bool DeleteDoctor(int id);

        /// <summary>Обновить данные врача. True, если врач найден и обновлён.</summary>
        bool UpdateDoctor(
            int id,
            string fullName,
            string specialization,
            int experience,
            string phone,
            int office);

        /// <summary>Сгруппировать врачей по специализации.</summary>
        IReadOnlyList<SpecializationGroupDto> GroupDoctorsBySpecialization();

        /// <summary>Получить врачей со стажем не меньше указанного.</summary>
        IReadOnlyList<DoctorDto> GetDoctorsWithExperience(int minExperience);
    }
}