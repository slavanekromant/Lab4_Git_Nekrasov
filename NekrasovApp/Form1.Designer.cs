namespace NekrasovApp;

partial class Form1
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblTitle = null!;
    private Label lblTeam = null!;
    private Label lblStatus = null!;
    private Button btnGoToForm2 = null!;
    private Button btnChangeBg = null!;
    private Button btnOpenAuth = null!;
    private Button btnOpenQuiz = null!;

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
        lblTeam = new Label();
        lblStatus = new Label();
        btnGoToForm2 = new Button();
        btnChangeBg = new Button();
        btnOpenAuth = new Button();
        btnOpenQuiz = new Button();
        SuspendLayout();

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.Location = new Point(30, 20);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(460, 32);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Лабораторная работа №4 — Работа с Git и GitHub";

        // lblTeam
        lblTeam.AutoSize = true;
        lblTeam.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        lblTeam.ForeColor = Color.DimGray;
        lblTeam.Location = new Point(30, 56);
        lblTeam.Name = "lblTeam";
        lblTeam.Size = new Size(460, 21);
        lblTeam.TabIndex = 1;
        lblTeam.Text = "Команда: Некрасов (Авторизация) + Долгополов Владислав (Тест)";

        // lblStatus
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 10F);
        lblStatus.Location = new Point(30, 90);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(400, 23);
        lblStatus.TabIndex = 2;
        lblStatus.Text = "Текущий пользователь: не авторизован (Гость)";

        // btnGoToForm2
        btnGoToForm2.Font = new Font("Segoe UI", 10F);
        btnGoToForm2.Location = new Point(30, 135);
        btnGoToForm2.Name = "btnGoToForm2";
        btnGoToForm2.Size = new Size(320, 46);
        btnGoToForm2.TabIndex = 3;
        btnGoToForm2.Text = "Перейти на Form2 (Ветка Addfunction)";
        btnGoToForm2.UseVisualStyleBackColor = true;
        btnGoToForm2.Click += btnGoToForm2_Click;

        // btnChangeBg
        btnChangeBg.Font = new Font("Segoe UI", 10F);
        btnChangeBg.Location = new Point(370, 135);
        btnChangeBg.Name = "btnChangeBg";
        btnChangeBg.Size = new Size(320, 46);
        btnChangeBg.TabIndex = 4;
        btnChangeBg.Text = "Изменить фон Form1";
        btnChangeBg.UseVisualStyleBackColor = true;
        btnChangeBg.Click += btnChangeBg_Click;

        // btnOpenAuth
        btnOpenAuth.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnOpenAuth.Location = new Point(30, 200);
        btnOpenAuth.Name = "btnOpenAuth";
        btnOpenAuth.Size = new Size(320, 46);
        btnOpenAuth.TabIndex = 5;
        btnOpenAuth.Text = "Авторизация (Некрасов)";
        btnOpenAuth.UseVisualStyleBackColor = true;
        btnOpenAuth.Click += btnOpenAuth_Click;

        // btnOpenQuiz
        btnOpenQuiz.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnOpenQuiz.Location = new Point(370, 200);
        btnOpenQuiz.Name = "btnOpenQuiz";
        btnOpenQuiz.Size = new Size(320, 46);
        btnOpenQuiz.TabIndex = 6;
        btnOpenQuiz.Text = "Тест по Git (Долгополов В.)";
        btnOpenQuiz.UseVisualStyleBackColor = true;
        btnOpenQuiz.Click += btnOpenQuiz_Click;

        // Form1
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(720, 290);
        Controls.Add(lblTitle);
        Controls.Add(lblTeam);
        Controls.Add(lblStatus);
        Controls.Add(btnGoToForm2);
        Controls.Add(btnChangeBg);
        Controls.Add(btnOpenAuth);
        Controls.Add(btnOpenQuiz);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Form1 — Командный проект (Некрасов & Долгополов)";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
