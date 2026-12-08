using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Input;

namespace Hospital.ViewModel.Commands
{
    /// <summary>
    /// Реализация паттерна «Команда» для WPF. Инкапсулирует действие
    /// ViewModel в объект, который можно привязать к Button.Command.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action execute;
        private readonly Func<bool>? canExecute;

        /// <summary>Создаёт команду.</summary>
        /// <param name="execute">Выполняемое действие</param>
        /// <param name="canExecute">Условие доступности команды</param>
        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            this.execute = execute ?? throw new ArgumentNullException(nameof(execute));
            this.canExecute = canExecute;
        }

        /// <summary>Возникает, когда доступность команды изменилась</summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Просит WPF заново проверить доступность команды</summary>
        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Можно ли выполнить команду. Параметр интерфейса ICommand не используется.</summary>
        public bool CanExecute(object? parameter)
        {
            return canExecute == null || canExecute();
        }

        /// <summary>Выполняет команду. Параметр интерфейса ICommand не используется.</summary>
        public void Execute(object? parameter)
        {
            execute();
        }
    }
}