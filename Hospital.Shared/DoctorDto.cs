namespace Hospital.Shared
{
    /// <summary>
    /// Data Transfer Object врача.
    /// Используется для передачи данных между Presenter и View,
    /// чтобы View не зависел от доменной модели (Hospital.Model).
    /// </summary>
    public class DoctorDto
    {
        /// <summary>Идентификатор врача.</summary>
        public int Id { get; set; }

        /// <summary>ФИО врача.</summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>Специализация врача.</summary>
        public string Specialization { get; set; } = string.Empty;

        /// <summary>Стаж работы в годах.</summary>
        public int Experience { get; set; }

        /// <summary>Номер телефона врача.</summary>
        public string Phone { get; set; } = string.Empty;

        /// <summary>Номер кабинета врача.</summary>
        public int Office { get; set; }
    }
}
