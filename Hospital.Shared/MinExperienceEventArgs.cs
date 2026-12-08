using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Shared
{
    /// <summary>
    /// Аргументы события поиска врачей по минимальному стажу.
    /// </summary>
    public class MinExperienceEventArgs : EventArgs
    {
        /// <summary>Создаёт аргументы события.</summary>
        /// <param name="minExperience">Минимальный стаж (строка, как ввёл пользователь).</param>
        public MinExperienceEventArgs(string? minExperience)
        {
            MinExperience = minExperience ?? string.Empty;
        }

        /// <summary>Минимальный стаж работы в годах.</summary>
        public string MinExperience { get; }
    }
}
