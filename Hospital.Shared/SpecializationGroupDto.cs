namespace Hospital.Shared
{
    /// <summary>
    /// DTO строки отчёта «Группировка врачей по специализации».
    /// </summary>
    public class SpecializationGroupDto
    {
        /// <summary>Создаёт группу врачей одной специализации.</summary>
        /// <param name="specialization">Название специализации.</param>
        /// <param name="doctors">Врачи этой специализации.</param>
        public SpecializationGroupDto(
            string specialization,
            IReadOnlyList<DoctorDto> doctors)
        {
            Specialization = specialization;
            Doctors = doctors;
        }

        /// <summary>Название специализации.</summary>
        public string Specialization { get; }

        /// <summary>Врачи этой специализации.</summary>
        public IReadOnlyList<DoctorDto> Doctors { get; }
    }
}
