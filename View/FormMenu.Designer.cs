namespace Aplicativo_de_Cadastro_de_Tarefas
{
    partial class FormMenu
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
            panelMenu = new Panel();
            btnAssociar = new Button();
            btnFuncionarios = new Button();
            btnTarefas = new Button();
            panelLogo = new Panel();
            panelTitle = new Panel();
            lblTitle = new Label();
            panelAplicativo = new Panel();
            panelMenu.SuspendLayout();
            panelTitle.SuspendLayout();
            panelAplicativo.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(51, 51, 76);
            panelMenu.Controls.Add(btnAssociar);
            panelMenu.Controls.Add(btnFuncionarios);
            panelMenu.Controls.Add(btnTarefas);
            panelMenu.Controls.Add(panelLogo);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(222, 676);
            panelMenu.TabIndex = 0;
            // 
            // btnAssociar
            // 
            btnAssociar.BackColor = Color.FromArgb(51, 51, 76);
            btnAssociar.Dock = DockStyle.Top;
            btnAssociar.FlatAppearance.BorderSize = 0;
            btnAssociar.FlatStyle = FlatStyle.Flat;
            btnAssociar.Font = new Font("Microsoft Sans Serif", 12F);
            btnAssociar.ForeColor = SystemColors.ControlLightLight;
            btnAssociar.ImageAlign = ContentAlignment.MiddleLeft;
            btnAssociar.Location = new Point(0, 305);
            btnAssociar.Name = "btnAssociar";
            btnAssociar.Size = new Size(222, 112);
            btnAssociar.TabIndex = 3;
            btnAssociar.Text = "Associar Tarefas";
            btnAssociar.UseVisualStyleBackColor = false;
            btnAssociar.Click += btnAssociar_Click;
            // 
            // btnFuncionarios
            // 
            btnFuncionarios.BackColor = Color.FromArgb(51, 51, 76);
            btnFuncionarios.Dock = DockStyle.Top;
            btnFuncionarios.FlatAppearance.BorderSize = 0;
            btnFuncionarios.FlatStyle = FlatStyle.Flat;
            btnFuncionarios.Font = new Font("Microsoft Sans Serif", 12F);
            btnFuncionarios.ForeColor = SystemColors.ControlLightLight;
            btnFuncionarios.ImageAlign = ContentAlignment.MiddleLeft;
            btnFuncionarios.Location = new Point(0, 193);
            btnFuncionarios.Name = "btnFuncionarios";
            btnFuncionarios.Size = new Size(222, 112);
            btnFuncionarios.TabIndex = 2;
            btnFuncionarios.Text = "Cadastrar Funcionários";
            btnFuncionarios.UseVisualStyleBackColor = false;
            btnFuncionarios.Click += btnFuncionarios_Click;
            // 
            // btnTarefas
            // 
            btnTarefas.BackColor = Color.FromArgb(51, 51, 76);
            btnTarefas.Dock = DockStyle.Top;
            btnTarefas.FlatAppearance.BorderSize = 0;
            btnTarefas.FlatStyle = FlatStyle.Flat;
            btnTarefas.Font = new Font("Microsoft Sans Serif", 12F);
            btnTarefas.ForeColor = SystemColors.ControlLightLight;
            btnTarefas.ImageAlign = ContentAlignment.MiddleLeft;
            btnTarefas.Location = new Point(0, 81);
            btnTarefas.Name = "btnTarefas";
            btnTarefas.Size = new Size(222, 112);
            btnTarefas.TabIndex = 1;
            btnTarefas.Text = "Cadastrar Tarefas";
            btnTarefas.UseVisualStyleBackColor = false;
            btnTarefas.Click += btnTarefas_Click;
            // 
            // panelLogo
            // 
            panelLogo.BackColor = Color.FromArgb(39, 39, 58);
            panelLogo.BackgroundImage = Properties.Resources.Linux_mascot_tux;
            panelLogo.BackgroundImageLayout = ImageLayout.Zoom;
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Location = new Point(0, 0);
            panelLogo.Name = "panelLogo";
            panelLogo.Size = new Size(222, 81);
            panelLogo.TabIndex = 0;
            // 
            // panelTitle
            // 
            panelTitle.BackColor = Color.FromArgb(51, 51, 76);
            panelTitle.Controls.Add(lblTitle);
            panelTitle.Dock = DockStyle.Top;
            panelTitle.Location = new Point(0, 0);
            panelTitle.Name = "panelTitle";
            panelTitle.Size = new Size(1284, 60);
            panelTitle.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.None;
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(596, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(139, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Menu Inicial";
            // 
            // panelAplicativo
            // 
            panelAplicativo.Controls.Add(panelTitle);
            panelAplicativo.Dock = DockStyle.Fill;
            panelAplicativo.Location = new Point(222, 0);
            panelAplicativo.Name = "panelAplicativo";
            panelAplicativo.Size = new Size(1284, 676);
            panelAplicativo.TabIndex = 1;
            // 
            // FormMenu
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1506, 676);
            Controls.Add(panelAplicativo);
            Controls.Add(panelMenu);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "FormMenu";
            Text = "Menu";
            panelMenu.ResumeLayout(false);
            panelTitle.ResumeLayout(false);
            panelTitle.PerformLayout();
            panelAplicativo.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMenu;
        private Button btnTarefas;
        private Panel panelLogo;
        private Button btnAssociar;
        private Button btnFuncionarios;
        private Panel panelTitle;
        private Label lblTitle;
        private Panel panelAplicativo;
    }
}