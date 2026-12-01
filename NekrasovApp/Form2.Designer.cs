namespace NekrasovApp;

partial class Form2
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblForm2Title = null!;
    private Button button1 = null!;
    private Button button2 = null!;
    private CheckBox checkBoxColorMode = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblForm2Title = new Label();
        button1 = new Button();
        button2 = new Button();
        checkBoxColorMode = new CheckBox();
        SuspendLayout();

        // lblForm2Title
        lblForm2Title.AutoSize = true;
        lblForm2Title.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblForm2Title.Location = new Point(30, 25);
        lblForm2Title.Name = "lblForm2Title";
        lblForm2Title.Size = new Size(340, 30);
        lblForm2Title.TabIndex = 0;
        lblForm2Title.Text = "Форма Form2 — Демонстрация Git";

        // button1
        button1.Font = new Font("Segoe UI", 10F);
        button1.Location = new Point(30, 85);
        button1.Name = "button1";
        button1.Size = new Size(280, 42);
        button1.TabIndex = 1;
        button1.Text = "Вернуться на Form1 (Зелёный фон)";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;

        // button2
        button2.Font = new Font("Segoe UI", 10F);
        button2.Location = new Point(30, 145);
        button2.Name = "button2";
        button2.Size = new Size(280, 42);
        button2.TabIndex = 2;
        button2.Text = "Изменить цвет фона Form2";
        button2.UseVisualStyleBackColor = true;
        button2.Click += button2_Click;

        // checkBoxColorMode
        checkBoxColorMode.AutoSize = true;
        checkBoxColorMode.Font = new Font("Segoe UI", 10F);
        checkBoxColorMode.Location = new Point(30, 210);
        checkBoxColorMode.Name = "checkBoxColorMode";
        checkBoxColorMode.Size = new Size(290, 27);
        checkBoxColorMode.TabIndex = 3;
        checkBoxColorMode.Text = "Включить альтернативный цвет (Beige)";
        checkBoxColorMode.UseVisualStyleBackColor = true;

        // Form2
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(540, 300);
        Controls.Add(lblForm2Title);
        Controls.Add(button1);
        Controls.Add(button2);
        Controls.Add(checkBoxColorMode);
        Name = "Form2";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Form2 — Работа с ветками Git";
        FormClosed += Form2_FormClosed;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
