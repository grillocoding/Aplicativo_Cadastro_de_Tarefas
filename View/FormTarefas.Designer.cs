namespace Aplicativo_de_Cadastro_de_Tarefas
{
    partial class FormTarefas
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
            Tabela = new DataGridView();
            Tarefa = new DataGridViewTextBoxColumn();
            Data = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            btnCadastrar = new Button();
            txtTarefa = new TextBox();
            datapickerData = new DateTimePicker();
            lblNome = new Label();
            lblData = new Label();
            lblStatus = new Label();
            comboBoxStatus = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)Tabela).BeginInit();
            SuspendLayout();
            // 
            // Tabela
            // 
            Tabela.Anchor = AnchorStyles.None;
            Tabela.BackgroundColor = SystemColors.ButtonFace;
            Tabela.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Tabela.Columns.AddRange(new DataGridViewColumn[] { Tarefa, Data, Status });
            Tabela.Location = new Point(42, 92);
            Tabela.Name = "Tabela";
            Tabela.RowHeadersWidth = 62;
            Tabela.Size = new Size(964, 351);
            Tabela.TabIndex = 1;
            // 
            // Tarefa
            // 
            Tarefa.HeaderText = "Tarefas";
            Tarefa.MinimumWidth = 8;
            Tarefa.Name = "Tarefa";
            Tarefa.ReadOnly = true;
            Tarefa.Width = 300;
            // 
            // Data
            // 
            Data.HeaderText = "Data";
            Data.MinimumWidth = 8;
            Data.Name = "Data";
            Data.ReadOnly = true;
            Data.Width = 300;
            // 
            // Status
            // 
            Status.HeaderText = "Status";
            Status.MinimumWidth = 8;
            Status.Name = "Status";
            Status.ReadOnly = true;
            Status.Resizable = DataGridViewTriState.True;
            Status.Width = 300;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Anchor = AnchorStyles.None;
            btnCadastrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCadastrar.Location = new Point(1033, 38);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(181, 70);
            btnCadastrar.TabIndex = 2;
            btnCadastrar.Text = "Cadastrar Tarefa";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // txtTarefa
            // 
            txtTarefa.Anchor = AnchorStyles.None;
            txtTarefa.Font = new Font("Microsoft Sans Serif", 9F);
            txtTarefa.Location = new Point(103, 39);
            txtTarefa.Name = "txtTarefa";
            txtTarefa.Size = new Size(150, 21);
            txtTarefa.TabIndex = 3;
            // 
            // datapickerData
            // 
            datapickerData.Anchor = AnchorStyles.None;
            datapickerData.Font = new Font("Microsoft Sans Serif", 9F);
            datapickerData.Location = new Point(342, 39);
            datapickerData.Name = "datapickerData";
            datapickerData.Size = new Size(309, 21);
            datapickerData.TabIndex = 4;
            // 
            // lblNome
            // 
            lblNome.Anchor = AnchorStyles.None;
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNome.Location = new Point(42, 40);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(55, 19);
            lblNome.TabIndex = 6;
            lblNome.Text = "Tarefa:";
            // 
            // lblData
            // 
            lblData.Anchor = AnchorStyles.None;
            lblData.AutoSize = true;
            lblData.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblData.Location = new Point(292, 41);
            lblData.Name = "lblData";
            lblData.Size = new Size(44, 19);
            lblData.TabIndex = 7;
            lblData.Text = "Data:";
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.None;
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatus.Location = new Point(683, 40);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(53, 19);
            lblStatus.TabIndex = 8;
            lblStatus.Text = "Status:";
            // 
            // comboBoxStatus
            // 
            comboBoxStatus.Anchor = AnchorStyles.None;
            comboBoxStatus.Font = new Font("Microsoft Sans Serif", 9F);
            comboBoxStatus.FormattingEnabled = true;
            comboBoxStatus.Items.AddRange(new object[] { "Ativo", "Parado", "Finalizado" });
            comboBoxStatus.Location = new Point(741, 38);
            comboBoxStatus.Name = "comboBoxStatus";
            comboBoxStatus.Size = new Size(182, 23);
            comboBoxStatus.TabIndex = 9;
            // 
            // FormTarefas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            BackgroundImage = Properties.Resources.tuxzao1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1276, 637);
            Controls.Add(comboBoxStatus);
            Controls.Add(lblStatus);
            Controls.Add(lblData);
            Controls.Add(lblNome);
            Controls.Add(datapickerData);
            Controls.Add(txtTarefa);
            Controls.Add(btnCadastrar);
            Controls.Add(Tabela);
            Font = new Font("Microsoft Sans Serif", 9F);
            Name = "FormTarefas";
            Text = "Cadastrar Tarefas";
            ((System.ComponentModel.ISupportInitialize)Tabela).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView Tabela;
        private Button btnCadastrar;
        private TextBox txtTarefa;
        private DateTimePicker datapickerData;
        private Label lblNome;
        private Label lblData;
        private Label lblStatus;
        private ComboBox comboBoxStatus;
        private DataGridViewTextBoxColumn Tarefa;
        private DataGridViewTextBoxColumn Data;
        private DataGridViewTextBoxColumn Status;
    }
}
