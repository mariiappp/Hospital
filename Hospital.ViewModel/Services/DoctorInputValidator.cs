using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hospital.Model;
using Hospital.Shared;

namespace Hospital.ViewModel.Services
{
    /// <summary>
    /// Проверка и разбор введённых пользователем строк.
    /// Единственная обязанность: превратить ввод в DTO либо вернуть понятную ошибку.
    /// </summary>
    public static class DoctorInputValidator
    {
        /// <summary>Разбирает стаж: целое неотрицательное число.</summary>
        /// <param name="value">Введённая строка.</param>
        /// <param name="experience">Результат разбора.</param>
        /// <returns>true, если строка корректна.</returns>
        public static bool TryParseExperience(string? value, out int experience)
        {
            return int.TryParse(value, out experience) && experience >= 0;
        }

        /// <summary>Разбирает номер кабинета: целое положительное число.</summary>
        /// <param name="value">Введённая строка.</param>
        /// <param name="office">Результат разбора.</param>
        /// <returns>true, если строка корректна.</returns>
        public static bool TryParseOffice(string? value, out int office)
        {
            return int.TryParse(value, out office) && office > 0;
        }

        /// <summary>Проверяет все поля формы врача и собирает DTO.</summary>
        /// <param name="fullName">ФИО.</param>
        /// <param name="specialization">Выбранная специализация.</param>
        /// <param name="experience">Стаж (как ввёл пользователь).</param>
        /// <param name="phone">Телефон.</param>
        /// <param name="office">Номер кабинета (как ввёл пользователь).</param>
        /// <returns>DTO при успехе либо текст ошибки.</returns>
        public static DoctorValidationResult Validate(
            string? fullName,
            string? specialization,
            string? experience,
            string? phone,
            string? office)
        {
            string name = (fullName ?? string.Empty).Trim();
            if (name.Length == 0)
                return DoctorValidationResult.Fail("Введите ФИО врача.");

            string spec = (specialization ?? string.Empty).Trim();
            if (!DoctorSpecializations.IsValid(spec))
                return DoctorValidationResult.Fail("Выберите специализацию из списка.");

            if (!TryParseExperience(experience, out int experienceValue))
                return DoctorValidationResult.Fail("Стаж должен быть целым неотрицательным числом.");

            string phoneValue = (phone ?? string.Empty).Trim();
            if (phoneValue.Length == 0)
                return DoctorValidationResult.Fail("Введите телефон.");

            if (!TryParseOffice(office, out int officeValue))
                return DoctorValidationResult.Fail("Номер кабинета должен быть положительным числом.");

            return DoctorValidationResult.Success(new DoctorDto
            {
                FullName = name,
                Specialization = spec,
                Experience = experienceValue,
                Phone = phoneValue,
                Office = officeValue
            });
        }
    }
}