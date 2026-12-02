namespace Hospital.Shared
{
    /// <summary>
    /// Абстракция представления (View) в архитектуре MVP.
    /// View пассивно отображает данные и генерирует события,
    /// на которые подписывается Presenter.
    /// Интерфейс вынесен в отдельную сборку Shared, чтобы Presenter
    /// и View не ссылались друг на друга напрямую (нет циклических ссылок).
    /// </summary>
    public interface IView
    {
        /// <summary>
        /// Запрошено добавление врача. Аргументы содержат значения,
        /// введённые пользователем; проверку выполняет Presenter.
        /// </summary>
        event EventHandler<DoctorInputEventArgs>? AddDoctorRequested;

        /// <summary>Запрошено изменение данных врача.</summary>
        event EventHandler<DoctorInputEventArgs>? UpdateDoctorRequested;

        /// <summary>Запрошено удаление врача по идентификатору.</summary>
        event EventHandler<DoctorIdEventArgs>? DeleteDoctorRequested;

        /// <summary>Запрошен вывод списка всех врачей.</summary>
        event EventHandler? ShowDoctorsRequested;

        /// <summary>Запрошена группировка врачей по специализации.</summary>
        event EventHandler? GroupBySpecializationRequested;

        /// <summary>Запрошен поиск врачей по минимальному стажу.</summary>
        event EventHandler<MinExperienceEventArgs>? FindByExperienceRequested;

        /// <summary>
        /// Передаёт View список допустимых специализаций
        /// (для выпадающего списка / меню выбора).
        /// </summary>
        /// <param name="specializations">Допустимые специализации.</param>
        void SetSpecializations(IReadOnlyList<string> specializations);

        /// <summary>Отображает список врачей.</summary>
        /// <param name="doctors">Данные врачей для отрисовки.</param>
        void ShowDoctors(IReadOnlyList<DoctorDto> doctors);

        /// <summary>Отображает врачей, сгруппированных по специализациям.</summary>
        /// <param name="groups">Группы врачей.</param>
        void ShowSpecializationGroups(IReadOnlyList<SpecializationGroupDto> groups);

        /// <summary>Отображает врачей, найденных по минимальному стажу.</summary>
        /// <param name="minExperience">Минимальный стаж, по которому шёл поиск.</param>
        /// <param name="doctors">Найденные врачи.</param>
        void ShowExperiencedDoctors(int minExperience, IReadOnlyList<DoctorDto> doctors);

        /// <summary>Показывает сообщение об ошибке.</summary>
        /// <param name="message">Текст ошибки.</param>
        void ShowError(string message);

        /// <summary>Показывает информационное сообщение.</summary>
        /// <param name="message">Текст сообщения.</param>
        void ShowInfo(string message);

        /// <summary>Очищает поля ввода данных врача.</summary>
        void ClearDoctorInput();
    }
}
