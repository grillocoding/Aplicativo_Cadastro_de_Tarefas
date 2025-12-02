namespace Aplicativo_de_Cadastro_de_Tarefas
{
    partial class FormAtribuirTarefa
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
            cmbFuncionarios = new ComboBox();
            cmbTarefas = new ComboBox();
            btnAtribuir = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            Tabela = new DataGridView();
            NomeFc = new DataGridViewTextBoxColumn();
            TarefaAtribuida = new DataGridViewTextBoxColumn();
            Data = new DataGridViewTextBoxColumn();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)Tabela).BeginInit();
            SuspendLayout();
            // 
            // cmbFuncionarios
            // 
            cmbFuncionarios.Anchor = AnchorStyles.None;
            cmbFuncionarios.FormattingEnabled = true;
            cmbFuncionarios.Location = new Point(94, 28);
            cmbFuncionarios.Margin = new Padding(3, 2, 3, 2);
            cmbFuncionarios.Name = "cmbFuncionarios";
            cmbFuncionarios.Size = new Size(265, 26);
            cmbFuncionarios.TabIndex = 0;
            // 
            // cmbTarefas
            // 
            cmbTarefas.Anchor = AnchorStyles.None;
            cmbTarefas.FormattingEnabled = true;
            cmbTarefas.Location = new Point(460, 28);
            cmbTarefas.Margin = new Padding(3, 2, 3, 2);
            cmbTarefas.Name = "cmbTarefas";
            cmbTarefas.Size = new Size(257, 26);
            cmbTarefas.TabIndex = 1;
            // 
            // btnAtribuir
            // 
            btnAtribuir.Anchor = AnchorStyles.None;
            btnAtribuir.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAtribuir.Location = new Point(762, 12);
            btnAtribuir.Margin = new Padding(3, 2, 3, 2);
            btnAtribuir.Name = "btnAtribuir";
            btnAtribuir.Size = new Size(179, 56);
            btnAtribuir.TabIndex = 2;
            btnAtribuir.Text = "Atribuir";
            btnAtribuir.UseVisualStyleBackColor = true;
            btnAtribuir.Click += btnAtribuir_Click;
            // 
            // Tabela
            // 
            Tabela.Anchor = AnchorStyles.None;
            Tabela.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Tabela.Columns.AddRange(new DataGridViewColumn[] { NomeFc, TarefaAtribuida, Data });
            Tabela.Location = new Point(32, 87);
            Tabela.Margin = new Padding(3, 2, 3, 2);
            Tabela.Name = "Tabela";
            Tabela.RowHeadersWidth = 62;
            Tabela.Size = new Size(864, 406);
            Tabela.TabIndex = 3;
            Tabela.CellContentClick += Tabela_CellContentClick;
            // 
            // NomeFc
            // 
            NomeFc.HeaderText = "Nome do Funcionario";
            NomeFc.MinimumWidth = 8;
            NomeFc.Name = "NomeFc";
            NomeFc.ReadOnly = true;
            NomeFc.Width = 300;
            // 
            // TarefaAtribuida
            // 
            TarefaAtribuida.HeaderText = "Tarefa Atribuida";
            TarefaAtribuida.MinimumWidth = 8;
            TarefaAtribuida.Name = "TarefaAtribuida";
            TarefaAtribuida.ReadOnly = true;
            TarefaAtribuida.Width = 300;
            // 
            // Data
            // 
            Data.HeaderText = "Data da Atribuição";
            Data.MinimumWidth = 8;
            Data.Name = "Data";
            Data.ReadOnly = true;
            Data.Width = 200;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(32, 31);
            label1.Name = "label1";
            label1.Size = new Size(56, 20);
            label1.TabIndex = 4;
            label1.Text = "Nome:";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(397, 31);
            label2.Name = "label2";
            label2.Size = new Size(57, 20);
            label2.TabIndex = 5;
            label2.Text = "Tarefa:";
            // 
            // FormAtribuirTarefa
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.tuxzao;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1065, 520);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Tabela);
            Controls.Add(btnAtribuir);
            Controls.Add(cmbTarefas);
            Controls.Add(cmbFuncionarios);
            Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormAtribuirTarefa";
            Text = "Atribuir Tarefas";
            ((System.ComponentModel.ISupportInitialize)Tabela).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbFuncionarios;
        private ComboBox cmbTarefas;
        private Button btnAtribuir;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private DataGridView Tabela;
        private Label label1;
        private Label label2;
        private DataGridViewTextBoxColumn NomeFc;
        private DataGridViewTextBoxColumn TarefaAtribuida;
        private DataGridViewTextBoxColumn Data;
    }
}