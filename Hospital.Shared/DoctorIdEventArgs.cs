using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Shared
{
    /// <summary>
    /// Аргументы события, содержащие идентификатор врача.
    /// </summary>
    public class DoctorIdEventArgs : EventArgs
    {
        /// <summary>Создаёт аргументы события с идентификатором врача.</summary>
        /// <param name="id">Идентификатор врача (строка, как ввёл пользователь).</param>
        public DoctorIdEventArgs(string? id)
        {
            Id = id ?? string.Empty;
        }

        /// <summary>Идентификатор врача.</summary>
        public string Id { get; }
    }
}