namespace NekrasovApp;

public partial class AuthForm : Form
{
    private static readonly Dictionary<string, (string Password, string FullName)> Users =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["nekrasov"] = ("1234", "Некрасов (Участник №1)"),
            ["dolgopolov"] = ("5678", "Долгополов Владислав (Участник №2)"),
            ["student"] = ("git2026", "Гостевой студент")
        };

    public string? AuthenticatedUser { get; private set; }

    public AuthForm()
    {
        InitializeComponent();
        lblMessage.ForeColor = Color.DimGray;
        lblMessage.Text = "Логины: nekrasov / 1234 или dolgopolov / 5678";
    }

    private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
    {
        txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
    }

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

        if (Users.TryGetValue(login, out var user) && user.Password == password)
        {
            AuthenticatedUser = user.FullName;
            lblMessage.ForeColor = Color.DarkGreen;
            lblMessage.Text = $"Вход выполнен: {AuthenticatedUser}";
            DialogResult = DialogResult.OK;
            Close();
        }
        else
        {
            lblMessage.ForeColor = Color.DarkRed;
            lblMessage.Text = "Неверный логин или пароль. Попробуйте снова.";
            txtPassword.Clear();
            txtPassword.Focus();
        }
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
