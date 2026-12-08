using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.ViewModel.Managers
{
    /// <summary>
    /// Менеджер ViewModel. Управляет жизненным циклом
    /// ViewModel и сообщает о нём через события, ничего не зная об окнах.
    /// </summary>
    public interface IViewModelManager
    {
        /// <summary>
        /// Возникает после инициализации ViewModel. ViewManager в ответ создаёт окно.
        /// </summary>
        event Action<ViewModelBase>? ViewModelOpened;

        /// <summary>Возникает при закрытии ViewModel. ViewManager закрывает её окно.</summary>
        event Action<ViewModelBase>? ViewModelClosed;

        /// <summary>Инициализирует ViewModel и запрашивает для неё окно.</summary>
        /// <param name="viewModel">Открываемая ViewModel.</param>
        void Open(ViewModelBase viewModel);

        /// <summary>Закрывает ViewModel и запрашивает закрытие её окна.</summary>
        /// <param name="viewModel">Закрываемая ViewModel.</param>
        void Close(ViewModelBase viewModel);
    }
}
