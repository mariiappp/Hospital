using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using Hospital.Shared;

namespace Hospital.ViewModel
{
    /// <summary>ViewModel окна отчёта «Группировка врачей по специализации».</summary>
    public class SpecializationReportViewModel : ViewModelBase
    {
        /// <summary>Создаёт ViewModel отчёта.</summary>
        /// <param name="groups">Группы врачей, полученные от модели.</param>
        public SpecializationReportViewModel(IReadOnlyList<SpecializationGroupDto> groups)
        {
            Groups = new BindingList<SpecializationGroupDto>(groups.ToList());
        }

        public override ViewModelKind Kind => ViewModelKind.SpecializationReport;

        /// <summary>Заголовок окна.</summary>
        public string Title => "Группировка по специализации";

        /// <summary>Группы врачей для отображения в дереве.</summary>
        public BindingList<SpecializationGroupDto> Groups { get; }

        /// <summary>Признак того, что данных нет.</summary>
        public bool IsEmpty => Groups.Count == 0;
    }
}