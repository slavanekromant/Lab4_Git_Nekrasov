namespace NekrasovApp;

public partial class Form2 : Form
{
    private readonly Form1 _parentForm;

    public Form2(Form1 parentForm)
    {
        _parentForm = parentForm;
        InitializeComponent();
    }

    private void button1_Click(object? sender, EventArgs e)
    {
        _parentForm.BackColor = Color.LightGreen;
        _parentForm.Show();
        this.Hide();
    }

    private void button2_Click(object? sender, EventArgs e)
    {
        // Базовый цвет фона формы
        this.BackColor = Color.LightGray;
    }

    private void Form2_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _parentForm.Show();
    }
}
