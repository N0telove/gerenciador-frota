namespace Frota.WinForms;

partial class FormLogin
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        pnlLogin = new Panel();
        btnSenha = new Button();
        lblErro = new Label();
        lblTitle = new Label();
        lblSenha = new Label();
        lblLogin = new Label();
        btnEntrarLogin = new Button();
        txtBoxSenha = new TextBox();
        txtboxLogin = new TextBox();
        pnlLogin.SuspendLayout();
        SuspendLayout();
        // 
        // pnlLogin
        // 
        pnlLogin.Controls.Add(btnSenha);
        pnlLogin.Controls.Add(lblErro);
        pnlLogin.Controls.Add(lblTitle);
        pnlLogin.Controls.Add(lblSenha);
        pnlLogin.Controls.Add(lblLogin);
        pnlLogin.Controls.Add(btnEntrarLogin);
        pnlLogin.Controls.Add(txtBoxSenha);
        pnlLogin.Controls.Add(txtboxLogin);
        pnlLogin.Location = new Point(1, 2);
        pnlLogin.Name = "pnlLogin";
        pnlLogin.Size = new Size(798, 446);
        pnlLogin.TabIndex = 0;
        // 
        // btnSenha
        // 
        btnSenha.AutoSize = true;
        btnSenha.BackColor = Color.CornflowerBlue;
        btnSenha.FlatAppearance.BorderSize = 0;
        btnSenha.FlatStyle = FlatStyle.Flat;
        btnSenha.Font = new Font("Arial", 10F, FontStyle.Bold);
        btnSenha.ForeColor = Color.Crimson;
        btnSenha.Location = new Point(603, 191);
        btnSenha.Name = "btnSenha";
        btnSenha.Size = new Size(65, 29);
        btnSenha.TabIndex = 2;
        btnSenha.Text = "Exibir";
        btnSenha.UseVisualStyleBackColor = false;
        btnSenha.Click += btnSenha_click;
        // 
        // lblErro
        // 
        lblErro.AutoSize = true;
        lblErro.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblErro.ForeColor = Color.Red;
        lblErro.Location = new Point(264, 244);
        lblErro.Name = "lblErro";
        lblErro.Size = new Size(0, 23);
        lblErro.TabIndex = 6;
        // 
        // lblTitle
        // 
        lblTitle.Font = new Font("Showcard Gothic", 15F);
        lblTitle.ForeColor = SystemColors.Control;
        lblTitle.Location = new Point(210, 30);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(400, 50);
        lblTitle.TabIndex = 5;
        lblTitle.Text = "Gestão de Frota";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblSenha
        // 
        lblSenha.Font = new Font("Segoe Script", 10F, FontStyle.Bold);
        lblSenha.Location = new Point(183, 191);
        lblSenha.Name = "lblSenha";
        lblSenha.Size = new Size(70, 25);
        lblSenha.TabIndex = 4;
        lblSenha.Text = "Senha";
        lblSenha.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblLogin
        // 
        lblLogin.Font = new Font("Segoe Script", 10F, FontStyle.Bold);
        lblLogin.Location = new Point(183, 131);
        lblLogin.Name = "lblLogin";
        lblLogin.Size = new Size(70, 25);
        lblLogin.TabIndex = 3;
        lblLogin.Text = "Login";
        lblLogin.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnEntrarLogin
        // 
        btnEntrarLogin.BackColor = Color.LavenderBlush;
        btnEntrarLogin.Font = new Font("Segoe Script", 10F, FontStyle.Bold);
        btnEntrarLogin.ForeColor = Color.Gold;
        btnEntrarLogin.Location = new Point(337, 291);
        btnEntrarLogin.Name = "btnEntrarLogin";
        btnEntrarLogin.Size = new Size(146, 39);
        btnEntrarLogin.TabIndex = 3;
        btnEntrarLogin.Text = "Entrar";
        btnEntrarLogin.UseVisualStyleBackColor = false;
        btnEntrarLogin.Click += btnEntrarLogin_Click;
        // 
        // txtBoxSenha
        // 
        txtBoxSenha.Location = new Point(261, 191);
        txtBoxSenha.Name = "txtBoxSenha";
        txtBoxSenha.Size = new Size(322, 27);
        txtBoxSenha.TabIndex = 1;
        txtBoxSenha.UseSystemPasswordChar = true;
        // 
        // txtboxLogin
        // 
        txtboxLogin.Location = new Point(261, 131);
        txtboxLogin.Name = "txtboxLogin";
        txtboxLogin.Size = new Size(322, 27);
        txtboxLogin.TabIndex = 0;
        // 
        // FormLogin
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.CornflowerBlue;
        ClientSize = new Size(800, 450);
        Controls.Add(pnlLogin);
        Name = "FormLogin";
        Text = "Form1";
        pnlLogin.ResumeLayout(false);
        pnlLogin.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlLogin;
    private Label lblTitle;
    private Label lblLogin;
    private Label lblSenha;
    private Button btnEntrarLogin;
    private TextBox txtBoxSenha;
    private TextBox txtboxLogin;
    private Label lblErro;
    private Button btnSenha;
}
