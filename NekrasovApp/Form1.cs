namespace NekrasovApp;

public partial class Form1 : Form
{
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
        lblStatus.Text = $"Текущий цвет фона Form1: {this.BackColor.Name}";
    }
}
