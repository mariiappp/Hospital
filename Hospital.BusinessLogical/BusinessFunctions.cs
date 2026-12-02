
using Hospital.DataAccessLayer;
using Hospital.Model;
using System.Collections.Generic;
using System.Linq;

namespace Hospital.BusinessLogical
{
    public class BusinessFunctions
    {
        private readonly IRepository<Doctor> repository;

        public BusinessFunctions(IRepository<Doctor> repository)
        {
            this.repository = repository;
        }

        /// <summary>
        /// Группировка врачей по их специализации
        /// </summary>
        /// <returns>
        /// Словарь, где ключ — специализация,
        /// а значение — список врачей с этой специализацией
        /// </returns>
        public Dictionary<string, List<Doctor>>
            GroupDoctorsBySpecialization()
        {
            return repository
                .ReadAll()
                .GroupBy(x => x.Specialization)
                .ToDictionary(
                    x => x.Key,
                    x => x.ToList());
        }

        /// <summary>
        /// Возвращает врачей, стаж которых не меньше
        /// определенного количества лет
        /// </summary>
        /// <param name="minExperience">
        /// Минимальный стаж в годах
        /// </param>
        /// <returns>
        /// Список врачей, соответствующих заданному стажу
        /// </returns>
        public List<Doctor> GetDoctorsWithExperience(
            int minExperience)
        {
            return repository
                .ReadAll()
                .Where(x => x.Experience >= minExperience)
                .ToList();
        }
    }
}
