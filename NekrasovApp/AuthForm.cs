namespace NekrasovApp;

public partial class AuthForm : Form
{
    public string? AuthenticatedUser { get; private set; }

    public AuthForm()
    {
        InitializeComponent();
    }

    private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
    {
        txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        // Заглушка перед добавлением словаря учётных записей
        lblMessage.Text = "Проверка учётных данных...";
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
