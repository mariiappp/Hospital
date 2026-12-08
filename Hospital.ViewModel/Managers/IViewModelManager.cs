using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hospital.Shared;

namespace Hospital.ViewModel.Managers
{
    /// <summary>
    /// Менеджер ViewModel. Создаёт и инициализирует
    /// ViewModel, управляет их жизненным циклом и сообщает о нём событиями.
    /// </summary>
    public interface IViewModelManager
    {
        /// <summary>Возникает после создания и инициализации ViewModel. ViewManager в ответ создаёт окно.</summary>
        event Action<ViewModelBase>? ViewModelOpened;

        /// <summary>Возникает при закрытии ViewModel. ViewManager закрывает связанное окно.</summary>
        event Action<ViewModelBase>? ViewModelClosed;

        /// <summary>Создаёт и открывает ViewModel главного окна.</summary>
        void OpenMain();

        /// <summary>Создаёт и открывает ViewModel добавления/изменения врача.</summary>
        /// <param name="doctor">Редактируемый врач или null при добавлении.</param>
        /// <param name="onSaved">Действие после успешного сохранения (получает текст сообщения).</param>
        void OpenEditDoctor(DoctorDto? doctor, Action<string> onSaved);

        /// <summary>Создаёт и открывает ViewModel отчёта «Группировка по специализации».</summary>
        void OpenSpecializationReport();

        /// <summary>Создаёт и открывает ViewModel отчёта «Врачи с опытом».</summary>
        /// <param name="minExperience">Минимальный стаж в годах.</param>
        void OpenExperiencedReport(int minExperience);

        /// <summary>Закрывает ViewModel и просит закрыть её окно.</summary>
        /// <param name="viewModel">Закрываемая ViewModel.</param>
        void Close(ViewModelBase viewModel);
    }
}
