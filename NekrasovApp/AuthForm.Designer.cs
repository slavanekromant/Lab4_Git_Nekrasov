namespace NekrasovApp;

partial class AuthForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblHeader = null!;
    private Label lblLogin = null!;
    private Label lblPassword = null!;
    private TextBox txtLogin = null!;
    private TextBox txtPassword = null!;
    private CheckBox chkShowPassword = null!;
    private Button btnLogin = null!;
    private Button btnCancel = null!;
    private Label lblMessage = null!;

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
        lblHeader = new Label();
        lblLogin = new Label();
        lblPassword = new Label();
        txtLogin = new TextBox();
        txtPassword = new TextBox();
        chkShowPassword = new CheckBox();
        btnLogin = new Button();
        btnCancel = new Button();
        lblMessage = new Label();
        SuspendLayout();

        // lblHeader
        lblHeader.AutoSize = true;
        lblHeader.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblHeader.Location = new Point(30, 20);
        lblHeader.Name = "lblHeader";
        lblHeader.Size = new Size(310, 30);
        lblHeader.TabIndex = 0;
        lblHeader.Text = "Авторизация пользователя";

        // lblLogin
        lblLogin.AutoSize = true;
        lblLogin.Font = new Font("Segoe UI", 10F);
        lblLogin.Location = new Point(30, 70);
        lblLogin.Name = "lblLogin";
        lblLogin.Size = new Size(65, 23);
        lblLogin.TabIndex = 1;
        lblLogin.Text = "Логин:";

        // txtLogin
        txtLogin.Font = new Font("Segoe UI", 10F);
        txtLogin.Location = new Point(120, 67);
        txtLogin.Name = "txtLogin";
        txtLogin.Size = new Size(250, 30);
        txtLogin.TabIndex = 2;

        // lblPassword
        lblPassword.AutoSize = true;
        lblPassword.Font = new Font("Segoe UI", 10F);
        lblPassword.Location = new Point(30, 115);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(76, 23);
        lblPassword.TabIndex = 3;
        lblPassword.Text = "Пароль:";

        // txtPassword
        txtPassword.Font = new Font("Segoe UI", 10F);
        txtPassword.Location = new Point(120, 112);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(250, 30);
        txtPassword.TabIndex = 4;
        txtPassword.UseSystemPasswordChar = true;

        // chkShowPassword
        chkShowPassword.AutoSize = true;
        chkShowPassword.Font = new Font("Segoe UI", 9.5F);
        chkShowPassword.Location = new Point(120, 150);
        chkShowPassword.Name = "chkShowPassword";
        chkShowPassword.Size = new Size(165, 25);
        chkShowPassword.TabIndex = 5;
        chkShowPassword.Text = "Показать пароль";
        chkShowPassword.UseVisualStyleBackColor = true;
        chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

        // btnLogin
        btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLogin.Location = new Point(120, 190);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(120, 38);
        btnLogin.TabIndex = 6;
        btnLogin.Text = "Войти";
        btnLogin.UseVisualStyleBackColor = true;
        btnLogin.Click += btnLogin_Click;

        // btnCancel
        btnCancel.Font = new Font("Segoe UI", 10F);
        btnCancel.Location = new Point(250, 190);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(120, 38);
        btnCancel.TabIndex = 7;
        btnCancel.Text = "Отмена";
        btnCancel.UseVisualStyleBackColor = true;
        btnCancel.Click += btnCancel_Click;

        // lblMessage
        lblMessage.AutoSize = true;
        lblMessage.Font = new Font("Segoe UI", 9.5F);
        lblMessage.ForeColor = Color.DarkRed;
        lblMessage.Location = new Point(30, 245);
        lblMessage.Name = "lblMessage";
        lblMessage.Size = new Size(0, 21);
        lblMessage.TabIndex = 8;

        // AuthForm
        AcceptButton = btnLogin;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(420, 290);
        Controls.Add(lblHeader);
        Controls.Add(lblLogin);
        Controls.Add(txtLogin);
        Controls.Add(lblPassword);
        Controls.Add(txtPassword);
        Controls.Add(chkShowPassword);
        Controls.Add(btnLogin);
        Controls.Add(btnCancel);
        Controls.Add(lblMessage);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "AuthForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Авторизация — ветка feature/auth-nekrasov";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
