using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Shared
{
    /// <summary>
    /// Аргументы события ввода данных врача.
    /// Значения передаются строками, чтобы проверку корректности
    /// выполнял Presenter, а View оставался пассивным.
    /// </summary>
    public class DoctorInputEventArgs : EventArgs
    {
        /// <summary>Создаёт аргументы события с введёнными значениями.</summary>
        /// <param name="id">Идентификатор врача (для добавления может быть пустым).</param>
        /// <param name="fullName">ФИО врача.</param>
        /// <param name="specialization">Специализация врача.</param>
        /// <param name="experience">Стаж работы (строка, как ввёл пользователь).</param>
        /// <param name="phone">Телефон врача.</param>
        /// <param name="office">Номер кабинета (строка, как ввёл пользователь).</param>
        public DoctorInputEventArgs(
            string? id,
            string? fullName,
            string? specialization,
            string? experience,
            string? phone,
            string? office)
        {
            Id = id ?? string.Empty;
            FullName = fullName ?? string.Empty;
            Specialization = specialization ?? string.Empty;
            Experience = experience ?? string.Empty;
            Phone = phone ?? string.Empty;
            Office = office ?? string.Empty;
        }

        /// <summary>Идентификатор врача.</summary>
        public string Id { get; }

        /// <summary>ФИО врача.</summary>
        public string FullName { get; }

        /// <summary>Специализация врача.</summary>
        public string Specialization { get; }

        /// <summary>Стаж работы.</summary>
        public string Experience { get; }

        /// <summary>Телефон врача.</summary>
        public string Phone { get; }

        /// <summary>Номер кабинета.</summary>
        public string Office { get; }
    }
}
