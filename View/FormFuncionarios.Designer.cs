namespace Aplicativo_de_Cadastro_de_Tarefas
{
    partial class FormFuncionarios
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
            btnConfirmar = new Button();
            txtNome = new TextBox();
            txtEmail = new TextBox();
            txtMatricula = new TextBox();
            lblNome = new Label();
            lblEmail = new Label();
            lblMatricula = new Label();
            TabelaFuncionarios = new DataGridView();
            Nome = new DataGridViewTextBoxColumn();
            emails = new DataGridViewTextBoxColumn();
            Matriculas = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)TabelaFuncionarios).BeginInit();
            SuspendLayout();
            // 
            // btnConfirmar
            // 
            btnConfirmar.Anchor = AnchorStyles.None;
            btnConfirmar.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            btnConfirmar.Location = new Point(987, 30);
            btnConfirmar.Margin = new Padding(4, 3, 4, 3);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(95, 70);
            btnConfirmar.TabIndex = 0;
            btnConfirmar.Text = "Registrar";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // txtNome
            // 
            txtNome.Anchor = AnchorStyles.None;
            txtNome.Location = new Point(68, 30);
            txtNome.Margin = new Padding(4, 3, 4, 3);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(211, 22);
            txtNome.TabIndex = 1;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.None;
            txtEmail.Location = new Point(345, 31);
            txtEmail.Margin = new Padding(4, 3, 4, 3);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(332, 22);
            txtEmail.TabIndex = 2;
            // 
            // txtMatricula
            // 
            txtMatricula.Anchor = AnchorStyles.None;
            txtMatricula.Location = new Point(763, 31);
            txtMatricula.Margin = new Padding(4, 3, 4, 3);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(211, 22);
            txtMatricula.TabIndex = 3;
            // 
            // lblNome
            // 
            lblNome.Anchor = AnchorStyles.None;
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            lblNome.Location = new Point(9, 33);
            lblNome.Margin = new Padding(4, 0, 4, 0);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(52, 16);
            lblNome.TabIndex = 5;
            lblNome.Text = "Nome:";
            // 
            // lblEmail
            // 
            lblEmail.Anchor = AnchorStyles.None;
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            lblEmail.Location = new Point(287, 33);
            lblEmail.Margin = new Padding(4, 0, 4, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(50, 16);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email:";
            // 
            // lblMatricula
            // 
            lblMatricula.Anchor = AnchorStyles.None;
            lblMatricula.AutoSize = true;
            lblMatricula.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            lblMatricula.Location = new Point(685, 34);
            lblMatricula.Margin = new Padding(4, 0, 4, 0);
            lblMatricula.Name = "lblMatricula";
            lblMatricula.Size = new Size(70, 16);
            lblMatricula.TabIndex = 7;
            lblMatricula.Text = "Matricula";
            // 
            // TabelaFuncionarios
            // 
            TabelaFuncionarios.Anchor = AnchorStyles.None;
            TabelaFuncionarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            TabelaFuncionarios.Columns.AddRange(new DataGridViewColumn[] { Nome, emails, Matriculas });
            TabelaFuncionarios.Location = new Point(9, 78);
            TabelaFuncionarios.Margin = new Padding(4, 3, 4, 3);
            TabelaFuncionarios.Name = "TabelaFuncionarios";
            TabelaFuncionarios.RowHeadersWidth = 62;
            TabelaFuncionarios.Size = new Size(965, 409);
            TabelaFuncionarios.TabIndex = 8;
            // 
            // Nome
            // 
            Nome.HeaderText = "Nome";
            Nome.MinimumWidth = 8;
            Nome.Name = "Nome";
            Nome.ReadOnly = true;
            Nome.Width = 300;
            // 
            // emails
            // 
            emails.HeaderText = "Email";
            emails.MinimumWidth = 8;
            emails.Name = "emails";
            emails.ReadOnly = true;
            emails.Width = 300;
            // 
            // Matriculas
            // 
            Matriculas.HeaderText = "Matricula";
            Matriculas.MinimumWidth = 8;
            Matriculas.Name = "Matriculas";
            Matriculas.ReadOnly = true;
            Matriculas.Width = 300;
            // 
            // FormFuncionarios
            // 
            AutoScaleDimensions = new SizeF(9F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.tuxzao;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1095, 597);
            Controls.Add(TabelaFuncionarios);
            Controls.Add(lblMatricula);
            Controls.Add(lblEmail);
            Controls.Add(lblNome);
            Controls.Add(txtMatricula);
            Controls.Add(txtEmail);
            Controls.Add(txtNome);
            Controls.Add(btnConfirmar);
            Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            Margin = new Padding(4, 3, 4, 3);
            Name = "FormFuncionarios";
            Text = "Cadastrar Funcionários";
            ((System.ComponentModel.ISupportInitialize)TabelaFuncionarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnConfirmar;
        private TextBox txtNome;
        private TextBox txtEmail;
        private TextBox txtMatricula;
        private Label lblNome;
        private Label lblEmail;
        private Label lblMatricula;
        private DataGridView TabelaFuncionarios;
        private DataGridViewTextBoxColumn Nome;
        private DataGridViewTextBoxColumn emails;
        private DataGridViewTextBoxColumn Matriculas;
    }
}