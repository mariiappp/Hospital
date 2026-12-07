namespace Hospital.Shared
{
    public class DoctorsChangedEventArgs : EventArgs
    {
        public DoctorsChangedEventArgs(IReadOnlyList<DoctorDto> doctors)
        {
            Doctors = doctors;
        }

        public IReadOnlyList<DoctorDto> Doctors { get; }
    }
}