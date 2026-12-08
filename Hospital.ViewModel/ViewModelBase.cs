using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Hospital.Shared;

namespace Hospital.ViewModel
{
    /// <summary>
    /// Базовый класс всех ViewModel
    /// </summary>
    public abstract class ViewModelBase : NotifyPropertyChangedBase
    {
        /// <summary>Вид окна, в котором отображается эта ViewModel</summary>
        public abstract ViewModelKind Kind { get; }

        /// <summary>
        /// Инициализация ViewModel. Вызывается
        /// ViewModelManager до создания окна.
        /// </summary>
        public virtual void Initialize()
        {
        }

        /// <summary>
        /// Вызывается при закрытии ViewModel.
        /// </summary>
        public virtual void OnClosed()
        {
        }
    }
}