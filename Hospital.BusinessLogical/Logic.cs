using Hospital.DataAccessLayer;
using Hospital.Model;
using Hospital.Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Hospital.BusinessLogical
{
    /// <summary>
    /// Единая точка входа в бизнес-логику (фасад).
    /// </summary>
    public class Logic : IModel
    {
        private readonly IRepository<Doctor> repository;

        /// <summary>Возникает после успешного изменения данных врачей.</summary>
        public event EventHandler<DoctorsChangedEventArgs>? DataChanged;

        /// <summary>Дополнительные бизнес-функции для работы с врачами.</summary>
        public BusinessFunctions BusinessFunctions { get; }

        /// <summary>
        /// Создаёт объект бизнес-логики. Зависимости внедряет Ninject.
        /// </summary>
        public Logic(
            IRepository<Doctor> repository,
            BusinessFunctions businessFunctions)
        {
            this.repository = repository;
            BusinessFunctions = businessFunctions;
        }

        /// <summary>Добавляет нового врача.</summary>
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

        /// <summary>Возвращает всех врачей в виде DTO.</summary>
        public IReadOnlyList<DoctorDto> GetDoctors()
        {
            return ToDtoList(repository.ReadAll());
        }

        /// <summary>Возвращает врача по идентификатору или null.</summary>
        public DoctorDto? GetDoctorById(int id)
        {
            Doctor? doctor = repository.ReadById(id);
            return doctor == null ? null : ToDto(doctor);
        }

        /// <summary>Удаляет врача по идентификатору.</summary>
        public bool DeleteDoctor(int id)
        {
            bool deleted = repository.Delete(id);

            if (deleted)
                RaiseDataChanged();

            return deleted;
        }

        /// <summary>Обновляет данные существующего врача.</summary>
        public bool UpdateDoctor(
            int id,
            string fullName,
            string specialization,
            int experience,
            string phone,
            int office)
        {
            var doctor = new Doctor
            {
                Id = id,
                FullName = fullName,
                Specialization = specialization,
                Experience = experience,
                Phone = phone,
                Office = office
            };

            bool updated = repository.Update(doctor);

            if (updated)
                RaiseDataChanged();

            return updated;
        }

        /// <summary>Группирует врачей по специализации.</summary>
        public IReadOnlyList<SpecializationGroupDto> GroupDoctorsBySpecialization()
        {
            return BusinessFunctions
                .GroupDoctorsBySpecialization()
                .OrderBy(pair => pair.Key)
                .Select(pair => new SpecializationGroupDto(
                    pair.Key,
                    ToDtoList(pair.Value)))
                .ToList();
        }

        /// <summary>Возвращает врачей со стажем не меньше указанного.</summary>
        public IReadOnlyList<DoctorDto> GetDoctorsWithExperience(int minExperience)
        {
            return ToDtoList(
                BusinessFunctions.GetDoctorsWithExperience(minExperience));
        }

        /// <summary>
        /// Сообщает подписчикам об изменении данных и передаёт
        /// актуальный список врачей.
        /// </summary>
        private void RaiseDataChanged()
        {
            DataChanged?.Invoke(this, new DoctorsChangedEventArgs(GetDoctors()));
        }

        /// <summary>Преобразует врачей в DTO, отсортированные по ID.</summary>
        private static List<DoctorDto> ToDtoList(IEnumerable<Doctor> doctors)
        {
            return doctors
                .OrderBy(d => d.Id)
                .Select(ToDto)
                .ToList();
        }

        /// <summary>Преобразует доменный объект врача в DTO.</summary>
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
    }
}
