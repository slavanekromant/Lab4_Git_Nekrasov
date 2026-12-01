namespace NekrasovApp
{
    /// <summary>
    /// Вторая форма приложения, демонстрирующая ветвление (Addfunction) и разрешение конфликта слияния.
    /// </summary>
    public partial class Form2 : Form
    {
        #region Поля

        /// <summary>
        /// Ссылка на родительскую главную форму <see cref="Form1"/>.
        /// </summary>
        private readonly Form1 parentForm;

        #endregion

        #region Конструктор

        /// <summary>
        /// Инициализирует новый экземпляр формы <see cref="Form2"/>.
        /// </summary>
        /// <param name="parentForm">Родительская главная форма приложения.</param>
        public Form2(Form1 parentForm)
        {
            this.parentForm = parentForm;
            InitializeComponent();
        }

        #endregion

        #region Обработчики событий

        /// <summary>
        /// Возвращает пользователя на главную форму <see cref="Form1"/> и окрашивает её фон в зелёный цвет.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void button1_Click(object? sender, EventArgs e)
        {
            this.parentForm.BackColor = Color.LightGreen;
            this.parentForm.Show();
            this.Hide();
        }

        /// <summary>
        /// Изменяет цвет фона формы <see cref="Form2"/> (результат разрешения конфликта веток master и Addfunction).
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void button2_Click(object? sender, EventArgs e)
        {
            if (checkBoxColorMode.Checked)
            {
                this.BackColor = Color.Beige;
            }
            else
            {
                this.BackColor = Color.Red;
            }
        }

        /// <summary>
        /// Отображает родительскую форму после закрытия <see cref="Form2"/>.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события закрытия формы.</param>
        private void Form2_FormClosed(object? sender, FormClosedEventArgs e)
        {
            this.parentForm.Show();
        }

        #endregion
    }
}
