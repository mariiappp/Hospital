using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.ViewModel
{
    /// <summary>
    /// Вид окна, которым должна отображаться ViewModel
    /// </summary>
    public enum ViewModelKind
    {
        /// <summary>Главное окно со списком врачей</summary>
        Main,

        /// <summary>Окно добавления или изменения врача</summary>
        EditDoctor,

        /// <summary>Окно отчёта «Группировка по специализации»</summary>
        SpecializationReport,

        /// <summary>Окно отчёта «Врачи с опытом»</summary>
        ExperiencedReport
    }
}