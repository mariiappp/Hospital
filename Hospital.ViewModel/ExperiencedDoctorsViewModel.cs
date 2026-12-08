using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using Hospital.Shared;

namespace Hospital.ViewModel
{
    /// <summary>ViewModel окна отчёта «Врачи со стажем не меньше указанного».</summary>
    public class ExperiencedDoctorsViewModel : ViewModelBase
    {
        /// <summary>Создаёт ViewModel отчёта.</summary>
        /// <param name="minExperience">Минимальный стаж, по которому шёл поиск.</param>
        /// <param name="doctors">Найденные врачи.</param>
        public ExperiencedDoctorsViewModel(int minExperience, IReadOnlyList<DoctorDto> doctors)
        {
            Doctors = new BindingList<DoctorDto>(doctors.ToList());
            Title = $"Врачи со стажем от {minExperience} лет";
            Summary = doctors.Count == 0
                ? $"Врачи со стажем от {minExperience} лет не найдены."
                : $"Найдено врачей: {doctors.Count}";
        }

        public override ViewModelKind Kind => ViewModelKind.ExperiencedReport;

        /// <summary>Заголовок окна.</summary>
        public string Title { get; }

        /// <summary>Итоговая строка отчёта.</summary>
        public string Summary { get; }

        /// <summary>Найденные врачи.</summary>
        public BindingList<DoctorDto> Doctors { get; }
    }
}
