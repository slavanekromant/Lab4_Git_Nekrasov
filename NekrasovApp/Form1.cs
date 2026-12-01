namespace NekrasovApp
{
    /// <summary>
    /// Главная форма приложения лабораторной работы №4 (Некрасов, Долгополов, гр. 232909072092).
    /// </summary>
    public partial class Form1 : Form
    {
        #region Поля

        /// <summary>
        /// Имя текущего авторизованного пользователя.
        /// </summary>
        private string currentUser = "";

        #endregion

        #region Конструктор

        /// <summary>
        /// Инициализирует новый экземпляр главной формы <see cref="Form1"/>.
        /// </summary>
        public Form1()
        {
            InitializeComponent();
        }

        #endregion

        #region Обработчики событий

        /// <summary>
        /// Открывает вторую форму <see cref="Form2"/> и скрывает текущую форму.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void btnGoToForm2_Click(object? sender, EventArgs e)
        {
            Form2 form2 = new Form2(this);
            this.Hide();
            form2.Show();
        }

        /// <summary>
        /// Переключает цвет фона главной формы.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void btnChangeBg_Click(object? sender, EventArgs e)
        {
            if (this.BackColor == Color.LightBlue)
            {
                this.BackColor = SystemColors.Control;
            }
            else
            {
                this.BackColor = Color.LightBlue;
            }

            string displayUser = string.IsNullOrEmpty(this.currentUser) ? "Гость" : this.currentUser;
            lblStatus.Text = $"Цвет фона Form1: {this.BackColor.Name} | Пользователь: {displayUser}";
        }

        /// <summary>
        /// Открывает диалоговое окно авторизации пользователя (модуль Некрасова).
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void btnOpenAuth_Click(object? sender, EventArgs e)
        {
            using (AuthForm authForm = new AuthForm())
            {
                if (authForm.ShowDialog(this) == DialogResult.OK && !string.IsNullOrEmpty(authForm.AuthenticatedUser))
                {
                    this.currentUser = authForm.AuthenticatedUser;
                    lblStatus.ForeColor = Color.DarkGreen;
                    lblStatus.Text = $"Авторизован пользователь: {this.currentUser}";
                }
            }
        }

        /// <summary>
        /// Открывает диалоговое окно тестирования по Git и GitHub (модуль Долгополова).
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void btnOpenQuiz_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.currentUser))
            {
                DialogResult answer = MessageBox.Show(
                    "Вы ещё не выполнили авторизацию. Пройти тест в гостевом режиме?",
                    "Подтверждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (answer != DialogResult.Yes)
                {
                    return;
                }
            }

            string participantName = string.IsNullOrEmpty(this.currentUser) ? "Гость" : this.currentUser;
            using (QuizForm quizForm = new QuizForm(participantName))
            {
                quizForm.ShowDialog(this);
            }
        }

        #endregion
    }
}
