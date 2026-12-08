using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using Hospital.Shared;

namespace Hospital.ViewModel.Services
{
    /// <summary>
    /// Синхронизирует список DTO во ViewModel с актуальными данными модели.
    /// Не заменяет список целиком, а удаляет лишнее, обновляет существующее
    /// и добавляет новое.
    /// </summary>
    public static class DoctorListSynchronizer
    {
        /// <summary>Приводит целевой список в соответствие с источником.</summary>
        /// <param name="target">Список, привязанный к интерфейсу.</param>
        /// <param name="source">Актуальные данные, полученные от модели.</param>
        public static void Synchronize(BindingList<DoctorDto> target, IReadOnlyList<DoctorDto> source)
        {
            var actualIds = new HashSet<int>(source.Select(doctor => doctor.Id));

            for (int i = target.Count - 1; i >= 0; i--)
            {
                if (!actualIds.Contains(target[i].Id))
                    target.RemoveAt(i);
            }

            foreach (DoctorDto actual in source)
            {
                DoctorDto? existing = target.FirstOrDefault(doctor => doctor.Id == actual.Id);

                if (existing == null)
                    target.Add(actual);
                else
                    existing.UpdateFrom(actual);
            }
        }
    }
}
