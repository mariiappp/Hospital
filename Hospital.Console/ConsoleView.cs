using Hospital.Shared;
using SysConsole = System.Console;

namespace Hospital.Console
{
    /// <summary>
    /// Консольное представление в архитектуре MVP.
    /// Не обращается к модели и не проверяет данные: генерирует события
    /// для Presenter'а, а данные для отрисовки получает через методы
    /// интерфейса <see cref="IView"/>.
    /// </summary>
    public class ConsoleView : IView
    {
        private IReadOnlyList<string> specializations = Array.Empty<string>();
        private IReadOnlyList<DoctorDto> lastDoctors = new List<DoctorDto>();

        /// <summary>Запрошено добавление врача.</summary>
        public event EventHandler<DoctorInputEventArgs>? AddDoctorRequested;

        /// <summary>Запрошено изменение врача.</summary>
        public event EventHandler<DoctorInputEventArgs>? UpdateDoctorRequested;

        /// <summary>Запрошено удаление врача.</summary>
        public event EventHandler<DoctorIdEventArgs>? DeleteDoctorRequested;

        /// <summary>Запрошен вывод списка врачей.</summary>
        public event EventHandler? ShowDoctorsRequested;

        /// <summary>Запрошена группировка по специализации.</summary>
        public event EventHandler? GroupBySpecializationRequested;

        /// <summary>Запрошен поиск врачей по стажу.</summary>
        public event EventHandler<MinExperienceEventArgs>? FindByExperienceRequested;

        /// <summary>
        /// Запускает цикл консольного меню.
        /// </summary>
        public void Run()
        {
            bool exit = false;

            while (!exit)
            {
                SysConsole.Clear();
                PrintMenu();
                string? choice = SysConsole.ReadLine();
                SysConsole.Clear();

                switch (choice)
                {
                    case "1":
                        SysConsole.WriteLine("=== СПИСОК ВРАЧЕЙ ===");
                        SysConsole.WriteLine();
                        ShowDoctorsRequested?.Invoke(this, EventArgs.Empty);
                        break;
                    case "2":
                        RequestAddDoctor();
                        break;
                    case "3":
                        RequestUpdateDoctor();
                        break;
                    case "4":
                        RequestDeleteDoctor();
                        break;
                    case "5":
                        SysConsole.WriteLine("=== ГРУППИРОВКА ПО СПЕЦИАЛИЗАЦИИ ===");
                        GroupBySpecializationRequested?.Invoke(this, EventArgs.Empty);
                        break;
                    case "6":
                        RequestFindByExperience();
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        ShowError("Неверный ввод.");
                        break;
                }

                if (!exit)
                {
                    SysConsole.WriteLine();
                    SysConsole.WriteLine("Нажмите любую клавишу для возврата в меню...");
                    SysConsole.ReadKey();
                }
            }
        }

        /// <summary>
        /// Получает от Presenter'а список допустимых специализаций.
        /// </summary>
        public void SetSpecializations(IReadOnlyList<string> specializations)
        {
            this.specializations = specializations;
        }

        /// <summary>
        /// Отображает список врачей в виде таблицы.
        /// </summary>
        public void ShowDoctors(IReadOnlyList<DoctorDto> doctors)
        {
            lastDoctors = doctors;

            if (doctors.Count == 0)
            {
                SysConsole.WriteLine("Список врачей пуст.");
                return;
            }

            SysConsole.WriteLine(
                $"{"ID",-5} {"ФИО",-25} {"Специализация",-15} {"Стаж",-6} {"Телефон",-15} {"Кабинет"}");
            SysConsole.WriteLine(new string('-', 90));

            foreach (DoctorDto doctor in doctors)
            {
                SysConsole.WriteLine(
                    $"{doctor.Id,-5} {doctor.FullName,-25} {doctor.Specialization,-15} " +
                    $"{doctor.Experience,-6} {doctor.Phone,-15} {doctor.Office}");
            }
        }

        /// <summary>
        /// Отображает врачей, сгруппированных по специализациям.
        /// </summary>
        public void ShowSpecializationGroups(IReadOnlyList<SpecializationGroupDto> groups)
        {
            if (groups.Count == 0)
            {
                SysConsole.WriteLine("Список врачей пуст.");
                return;
            }

            foreach (SpecializationGroupDto group in groups)
            {
                SysConsole.WriteLine($"\n{group.Specialization} ({group.Doctors.Count} врачей):");
                SysConsole.WriteLine(new string('-', 50));

                foreach (DoctorDto doctor in group.Doctors)
                {
                    SysConsole.WriteLine(
                        $"  {doctor.FullName} - стаж {doctor.Experience} лет, каб. {doctor.Office}");
                }
            }
        }

        /// <summary>
        /// Отображает врачей, найденных по минимальному стажу.
        /// </summary>
        public void ShowExperiencedDoctors(int minExperience, IReadOnlyList<DoctorDto> doctors)
        {
            if (doctors.Count == 0)
            {
                SysConsole.WriteLine($"\nВрачи со стажем от {minExperience} лет не найдены.");
                return;
            }

            SysConsole.WriteLine($"\nВрачи со стажем от {minExperience} лет:");
            SysConsole.WriteLine(new string('-', 80));

            foreach (DoctorDto doctor in doctors)
            {
                SysConsole.WriteLine(
                    $"{doctor.FullName} - {doctor.Specialization} " +
                    $"(стаж: {doctor.Experience} лет, каб. {doctor.Office})");
            }
        }

        /// <summary>
        /// Показывает сообщение об ошибке.
        /// </summary>
        public void ShowError(string message)
        {
            ConsoleColor previousColor = SysConsole.ForegroundColor;
            SysConsole.ForegroundColor = ConsoleColor.Red;
            SysConsole.WriteLine(message);
            SysConsole.ForegroundColor = previousColor;
        }

        /// <summary>
        /// Показывает информационное сообщение.
        /// </summary>
        public void ShowInfo(string message)
        {
            SysConsole.WriteLine(message);
        }

        /// <summary>
        /// В консольном представлении отдельного хранилища введённых
        /// значений нет, поэтому очистка не требуется.
        /// </summary>
        public void ClearDoctorInput()
        {
        }

        private static void PrintMenu()
        {
            SysConsole.WriteLine("=== УЧЁТ ВРАЧЕЙ ===");
            SysConsole.WriteLine();
            SysConsole.WriteLine("1. Показать всех врачей");
            SysConsole.WriteLine("2. Добавить врача");
            SysConsole.WriteLine("3. Изменить данные врача");
            SysConsole.WriteLine("4. Удалить врача");
            SysConsole.WriteLine("5. Группировать по специализации");
            SysConsole.WriteLine("6. Найти врачей по стажу");
            SysConsole.WriteLine("0. Выход");
            SysConsole.WriteLine();
            SysConsole.Write("Выберите действие: ");
        }

        private void RequestAddDoctor()
        {
            SysConsole.WriteLine("=== ДОБАВЛЕНИЕ ВРАЧА ===");
            SysConsole.WriteLine();

            SysConsole.Write("ФИО: ");
            string? fullName = SysConsole.ReadLine();

            string specialization = ReadSpecialization("Введите номер специализации: ");

            SysConsole.Write("Стаж (лет): ");
            string? experience = SysConsole.ReadLine();

            SysConsole.Write("Телефон: ");
            string? phone = SysConsole.ReadLine();

            SysConsole.Write("Номер кабинета: ");
            string? office = SysConsole.ReadLine();

            AddDoctorRequested?.Invoke(
                this,
                new DoctorInputEventArgs(
                    string.Empty, fullName, specialization, experience, phone, office));
        }

        private void RequestUpdateDoctor()
        {
            SysConsole.WriteLine("=== ИЗМЕНЕНИЕ ДАННЫХ ВРАЧА ===");
            SysConsole.WriteLine();

            ShowDoctorsRequested?.Invoke(this, EventArgs.Empty);
            if (lastDoctors.Count == 0)
                return;

            SysConsole.WriteLine();
            SysConsole.Write("Введите ID врача для изменения: ");
            string? idText = SysConsole.ReadLine();

            DoctorDto? existing = FindDoctor(idText);
            if (existing != null)
            {
                SysConsole.WriteLine();
                SysConsole.WriteLine($"Текущие данные: {existing.FullName}");
                SysConsole.WriteLine("Оставьте поле пустым, чтобы не менять значение.");
                SysConsole.WriteLine();
            }

            SysConsole.Write("Новое ФИО: ");
            string? fullName = SysConsole.ReadLine();

            string specialization = ReadSpecialization("Номер новой специализации: ");

            SysConsole.Write("Новый стаж: ");
            string? experience = SysConsole.ReadLine();

            SysConsole.Write("Новый телефон: ");
            string? phone = SysConsole.ReadLine();

            SysConsole.Write("Новый номер кабинета: ");
            string? office = SysConsole.ReadLine();

            UpdateDoctorRequested?.Invoke(
                this,
                new DoctorInputEventArgs(
                    idText, fullName, specialization, experience, phone, office));
        }

        private void RequestDeleteDoctor()
        {
            SysConsole.WriteLine("=== УДАЛЕНИЕ ВРАЧА ===");
            SysConsole.WriteLine();

            ShowDoctorsRequested?.Invoke(this, EventArgs.Empty);
            if (lastDoctors.Count == 0)
                return;

            SysConsole.WriteLine();
            SysConsole.Write("Введите ID врача для удаления: ");
            string? idText = SysConsole.ReadLine();

            DeleteDoctorRequested?.Invoke(this, new DoctorIdEventArgs(idText));
        }

        private void RequestFindByExperience()
        {
            SysConsole.WriteLine("=== ПОИСК ВРАЧЕЙ ПО СТАЖУ ===");
            SysConsole.WriteLine();

            SysConsole.Write("Минимальный стаж (лет): ");
            string? minExperience = SysConsole.ReadLine();

            FindByExperienceRequested?.Invoke(
                this,
                new MinExperienceEventArgs(minExperience));
        }

        /// <summary>
        /// Показывает меню специализаций и возвращает название выбранной.
        /// Пустой ввод возвращается пустой строкой (Presenter решит, что делать);
        /// некорректный номер возвращается как есть, чтобы Presenter
        /// сообщил об ошибке.
        /// </summary>
        private string ReadSpecialization(string prompt)
        {
            SysConsole.WriteLine("Специализации:");
            for (int i = 0; i < specializations.Count; i++)
                SysConsole.WriteLine($"{i + 1}. {specializations[i]}");

            SysConsole.Write(prompt);
            string input = (SysConsole.ReadLine() ?? string.Empty).Trim();

            if (int.TryParse(input, out int number)
                && number >= 1
                && number <= specializations.Count)
            {
                return specializations[number - 1];
            }

            return input;
        }

        private DoctorDto? FindDoctor(string? idText)
        {
            if (!int.TryParse(idText, out int id))
                return null;

            return lastDoctors.FirstOrDefault(doctor => doctor.Id == id);
        }
    }
}
