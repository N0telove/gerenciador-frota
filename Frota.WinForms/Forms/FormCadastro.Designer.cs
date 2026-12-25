namespace Frota.WinForms.Forms
{
    partial class FormCadastro
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlCadastro = new Panel();
            btnRetornar = new Button();
            pnlAviso = new Panel();
            lblAviso = new Label();
            lblErro = new Label();
            cbBoxPerfil = new ComboBox();
            btnCadastro = new Button();
            txtBoxLogin = new TextBox();
            txtBoxSenha = new TextBox();
            txtBoxNome = new TextBox();
            lblSenha = new Label();
            lblPerfil = new Label();
            lblLogin = new Label();
            lblNome = new Label();
            lblTitle = new Label();
            tmrAviso = new System.Windows.Forms.Timer(components);
            btnSenha = new Button();
            pnlCadastro.SuspendLayout();
            pnlAviso.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCadastro
            // 
            pnlCadastro.BackColor = Color.Aqua;
            pnlCadastro.Controls.Add(btnSenha);
            pnlCadastro.Controls.Add(btnRetornar);
            pnlCadastro.Controls.Add(pnlAviso);
            pnlCadastro.Controls.Add(lblErro);
            pnlCadastro.Controls.Add(cbBoxPerfil);
            pnlCadastro.Controls.Add(btnCadastro);
            pnlCadastro.Controls.Add(txtBoxLogin);
            pnlCadastro.Controls.Add(txtBoxSenha);
            pnlCadastro.Controls.Add(txtBoxNome);
            pnlCadastro.Controls.Add(lblSenha);
            pnlCadastro.Controls.Add(lblPerfil);
            pnlCadastro.Controls.Add(lblLogin);
            pnlCadastro.Controls.Add(lblNome);
            pnlCadastro.Controls.Add(lblTitle);
            pnlCadastro.Dock = DockStyle.Fill;
            pnlCadastro.Location = new Point(0, 0);
            pnlCadastro.Name = "pnlCadastro";
            pnlCadastro.Size = new Size(788, 450);
            pnlCadastro.TabIndex = 0;
            // 
            // btnRetornar
            // 
            btnRetornar.BackColor = Color.SeaShell;
            btnRetornar.Font = new Font("Rockwell", 10F, FontStyle.Bold);
            btnRetornar.ForeColor = Color.DarkViolet;
            btnRetornar.Location = new Point(430, 343);
            btnRetornar.Name = "btnRetornar";
            btnRetornar.Size = new Size(142, 29);
            btnRetornar.TabIndex = 6;
            btnRetornar.Text = "Retornar";
            btnRetornar.UseVisualStyleBackColor = false;
            btnRetornar.Click += btnRetornar_click;
            // 
            // pnlAviso
            // 
            pnlAviso.BackColor = Color.DeepSkyBlue;
            pnlAviso.Controls.Add(lblAviso);
            pnlAviso.Location = new Point(3, 13);
            pnlAviso.Name = "pnlAviso";
            pnlAviso.Size = new Size(259, 262);
            pnlAviso.TabIndex = 17;
            pnlAviso.Visible = false;
            // 
            // lblAviso
            // 
            lblAviso.AutoSize = true;
            lblAviso.Font = new Font("Viner Hand ITC", 11F, FontStyle.Bold);
            lblAviso.ForeColor = Color.Khaki;
            lblAviso.Location = new Point(56, 33);
            lblAviso.Name = "lblAviso";
            lblAviso.Size = new Size(0, 31);
            lblAviso.TabIndex = 5;
            lblAviso.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblErro
            // 
            lblErro.AutoSize = true;
            lblErro.BackColor = Color.Aqua;
            lblErro.Font = new Font("Segoe UI Black", 10F);
            lblErro.ForeColor = Color.Red;
            lblErro.Location = new Point(251, 299);
            lblErro.Name = "lblErro";
            lblErro.Size = new Size(0, 23);
            lblErro.TabIndex = 16;
            // 
            // cbBoxPerfil
            // 
            cbBoxPerfil.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBoxPerfil.Font = new Font("Segoe UI Variable Display Semib", 10F);
            cbBoxPerfil.ForeColor = Color.RoyalBlue;
            cbBoxPerfil.FormattingEnabled = true;
            cbBoxPerfil.Location = new Point(251, 202);
            cbBoxPerfil.Name = "cbBoxPerfil";
            cbBoxPerfil.Size = new Size(321, 30);
            cbBoxPerfil.TabIndex = 3;
            // 
            // btnCadastro
            // 
            btnCadastro.BackColor = Color.SeaShell;
            btnCadastro.Font = new Font("Rockwell", 10F, FontStyle.Bold);
            btnCadastro.ForeColor = Color.DodgerBlue;
            btnCadastro.Location = new Point(251, 343);
            btnCadastro.Name = "btnCadastro";
            btnCadastro.Size = new Size(148, 29);
            btnCadastro.TabIndex = 5;
            btnCadastro.Text = "Cadastrar";
            btnCadastro.UseVisualStyleBackColor = false;
            btnCadastro.Click += btnCadastrar_click;
            // 
            // txtBoxLogin
            // 
            txtBoxLogin.Location = new Point(251, 160);
            txtBoxLogin.Name = "txtBoxLogin";
            txtBoxLogin.Size = new Size(321, 27);
            txtBoxLogin.TabIndex = 2;
            // 
            // txtBoxSenha
            // 
            txtBoxSenha.Location = new Point(251, 248);
            txtBoxSenha.Name = "txtBoxSenha";
            txtBoxSenha.Size = new Size(321, 27);
            txtBoxSenha.TabIndex = 4;
            txtBoxSenha.UseSystemPasswordChar = true;
            // 
            // txtBoxNome
            // 
            txtBoxNome.Location = new Point(251, 121);
            txtBoxNome.Name = "txtBoxNome";
            txtBoxNome.Size = new Size(321, 27);
            txtBoxNome.TabIndex = 1;
            // 
            // lblSenha
            // 
            lblSenha.Font = new Font("Viner Hand ITC", 10F, FontStyle.Bold);
            lblSenha.Location = new Point(158, 248);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(71, 26);
            lblSenha.TabIndex = 10;
            lblSenha.Text = "Senha";
            // 
            // lblPerfil
            // 
            lblPerfil.Font = new Font("Viner Hand ITC", 10F, FontStyle.Bold);
            lblPerfil.Location = new Point(158, 202);
            lblPerfil.Name = "lblPerfil";
            lblPerfil.Size = new Size(65, 26);
            lblPerfil.TabIndex = 8;
            lblPerfil.Text = "Perfil";
            // 
            // lblLogin
            // 
            lblLogin.Font = new Font("Viner Hand ITC", 10F, FontStyle.Bold);
            lblLogin.Location = new Point(158, 160);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(65, 26);
            lblLogin.TabIndex = 7;
            lblLogin.Text = "Login";
            // 
            // lblNome
            // 
            lblNome.Font = new Font("Viner Hand ITC", 10F, FontStyle.Bold);
            lblNome.Location = new Point(158, 121);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(65, 20);
            lblNome.TabIndex = 4;
            lblNome.Text = "Nome";
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Curlz MT", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Gold;
            lblTitle.Location = new Point(202, 29);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(340, 50);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "Gestão de Frotas";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tmrAviso
            // 
            tmrAviso.Interval = 3000;
            tmrAviso.Tick += tmrAviso_tick;
            // 
            // btnSenha
            // 
            btnSenha.AutoSize = true;
            btnSenha.BackColor = Color.Aqua;
            btnSenha.FlatAppearance.BorderSize = 0;
            btnSenha.FlatStyle = FlatStyle.Flat;
            btnSenha.Font = new Font("Arial", 10F, FontStyle.Bold);
            btnSenha.ForeColor = Color.DarkOrange;
            btnSenha.Location = new Point(613, 248);
            btnSenha.Name = "btnSenha";
            btnSenha.Size = new Size(65, 29);
            btnSenha.TabIndex = 18;
            btnSenha.Text = "Exibir";
            btnSenha.UseVisualStyleBackColor = false;
            btnSenha.Click += btnSenha_click;
            // 
            // FormCadastro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(788, 450);
            Controls.Add(pnlCadastro);
            Name = "FormCadastro";
            Text = "FormCadastro";
            pnlCadastro.ResumeLayout(false);
            pnlCadastro.PerformLayout();
            pnlAviso.ResumeLayout(false);
            pnlAviso.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCadastro;
        private Label lblPerfil;
        private Label lblLogin;
        private Label lblNome;
        private Label lblTitle;
        private Label lblSenha;
        private Button btnCadastro;
        private TextBox txtBoxLogin;
        private TextBox txtBoxSenha;
        private TextBox txtBoxNome;
        private ComboBox cbBoxPerfil;
        private Label lblErro;
        private Panel pnlAviso;
        private Label lblAviso;
        private System.Windows.Forms.Timer tmrAviso;
        private Button btnRetornar;
        private Button btnSenha;
    }
}