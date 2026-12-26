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
            components = new System.ComponentModel.Container();
            pnlPrincipal = new Panel();
            pnlAviso = new Panel();
            lblAviso = new Label();
            dgvUsuarios = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colNome = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colAcao = new DataGridViewButtonColumn();
            colPerfil = new DataGridViewTextBoxColumn();
            btnSair = new Button();
            btnCadastrar = new Button();
            lblTitle = new Label();
            lblPerfil = new Label();
            tmrAviso = new System.Windows.Forms.Timer(components);
            btnAtualizar = new Button();
            pnlPrincipal.SuspendLayout();
            pnlAviso.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            SuspendLayout();
            // 
            // pnlPrincipal
            // 
            pnlPrincipal.BackColor = Color.Aquamarine;
            pnlPrincipal.Controls.Add(btnAtualizar);
            pnlPrincipal.Controls.Add(pnlAviso);
            pnlPrincipal.Controls.Add(dgvUsuarios);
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
            // pnlAviso
            // 
            pnlAviso.BackColor = Color.LightCoral;
            pnlAviso.Controls.Add(lblAviso);
            pnlAviso.Location = new Point(0, 3);
            pnlAviso.Name = "pnlAviso";
            pnlAviso.Size = new Size(250, 257);
            pnlAviso.TabIndex = 7;
            pnlAviso.Visible = false;
            // 
            // lblAviso
            // 
            lblAviso.AutoSize = true;
            lblAviso.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            lblAviso.ForeColor = Color.White;
            lblAviso.Location = new Point(24, 47);
            lblAviso.MaximumSize = new Size(200, 0);
            lblAviso.Name = "lblAviso";
            lblAviso.Size = new Size(0, 23);
            lblAviso.TabIndex = 0;
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.BackgroundColor = SystemColors.ButtonFace;
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Columns.AddRange(new DataGridViewColumn[] { colId, colNome, colStatus, colAcao, colPerfil });
            dgvUsuarios.GridColor = SystemColors.ControlLightLight;
            dgvUsuarios.Location = new Point(164, 103);
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.RowHeadersVisible = false;
            dgvUsuarios.RowHeadersWidth = 51;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Size = new Size(488, 286);
            dgvUsuarios.TabIndex = 6;
            dgvUsuarios.CellContentClick += dgvUsuarios_CellContentClick;
            dgvUsuarios.CellFormatting += dgvUsuarios_CellFormatting;
            // 
            // colId
            // 
            colId.DataPropertyName = "Id";
            colId.FillWeight = 20F;
            colId.HeaderText = "ID";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colNome
            // 
            colNome.DataPropertyName = "Nome";
            colNome.FillWeight = 50F;
            colNome.HeaderText = "Nome";
            colNome.MinimumWidth = 6;
            colNome.Name = "colNome";
            colNome.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.DataPropertyName = "Ativo";
            colStatus.FillWeight = 35F;
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colAcao
            // 
            colAcao.FillWeight = 30F;
            colAcao.FlatStyle = FlatStyle.Flat;
            colAcao.HeaderText = "Ação";
            colAcao.MinimumWidth = 6;
            colAcao.Name = "colAcao";
            colAcao.ReadOnly = true;
            colAcao.Resizable = DataGridViewTriState.True;
            colAcao.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // colPerfil
            // 
            colPerfil.DataPropertyName = "Perfil";
            colPerfil.FillWeight = 30F;
            colPerfil.HeaderText = "Perfil";
            colPerfil.MinimumWidth = 6;
            colPerfil.Name = "colPerfil";
            colPerfil.ReadOnly = true;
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
            btnSair.Click += BtnSair_click;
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
            // tmrAviso
            // 
            tmrAviso.Interval = 3000;
            tmrAviso.Tick += tmrAviso_Tick;
            // 
            // btnAtualizar
            // 
            btnAtualizar.BackColor = Color.LightSeaGreen;
            btnAtualizar.Font = new Font("Arial", 10F, FontStyle.Bold);
            btnAtualizar.ForeColor = Color.Black;
            btnAtualizar.Location = new Point(563, 78);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(89, 29);
            btnAtualizar.TabIndex = 8;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = false;
            btnAtualizar.Click += BtnAtualizar_Click;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlPrincipal);
            Name = "FormPrincipal";
            Text = "FormPrincipal";
            Load += FormPrincipal_Load;
            pnlPrincipal.ResumeLayout(false);
            pnlPrincipal.PerformLayout();
            pnlAviso.ResumeLayout(false);
            pnlAviso.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlPrincipal;
        private Label lblPerfil;
        private Button btnCadastrar;
        private Label lblTitle;
        private Button btnSair;
        private DataGridView dgvUsuarios;
        private Panel pnlAviso;
        private Label lblAviso;
        private System.Windows.Forms.Timer tmrAviso;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colNome;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewButtonColumn colAcao;
        private DataGridViewTextBoxColumn colPerfil;
        private Button btnAtualizar;
    }
}