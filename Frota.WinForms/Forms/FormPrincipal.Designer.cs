namespace Frota.WinForms.Forms
{
    partial class FormPrincipal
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
            pnlPrincipal = new Panel();
            btnSair = new Button();
            btnCadastrar = new Button();
            lblTitle = new Label();
            lblPerfil = new Label();
            pnlPrincipal.SuspendLayout();
            SuspendLayout();
            // 
            // pnlPrincipal
            // 
            pnlPrincipal.BackColor = Color.Aquamarine;
            pnlPrincipal.Controls.Add(btnSair);
            pnlPrincipal.Controls.Add(btnCadastrar);
            pnlPrincipal.Controls.Add(lblTitle);
            pnlPrincipal.Controls.Add(lblPerfil);
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.Location = new Point(0, 0);
            pnlPrincipal.Name = "pnlPrincipal";
            pnlPrincipal.Size = new Size(800, 450);
            pnlPrincipal.TabIndex = 0;
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.LightYellow;
            btnSair.Font = new Font("Arial", 10F, FontStyle.Bold);
            btnSair.ForeColor = Color.OrangeRed;
            btnSair.Location = new Point(696, 48);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(94, 29);
            btnSair.TabIndex = 5;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_click;
            // 
            // btnCadastrar
            // 
            btnCadastrar.BackColor = Color.SpringGreen;
            btnCadastrar.FlatAppearance.BorderSize = 0;
            btnCadastrar.FlatStyle = FlatStyle.Flat;
            btnCadastrar.Font = new Font("Sitka Small", 10F, FontStyle.Bold);
            btnCadastrar.ForeColor = Color.Black;
            btnCadastrar.Location = new Point(609, 9);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(188, 33);
            btnCadastrar.TabIndex = 4;
            btnCadastrar.Text = "Cadastrar Usuário";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.EnabledChanged += btnCadastrar_EnabledChanged;
            btnCadastrar.Click += btnCadastrarUsuario_click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Script MT Bold", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkGreen;
            lblTitle.Location = new Point(279, 28);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(247, 41);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "Gestão de Frotas";
            // 
            // lblPerfil
            // 
            lblPerfil.AutoSize = true;
            lblPerfil.Font = new Font("Perpetua", 11F, FontStyle.Bold);
            lblPerfil.ForeColor = Color.Gold;
            lblPerfil.Location = new Point(12, 9);
            lblPerfil.Name = "lblPerfil";
            lblPerfil.Size = new Size(0, 22);
            lblPerfil.TabIndex = 0;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlPrincipal);
            Name = "FormPrincipal";
            Text = "FormPrincipal";
            pnlPrincipal.ResumeLayout(false);
            pnlPrincipal.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlPrincipal;
        private Label lblPerfil;
        private Button btnCadastrar;
        private Label lblTitle;
        private Button btnSair;
    }
}