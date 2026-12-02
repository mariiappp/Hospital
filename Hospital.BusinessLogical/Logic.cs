using Hospital.DataAccessLayer;
using Hospital.Model;
using System;
using System.Collections.Generic;

namespace Hospital.BusinessLogical
{
    /// <summary>
    /// Единая точка входа в бизнес-логику приложения.
    /// Реализует <see cref="IModel"/>: работу с данными выполняет через
    /// <see cref="IRepository{T}"/>, дополнительные бизнес-функции делегирует
    /// в <see cref="BusinessFunctions"/>. После каждого успешного изменения
    /// данных сообщает об этом через событие <see cref="DataChanged"/>.
    /// </summary>
    public class Logic : IModel
    {
        private readonly IRepository<Doctor> repository;

        /// <summary>
        /// Возникает после успешного изменения данных врачей.
        /// </summary>
        public event EventHandler? DataChanged;

        /// <summary>
        /// Предоставляет доступ к дополнительным бизнес-функциям
        /// для работы с врачами.
        /// </summary>
        public BusinessFunctions BusinessFunctions { get; }

        /// <summary>
        /// Инициализирует новый экземпляр класса Logic.
        /// Зависимости внедряются IoC-контейнером Ninject
        /// (раньше BusinessFunctions создавался через new).
        /// </summary>
        /// <param name="repository">
        /// Репозиторий для выполнения операций с данными врачей.
        /// </param>
        /// <param name="businessFunctions">
        /// Класс дополнительных бизнес-функций.
        /// </param>
        public Logic(
            IRepository<Doctor> repository,
            BusinessFunctions businessFunctions)
        {
            this.repository = repository;
            BusinessFunctions = businessFunctions;
        }

        /// <summary>
        /// Добавляет нового врача в систему.
        /// </summary>
        /// <param name="doctor">
        /// Объект врача, которого необходимо добавить.
        /// </param>
        public void CreateDoctor(Doctor doctor)
        {
            repository.Add(doctor);
            RaiseDataChanged();
        }

        /// <summary>
        /// Создаёт нового врача и добавляет его в систему
        /// на основе переданных данных.
        /// </summary>
        /// <param name="fullName">ФИО врача.</param>
        /// <param name="specialization">Специализация врача.</param>
        /// <param name="experience">Стаж работы в годах.</param>
        /// <param name="phone">Номер телефона врача.</param>
        /// <param name="office">Номер кабинета врача.</param>
        public void CreateDoctor(
            string fullName,
            string specialization,
            int experience,
            string phone,
            int office)
        {
            var doctor = new Doctor
            {
                FullName = fullName,
                Specialization = specialization,
                Experience = experience,
                Phone = phone,
                Office = office
            };

            repository.Add(doctor);
            RaiseDataChanged();
        }

        /// <summary>
        /// Возвращает список всех врачей, зарегистрированных в системе.
        /// </summary>
        /// <returns>Список объектов Doctor.</returns>
        public List<Doctor> GetDoctors()
        {
            return repository.ReadAll();
        }

        /// <summary>
        /// Возвращает врача по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор врача.</param>
        /// <returns>Врач или null, если врач не найден.</returns>
        public Doctor? GetDoctorById(int id)
        {
            return repository.ReadById(id);
        }

        /// <summary>
        /// Удаляет врача из системы по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор врача, которого нужно удалить.</param>
        /// <returns>
        /// true, если врач найден и удалён;
        /// false, если врач не найден.
        /// </returns>
        public bool DeleteDoctor(int id)
        {
            bool deleted = repository.Delete(id);

            if (deleted)
                RaiseDataChanged();

            return deleted;
        }

        /// <summary>
        /// Обновляет данные существующего врача.
        /// </summary>
        /// <param name="updatedDoctor">
        /// Объект врача с обновлёнными данными.
        /// </param>
        /// <returns>
        /// true, если данные врача успешно обновлены;
        /// false, если врач не найден.
        /// </returns>
        public bool UpdateDoctor(Doctor updatedDoctor)
        {
            bool updated = repository.Update(updatedDoctor);

            if (updated)
                RaiseDataChanged();

            return updated;
        }

        /// <summary>
        /// Группирует врачей по их специализации.
        /// </summary>
        /// <returns>
        /// Словарь, где ключ — название специализации,
        /// а значение — список врачей с этой специализацией.
        /// </returns>
        public Dictionary<string, List<Doctor>>
            GroupDoctorsBySpecialization()
        {
            return BusinessFunctions.GroupDoctorsBySpecialization();
        }

        /// <summary>
        /// Возвращает список врачей, стаж которых не меньше
        /// указанного количества лет.
        /// </summary>
        /// <param name="minExperience">
        /// Минимальный стаж работы в годах.
        /// </param>
        /// <returns>
        /// Список врачей, соответствующих заданному стажу.
        /// </returns>
        public List<Doctor> GetDoctorsWithExperience(
            int minExperience)
        {
            return BusinessFunctions.GetDoctorsWithExperience(
                minExperience);
        }

        /// <summary>
        /// Сообщает подписчикам (Presenter'у) об изменении данных.
        /// </summary>
        private void RaiseDataChanged()
        {
            DataChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
