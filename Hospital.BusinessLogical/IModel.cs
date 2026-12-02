using Hospital.Model;
using System;
using System.Collections.Generic;

namespace Hospital.BusinessLogical
{
    /// <summary>
    /// Контракт модели (Model + Business Logic) для Presenter'а.
    /// Заменяет прежний интерфейс ILogic.
    /// Presenter работает только с этой абстракцией и не знает
    /// о конкретной реализации <see cref="Logic"/> и источнике данных (принцип DIP).
    /// </summary>
    public interface IModel
    {
        /// <summary>
        /// Возникает после успешного изменения данных врачей
        /// (добавления, удаления или обновления).
        /// Presenter подписывается на событие и перерисовывает View.
        /// </summary>
        event EventHandler? DataChanged;

        /// <summary>
        /// Добавить нового врача в систему.
        /// </summary>
        /// <param name="doctor">Объект врача, которого нужно добавить.</param>
        void CreateDoctor(Doctor doctor);

        /// <summary>
        /// Добавить нового врача в систему.
        /// </summary>
        /// <param name="fullName">ФИО врача.</param>
        /// <param name="specialization">Специализация врача.</param>
        /// <param name="experience">Стаж работы в годах.</param>
        /// <param name="phone">Номер телефона врача.</param>
        /// <param name="office">Номер кабинета врача.</param>
        void CreateDoctor(
            string fullName,
            string specialization,
            int experience,
            string phone,
            int office);

        /// <summary>
        /// Получить список всех врачей.
        /// </summary>
        /// <returns>Список объектов Doctor.</returns>
        List<Doctor> GetDoctors();

        /// <summary>
        /// Получить врача по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор врача.</param>
        /// <returns>Врач или null, если врач не найден.</returns>
        Doctor? GetDoctorById(int id);

        /// <summary>
        /// Удалить врача из системы по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор врача.</param>
        /// <returns>True, если врач удалён, иначе false.</returns>
        bool DeleteDoctor(int id);

        /// <summary>
        /// Обновить данные существующего врача.
        /// </summary>
        /// <param name="updatedDoctor">Объект Doctor с обновлёнными данными.</param>
        /// <returns>True, если данные обновлены, иначе false.</returns>
        bool UpdateDoctor(Doctor updatedDoctor);

        /// <summary>
        /// Сгруппировать всех врачей по специализации.
        /// </summary>
        /// <returns>
        /// Словарь, где ключ — название специализации,
        /// а значение — список врачей этой специализации.
        /// </returns>
        Dictionary<string, List<Doctor>> GroupDoctorsBySpecialization();

        /// <summary>
        /// Получить врачей, стаж которых не меньше указанного значения.
        /// </summary>
        /// <param name="minExperience">Минимальный стаж работы в годах.</param>
        /// <returns>Список врачей, соответствующих заданному стажу.</returns>
        List<Doctor> GetDoctorsWithExperience(int minExperience);
    }
}
