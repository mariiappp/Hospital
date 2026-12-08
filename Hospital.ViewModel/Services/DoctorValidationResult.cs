using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hospital.Shared;

namespace Hospital.ViewModel.Services
{
    /// <summary>Результат проверки введённых данных врача</summary>
    public sealed class DoctorValidationResult
    {
        private DoctorValidationResult(DoctorDto? doctor, string? error)
        {
            Doctor = doctor;
            Error = error;
        }

        /// <summary>Корректно разобранные данные или null при ошибке</summary>
        public DoctorDto? Doctor { get; }

        /// <summary>Текст ошибки или null, если данные корректны</summary>
        public string? Error { get; }

        /// <summary>Успешный результат</summary>
        public static DoctorValidationResult Success(DoctorDto doctor) => new(doctor, null);

        /// <summary>Результат с ошибкой</summary>
        public static DoctorValidationResult Fail(string error) => new(null, error);
    }
}