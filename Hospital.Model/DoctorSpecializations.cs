namespace Hospital.Model
{
    /// <summary>
    /// Справочник допустимых специализаций врачей.
    /// Раньше список дублировался в Console и WinForms —
    /// теперь он хранится в одном месте (в модели).
    /// </summary>
    public static class DoctorSpecializations
    {
        /// <summary>Все допустимые специализации.</summary>
        public static readonly IReadOnlyList<string> All = new[]
        {
            "Кардиолог",
            "Стоматолог",
            "Терапевт",
            "Хирург",
            "Невролог",
            "Педиатр",
            "Офтальмолог",
            "Дерматолог"
        };

        /// <summary>
        /// Проверяет, что специализация входит в справочник.
        /// </summary>
        /// <param name="specialization">Проверяемая специализация.</param>
        /// <returns>true, если специализация допустима.</returns>
        public static bool IsValid(string? specialization)
        {
            return specialization != null && All.Contains(specialization);
        }
    }
}
