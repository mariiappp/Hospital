using Hospital.Shared;

namespace Hospital.WinForms
{
    /// <summary>
    /// Главная форма приложения. В архитектуре MVP является пассивным
    /// представлением: не обращается к модели и не проверяет данные,
    /// генерирует события для Presenter'а и отрисовывает переданные ему DTO.
    /// </summary>
    public partial class Form1 : Form, IView
    {
        /// <summary>Идентификатор врача, выбранного в таблице (пусто — не выбран).</summary>
        private string _selectedId = string.Empty;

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

        public Form1()
        {
            InitializeComponent();

            comboBoxSpecialization.DropDownStyle = ComboBoxStyle.DropDownList;
            dataGridViewDoctors.Visible = false;
        }

        /// <summary>
        /// При первом показе формы запрашивает у Presenter'а данные для таблицы.
        /// </summary>
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ShowDoctorsRequested?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Заполняет выпадающий список специализаций значениями от Presenter'а.
        /// </summary>
        public void SetSpecializations(IReadOnlyList<string> specializations)
        {
            comboBoxSpecialization.Items.Clear();
            comboBoxSpecialization.Items.AddRange(
                specializations.Cast<object>().ToArray());
        }

        /// <summary>
        /// Отображает список врачей в таблице.
        /// </summary>
        public void ShowDoctors(IReadOnlyList<DoctorDto> doctors)
        {
            dataGridViewDoctors.Rows.Clear();

            foreach (DoctorDto doctor in doctors)
            {
                dataGridViewDoctors.Rows.Add(
                    doctor.Id,
                    doctor.FullName,
                    doctor.Specialization,
                    doctor.Experience,
                    doctor.Phone,
                    doctor.Office);
            }
        }

        /// <summary>
        /// Показывает врачей, сгруппированных по специализациям.
        /// </summary>
        public void ShowSpecializationGroups(IReadOnlyList<SpecializationGroupDto> groups)
        {
            if (groups.Count == 0)
            {
                ShowInfo("Список врачей пуст");
                return;
            }

            string message = "Группировка врачей по специализации:\n\n";
            foreach (SpecializationGroupDto group in groups)
            {
                message += $"{group.Specialization} ({group.Doctors.Count} врачей):\n";
                foreach (DoctorDto doctor in group.Doctors)
                {
                    message += $"  - {doctor.FullName} (стаж: {doctor.Experience} лет)\n";
                }
                message += "\n";
            }

            MessageBox.Show(message, "Группировка по специализации",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Показывает врачей, найденных по минимальному стажу.
        /// </summary>
        public void ShowExperiencedDoctors(int minExperience, IReadOnlyList<DoctorDto> doctors)
        {
            if (doctors.Count == 0)
            {
                ShowInfo($"Врачи со стажем от {minExperience} лет не найдены");
                return;
            }

            string message = $"Врачи со стажем от {minExperience} лет:\n\n";
            foreach (DoctorDto doctor in doctors)
            {
                message += $"{doctor.FullName} - {doctor.Specialization} " +
                           $"(стаж: {doctor.Experience} лет, каб. {doctor.Office})\n";
            }

            MessageBox.Show(message, "Опытные врачи",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Показывает сообщение об ошибке.
        /// </summary>
        public void ShowError(string message)
        {
            MessageBox.Show(this, message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>
        /// Показывает информационное сообщение.
        /// </summary>
        public void ShowInfo(string message)
        {
            MessageBox.Show(this, message, "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Очищает поля ввода и сбрасывает выбор врача.
        /// </summary>
        public void ClearDoctorInput()
        {
            textBoxFullName.Clear();
            comboBoxSpecialization.SelectedIndex = -1;
            textBoxExperience.Clear();
            textBoxPhone.Clear();
            textBoxOffice.Clear();
            _selectedId = string.Empty;
        }

        /// <summary>
        /// Собирает введённые пользователем значения в аргументы события.
        /// </summary>
        private DoctorInputEventArgs ReadInput(string id)
        {
            return new DoctorInputEventArgs(
                id,
                textBoxFullName.Text,
                comboBoxSpecialization.SelectedItem?.ToString(),
                textBoxExperience.Text,
                textBoxPhone.Text,
                textBoxOffice.Text);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddDoctorRequested?.Invoke(this, ReadInput(string.Empty));
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdateDoctorRequested?.Invoke(this, ReadInput(_selectedId));
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Подтверждение — это элемент взаимодействия с пользователем,
            // поэтому остаётся во View. Проверку ID выполняет Presenter.
            if (_selectedId.Length > 0)
            {
                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить врача {textBoxFullName.Text}?",
                    "Подтверждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;
            }

            DeleteDoctorRequested?.Invoke(this, new DoctorIdEventArgs(_selectedId));
        }

        private void btnToggleTable_Click(object sender, EventArgs e)
        {
            if (dataGridViewDoctors.Visible)
            {
                dataGridViewDoctors.Visible = false;
                btnToggleTable.Text = "Показать таблицу";
            }
            else
            {
                dataGridViewDoctors.Visible = true;
                btnToggleTable.Text = "Скрыть таблицу";
            }
        }

        private void dataGridViewDoctors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dataGridViewDoctors.Rows[e.RowIndex];

            _selectedId = row.Cells["ColumnID"].Value?.ToString() ?? string.Empty;
            textBoxFullName.Text = row.Cells["ColumnFullName"].Value?.ToString() ?? string.Empty;
            comboBoxSpecialization.SelectedItem = row.Cells["ColumnSpecialization"].Value?.ToString();
            textBoxExperience.Text = row.Cells["ColumnExperience"].Value?.ToString() ?? string.Empty;
            textBoxPhone.Text = row.Cells["ColumnPhone"].Value?.ToString() ?? string.Empty;
            textBoxOffice.Text = row.Cells["ColumnOffice"].Value?.ToString() ?? string.Empty;
        }

        private void btnGroupBySpecialization_Click(object sender, EventArgs e)
        {
            GroupBySpecializationRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnFindExperienced_Click(object sender, EventArgs e)
        {
            FindByExperienceRequested?.Invoke(
                this,
                new MinExperienceEventArgs(textBoxMinExperience.Text));
        }
    }
}
