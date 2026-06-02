namespace WindowsForms_6
{
    partial class Form1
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
            label1 = new Label();
            label2 = new Label();
            textBox_Nome = new TextBox();
            label3 = new Label();
            label4 = new Label();
            checkBox_casaPropria = new CheckBox();
            dateTime_dn = new DateTimePicker();
            maskedTextBox_Telefone = new MaskedTextBox();
            comboBox_estCivil = new ComboBox();
            checkBox_PossuiVeiculo = new CheckBox();
            groupBox1 = new GroupBox();
            radioButton_Masculino = new RadioButton();
            radioButton_Feminino = new RadioButton();
            radioButton_Outros = new RadioButton();
            button_CadastrarAlterar = new Button();
            button_Excluir = new Button();
            button_Limpar = new Button();
            dataGridView_Pessoa = new DataGridView();
            listBox_lista = new ListBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_Pessoa).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(68, 64);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 0;
            label1.Text = "Nome:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(68, 93);
            label2.Name = "label2";
            label2.Size = new Size(132, 15);
            label2.TabIndex = 1;
            label2.Text = "Data de Nascimento:";
            // 
            // textBox_Nome
            // 
            textBox_Nome.Location = new Point(117, 61);
            textBox_Nome.Name = "textBox_Nome";
            textBox_Nome.Size = new Size(341, 23);
            textBox_Nome.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(68, 124);
            label3.Name = "label3";
            label3.Size = new Size(82, 15);
            label3.TabIndex = 4;
            label3.Text = "Estado Civil:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(68, 152);
            label4.Name = "label4";
            label4.Size = new Size(65, 15);
            label4.TabIndex = 6;
            label4.Text = "Telefone:";
            label4.Click += label4_Click;
            // 
            // checkBox_casaPropria
            // 
            checkBox_casaPropria.AutoSize = true;
            checkBox_casaPropria.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkBox_casaPropria.Location = new Point(68, 179);
            checkBox_casaPropria.Name = "checkBox_casaPropria";
            checkBox_casaPropria.Size = new Size(145, 19);
            checkBox_casaPropria.TabIndex = 7;
            checkBox_casaPropria.Text = "Possui Casa Pròpria";
            checkBox_casaPropria.UseVisualStyleBackColor = true;
            // 
            // dateTime_dn
            // 
            dateTime_dn.Location = new Point(206, 87);
            dateTime_dn.Name = "dateTime_dn";
            dateTime_dn.Size = new Size(252, 23);
            dateTime_dn.TabIndex = 8;
            // 
            // maskedTextBox_Telefone
            // 
            maskedTextBox_Telefone.Location = new Point(139, 149);
            maskedTextBox_Telefone.Mask = "(99) 0000-0000";
            maskedTextBox_Telefone.Name = "maskedTextBox_Telefone";
            maskedTextBox_Telefone.Size = new Size(319, 23);
            maskedTextBox_Telefone.TabIndex = 9;
            // 
            // comboBox_estCivil
            // 
            comboBox_estCivil.FormattingEnabled = true;
            comboBox_estCivil.Location = new Point(156, 120);
            comboBox_estCivil.Name = "comboBox_estCivil";
            comboBox_estCivil.Size = new Size(302, 23);
            comboBox_estCivil.TabIndex = 10;
            // 
            // checkBox_PossuiVeiculo
            // 
            checkBox_PossuiVeiculo.AutoSize = true;
            checkBox_PossuiVeiculo.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkBox_PossuiVeiculo.Location = new Point(281, 179);
            checkBox_PossuiVeiculo.Name = "checkBox_PossuiVeiculo";
            checkBox_PossuiVeiculo.Size = new Size(114, 19);
            checkBox_PossuiVeiculo.TabIndex = 11;
            checkBox_PossuiVeiculo.Text = "Possui Veiculo";
            checkBox_PossuiVeiculo.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioButton_Outros);
            groupBox1.Controls.Add(radioButton_Feminino);
            groupBox1.Controls.Add(radioButton_Masculino);
            groupBox1.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(68, 215);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(390, 75);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sexo";
            // 
            // radioButton_Masculino
            // 
            radioButton_Masculino.AutoSize = true;
            radioButton_Masculino.Location = new Point(18, 37);
            radioButton_Masculino.Name = "radioButton_Masculino";
            radioButton_Masculino.Size = new Size(88, 19);
            radioButton_Masculino.TabIndex = 13;
            radioButton_Masculino.TabStop = true;
            radioButton_Masculino.Text = "Masculino";
            radioButton_Masculino.UseVisualStyleBackColor = true;
            // 
            // radioButton_Feminino
            // 
            radioButton_Feminino.AutoSize = true;
            radioButton_Feminino.Location = new Point(129, 37);
            radioButton_Feminino.Name = "radioButton_Feminino";
            radioButton_Feminino.Size = new Size(81, 19);
            radioButton_Feminino.TabIndex = 14;
            radioButton_Feminino.TabStop = true;
            radioButton_Feminino.Text = "Feminino";
            radioButton_Feminino.UseVisualStyleBackColor = true;
            // 
            // radioButton_Outros
            // 
            radioButton_Outros.AutoSize = true;
            radioButton_Outros.Location = new Point(267, 37);
            radioButton_Outros.Name = "radioButton_Outros";
            radioButton_Outros.Size = new Size(66, 19);
            radioButton_Outros.TabIndex = 15;
            radioButton_Outros.TabStop = true;
            radioButton_Outros.Text = "Outros";
            radioButton_Outros.UseVisualStyleBackColor = true;
            // 
            // button_CadastrarAlterar
            // 
            button_CadastrarAlterar.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_CadastrarAlterar.Location = new Point(68, 296);
            button_CadastrarAlterar.Name = "button_CadastrarAlterar";
            button_CadastrarAlterar.Size = new Size(165, 23);
            button_CadastrarAlterar.TabIndex = 13;
            button_CadastrarAlterar.Text = "Cadastrar | Alterar";
            button_CadastrarAlterar.UseVisualStyleBackColor = true;
            // 
            // button_Excluir
            // 
            button_Excluir.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_Excluir.Location = new Point(239, 296);
            button_Excluir.Name = "button_Excluir";
            button_Excluir.Size = new Size(112, 23);
            button_Excluir.TabIndex = 14;
            button_Excluir.Text = "Excluir ";
            button_Excluir.UseVisualStyleBackColor = true;
            // 
            // button_Limpar
            // 
            button_Limpar.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_Limpar.Location = new Point(357, 296);
            button_Limpar.Name = "button_Limpar";
            button_Limpar.Size = new Size(101, 27);
            button_Limpar.TabIndex = 15;
            button_Limpar.Text = "Limpar";
            button_Limpar.UseVisualStyleBackColor = true;
            // 
            // dataGridView_Pessoa
            // 
            dataGridView_Pessoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_Pessoa.Location = new Point(68, 450);
            dataGridView_Pessoa.Name = "dataGridView_Pessoa";
            dataGridView_Pessoa.Size = new Size(390, 150);
            dataGridView_Pessoa.TabIndex = 16;
            // 
            // listBox_lista
            // 
            listBox_lista.FormattingEnabled = true;
            listBox_lista.ItemHeight = 15;
            listBox_lista.Location = new Point(68, 339);
            listBox_lista.Name = "listBox_lista";
            listBox_lista.Size = new Size(390, 94);
            listBox_lista.TabIndex = 17;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 627);
            Controls.Add(listBox_lista);
            Controls.Add(dataGridView_Pessoa);
            Controls.Add(button_Limpar);
            Controls.Add(button_Excluir);
            Controls.Add(button_CadastrarAlterar);
            Controls.Add(groupBox1);
            Controls.Add(checkBox_PossuiVeiculo);
            Controls.Add(comboBox_estCivil);
            Controls.Add(maskedTextBox_Telefone);
            Controls.Add(dateTime_dn);
            Controls.Add(checkBox_casaPropria);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(textBox_Nome);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_Pessoa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBox_Nome;
        private Label label3;
        private Label label4;
        private CheckBox checkBox_casaPropria;
        private DateTimePicker dateTime_dn;
        private MaskedTextBox maskedTextBox_Telefone;
        private ComboBox comboBox_estCivil;
        private CheckBox checkBox_PossuiVeiculo;
        private GroupBox groupBox1;
        private RadioButton radioButton_Outros;
        private RadioButton radioButton_Feminino;
        private RadioButton radioButton_Masculino;
        private Button button_CadastrarAlterar;
        private Button button_Excluir;
        private Button button_Limpar;
        private DataGridView dataGridView_Pessoa;
        private ListBox listBox_lista;
    }
}
