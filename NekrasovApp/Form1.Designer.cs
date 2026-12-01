namespace NekrasovApp;

partial class Form1
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblTitle = null!;
    private Label lblStatus = null!;
    private Button btnGoToForm2 = null!;
    private Button btnChangeBg = null!;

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
        lblTitle = new Label();
        lblStatus = new Label();
        btnGoToForm2 = new Button();
        btnChangeBg = new Button();
        SuspendLayout();

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.Location = new Point(30, 25);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(420, 32);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Лабораторная работа №4 — Некрасов";

        // lblStatus
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 10F);
        lblStatus.Location = new Point(30, 70);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(340, 23);
        lblStatus.TabIndex = 1;
        lblStatus.Text = "Главная форма (Form1). Выберите действие:";

        // btnGoToForm2
        btnGoToForm2.Font = new Font("Segoe UI", 10F);
        btnGoToForm2.Location = new Point(30, 120);
        btnGoToForm2.Name = "btnGoToForm2";
        btnGoToForm2.Size = new Size(240, 42);
        btnGoToForm2.TabIndex = 2;
        btnGoToForm2.Text = "Перейти на Form2";
        btnGoToForm2.UseVisualStyleBackColor = true;
        btnGoToForm2.Click += btnGoToForm2_Click;

        // btnChangeBg
        btnChangeBg.Font = new Font("Segoe UI", 10F);
        btnChangeBg.Location = new Point(290, 120);
        btnChangeBg.Name = "btnChangeBg";
        btnChangeBg.Size = new Size(240, 42);
        btnChangeBg.TabIndex = 3;
        btnChangeBg.Text = "Изменить фон Form1";
        btnChangeBg.UseVisualStyleBackColor = true;
        btnChangeBg.Click += btnChangeBg_Click;

        // Form1
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(600, 360);
        Controls.Add(lblTitle);
        Controls.Add(lblStatus);
        Controls.Add(btnGoToForm2);
        Controls.Add(btnChangeBg);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Form1 — Главная (Некрасов)";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
