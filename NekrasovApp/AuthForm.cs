namespace NekrasovApp
{
    /// <summary>
    /// Форма авторизации пользователей команды (ветка feature/auth-nekrasov).
    /// </summary>
    public partial class AuthForm : Form
    {
        #region Поля и свойства

        /// <summary>
        /// Словарь учётных записей студентов (логин — пароль и отображаемое имя).
        /// </summary>
        private static readonly Dictionary<string, (string Password, string FullName)> users =
            new Dictionary<string, (string Password, string FullName)>(StringComparer.OrdinalIgnoreCase)
            {
                ["nekrasov"] = ("1234", "Некрасов (гр. 232909072092)"),
                ["dolgopolov"] = ("5678", "Долгополов Владислав (гр. 232909072092)"),
                ["student"] = ("git2026", "Гостевой студент")
            };

        /// <summary>
        /// Имя пользователя, успешно прошедшего авторизацию.
        /// </summary>
        public string AuthenticatedUser { get; private set; } = "";

        #endregion

        #region Конструктор

        /// <summary>
        /// Инициализирует новый экземпляр формы авторизации <see cref="AuthForm"/>.
        /// </summary>
        public AuthForm()
        {
            InitializeComponent();
            lblMessage.ForeColor = Color.DimGray;
            lblMessage.Text = "Логины: nekrasov / 1234 или dolgopolov / 5678";
        }

        #endregion

        #region Обработчики событий

        /// <summary>
        /// Переключает видимость символов в поле ввода пароля.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        /// <summary>
        /// Выполняет проверку введённых логина и пароля пользователя.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
            {
                lblMessage.ForeColor = Color.DarkRed;
                lblMessage.Text = "Введите логин и пароль.";
                return;
            }

            if (users.TryGetValue(login, out var user) && user.Password == password)
            {
                this.AuthenticatedUser = user.FullName;
                lblMessage.ForeColor = Color.DarkGreen;
                lblMessage.Text = $"Вход выполнен: {this.AuthenticatedUser}";
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                lblMessage.ForeColor = Color.DarkRed;
                lblMessage.Text = "Неверный логин или пароль. Попробуйте снова.";
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        /// <summary>
        /// Отменяет авторизацию и закрывает форму.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void btnCancel_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        #endregion
    }
}
