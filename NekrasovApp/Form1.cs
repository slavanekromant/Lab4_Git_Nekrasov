namespace NekrasovApp;

public partial class Form1 : Form
{
    private string? _currentUser;

    public Form1()
    {
        InitializeComponent();
    }

    private void btnGoToForm2_Click(object? sender, EventArgs e)
    {
        Form2 form2 = new Form2(this);
        this.Hide();
        form2.Show();
    }

    private void btnChangeBg_Click(object? sender, EventArgs e)
    {
        this.BackColor = this.BackColor == Color.LightBlue
            ? SystemColors.Control
            : Color.LightBlue;
        lblStatus.Text = $"Цвет фона Form1: {this.BackColor.Name} | Пользователь: {_currentUser ?? "Гость"}";
    }

    private void btnOpenAuth_Click(object? sender, EventArgs e)
    {
        using AuthForm authForm = new AuthForm();
        if (authForm.ShowDialog(this) == DialogResult.OK && !string.IsNullOrEmpty(authForm.AuthenticatedUser))
        {
            _currentUser = authForm.AuthenticatedUser;
            lblStatus.ForeColor = Color.DarkGreen;
            lblStatus.Text = $"Авторизован пользователь: {_currentUser}";
        }
    }

    private void btnOpenQuiz_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_currentUser))
        {
            var answer = MessageBox.Show(
                "Вы ещё не выполнили авторизацию. Пройти тест в гостевом режиме?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }
        }

        using QuizForm quizForm = new QuizForm(_currentUser ?? "Гость");
        quizForm.ShowDialog(this);
    }
}
