namespace Hospital.WinForms
{
    /// <summary>
    /// Точка запуска WinForms-представления, расположенная на уровне View.
    /// Presenter создаёт форму через этот класс и не работает
    /// с <see cref="Application"/> напрямую.
    /// </summary>
    public static class WinFormsStarter
    {
        /// <summary>
        /// Инициализирует Windows Forms до создания первого окна.
        /// </summary>
        static WinFormsStarter()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
        }

        /// <summary>
        /// Создаёт экземпляр главной формы.
        /// </summary>
        public static Form1 CreateForm()
        {
            return new Form1();
        }

        /// <summary>
        /// Запускает цикл сообщений Windows Forms для переданной формы.
        /// </summary>
        public static void StartForm(Form1 form)
        {
            Application.Run(form);
        }
    }
}
