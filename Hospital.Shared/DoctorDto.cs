namespace Hospital.Shared
{
    /// <summary>
    /// Data Transfer Object врача для слоя представления.
    /// Реализует INotifyPropertyChanged
    /// </summary>
    public class DoctorDto : NotifyPropertyChangedBase
    {
        private int id;
        private string fullName = string.Empty;
        private string specialization = string.Empty;
        private int experience;
        private string phone = string.Empty;
        private int office;

        /// <summary>Идентификатор врача</summary>
        public int Id
        {
            get => id;
            set => SetField(ref id, value);
        }

        /// <summary>ФИО врача</summary>
        public string FullName
        {
            get => fullName;
            set => SetField(ref fullName, value);
        }

        /// <summary>Специализация врача</summary>
        public string Specialization
        {
            get => specialization;
            set => SetField(ref specialization, value);
        }

        /// <summary>Стаж работы в годах</summary>
        public int Experience
        {
            get => experience;
            set => SetField(ref experience, value);
        }

        /// <summary>Номер телефона врача</summary>
        public string Phone
        {
            get => phone;
            set => SetField(ref phone, value);
        }

        /// <summary>Номер кабинета врача</summary>
        public int Office
        {
            get => office;
            set => SetField(ref office, value);
        }

        /// <summary>
        /// Копирует значения из другого DTO в текущий объект.
        /// Нужен для синхронизации с моделью: уже отображаемый объект
        /// обновляется, и таблица перерисовывает только изменившиеся ячейки.
        /// </summary>
        /// <param name="source">DTO с актуальными данными.</param>
        public void UpdateFrom(DoctorDto source)
        {
            Id = source.Id;
            FullName = source.FullName;
            Specialization = source.Specialization;
            Experience = source.Experience;
            Phone = source.Phone;
            Office = source.Office;
        }
    }
}