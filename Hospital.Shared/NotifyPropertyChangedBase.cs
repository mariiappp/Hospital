using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Hospital.Shared
{
    /// <summary>
    /// Базовый класс для объектов, уведомляющих интерфейс об изменении свойств.
    /// </summary>
    public abstract class NotifyPropertyChangedBase : INotifyPropertyChanged
    {
        /// <summary>Возникает при изменении значения свойства</summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>Сообщает подписчикам, что значение свойства изменилось.</summary>
        /// <param name="propertyName">
        /// Имя свойства. Подставляется компилятором ([CallerMemberName])
        /// </param>
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Записывает новое значение в поле и уведомляет интерфейс,
        /// только если значение действительно изменилось.
        /// </summary>
        /// <typeparam name="T">Тип поля</typeparam>
        /// <param name="field">Ссылка на поле-хранилище</param>
        /// <param name="value">Новое значение</param>
        /// <param name="propertyName">Имя свойства</param>
        /// <returns>true, если значение изменилось</returns>
        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}