namespace NekrasovApp;

partial class QuizForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblQuizHeader = null!;
    private Label lblProgress = null!;
    private Label lblQuestion = null!;
    private RadioButton rbOption1 = null!;
    private RadioButton rbOption2 = null!;
    private RadioButton rbOption3 = null!;
    private Button btnNext = null!;
    private Button btnClose = null!;
    private Label lblResult = null!;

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
        lblQuizHeader = new Label();
        lblProgress = new Label();
        lblQuestion = new Label();
        rbOption1 = new RadioButton();
        rbOption2 = new RadioButton();
        rbOption3 = new RadioButton();
        btnNext = new Button();
        btnClose = new Button();
        lblResult = new Label();
        SuspendLayout();

        // lblQuizHeader
        lblQuizHeader.AutoSize = true;
        lblQuizHeader.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblQuizHeader.Location = new Point(25, 18);
        lblQuizHeader.Name = "lblQuizHeader";
        lblQuizHeader.Size = new Size(440, 30);
        lblQuizHeader.TabIndex = 0;
        lblQuizHeader.Text = "Тест по Git и GitHub (Долгополов Владислав)";

        // lblProgress
        lblProgress.AutoSize = true;
        lblProgress.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        lblProgress.ForeColor = Color.DimGray;
        lblProgress.Location = new Point(25, 55);
        lblProgress.Name = "lblProgress";
        lblProgress.Size = new Size(200, 21);
        lblProgress.TabIndex = 1;
        lblProgress.Text = "Вопрос 1 из 5";

        // lblQuestion
        lblQuestion.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblQuestion.Location = new Point(25, 85);
        lblQuestion.Name = "lblQuestion";
        lblQuestion.Size = new Size(560, 55);
        lblQuestion.TabIndex = 2;
        lblQuestion.Text = "Текст вопроса";

        // rbOption1
        rbOption1.AutoSize = true;
        rbOption1.Font = new Font("Segoe UI", 10F);
        rbOption1.Location = new Point(35, 150);
        rbOption1.Name = "rbOption1";
        rbOption1.Size = new Size(200, 27);
        rbOption1.TabIndex = 3;
        rbOption1.Text = "Вариант 1";
        rbOption1.UseVisualStyleBackColor = true;

        // rbOption2
        rbOption2.AutoSize = true;
        rbOption2.Font = new Font("Segoe UI", 10F);
        rbOption2.Location = new Point(35, 185);
        rbOption2.Name = "rbOption2";
        rbOption2.Size = new Size(200, 27);
        rbOption2.TabIndex = 4;
        rbOption2.Text = "Вариант 2";
        rbOption2.UseVisualStyleBackColor = true;

        // rbOption3
        rbOption3.AutoSize = true;
        rbOption3.Font = new Font("Segoe UI", 10F);
        rbOption3.Location = new Point(35, 220);
        rbOption3.Name = "rbOption3";
        rbOption3.Size = new Size(200, 27);
        rbOption3.TabIndex = 5;
        rbOption3.Text = "Вариант 3";
        rbOption3.UseVisualStyleBackColor = true;

        // btnNext
        btnNext.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnNext.Location = new Point(25, 265);
        btnNext.Name = "btnNext";
        btnNext.Size = new Size(180, 40);
        btnNext.TabIndex = 6;
        btnNext.Text = "Ответить и далее";
        btnNext.UseVisualStyleBackColor = true;
        btnNext.Click += btnNext_Click;

        // btnClose
        btnClose.Font = new Font("Segoe UI", 10F);
        btnClose.Location = new Point(220, 265);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(140, 40);
        btnClose.TabIndex = 7;
        btnClose.Text = "Закрыть";
        btnClose.UseVisualStyleBackColor = true;
        btnClose.Click += btnClose_Click;

        // lblResult
        lblResult.AutoSize = true;
        lblResult.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblResult.ForeColor = Color.DarkBlue;
        lblResult.Location = new Point(25, 320);
        lblResult.Name = "lblResult";
        lblResult.Size = new Size(0, 25);
        lblResult.TabIndex = 8;

        // QuizForm
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(620, 370);
        Controls.Add(lblQuizHeader);
        Controls.Add(lblProgress);
        Controls.Add(lblQuestion);
        Controls.Add(rbOption1);
        Controls.Add(rbOption2);
        Controls.Add(rbOption3);
        Controls.Add(btnNext);
        Controls.Add(btnClose);
        Controls.Add(lblResult);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "QuizForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Тест по Git — ветка feature/quiz-dolgopolov";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
