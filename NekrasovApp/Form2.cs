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
        // Разрешение конфликта слияния: сохранены оба варианта (master и Addfunction)
        this.BackColor = checkBoxColorMode.Checked ? Color.Beige : Color.Red;
    }

    private void Form2_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _parentForm.Show();
    }
}
