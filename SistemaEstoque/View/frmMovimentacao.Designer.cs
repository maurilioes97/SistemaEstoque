namespace SistemaEstoque
{
    partial class frmMovimentacao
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
            cbPeca = new ComboBox();
            lblPeca = new Label();
            numQuantidade = new NumericUpDown();
            lblQuantidade = new Label();
            lblObs = new Label();
            txtObservacao = new TextBox();
            btnRegistrarEntrada = new Button();
            btnRegistrarSaida = new Button();
            dgvHistorico = new DataGridView();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)numQuantidade).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistorico).BeginInit();
            SuspendLayout();
            // 
            // cbPeca
            // 
            cbPeca.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cbPeca.AutoCompleteSource = AutoCompleteSource.ListItems;
            cbPeca.FormattingEnabled = true;
            cbPeca.Location = new Point(60, 12);
            cbPeca.Name = "cbPeca";
            cbPeca.Size = new Size(450, 28);
            cbPeca.TabIndex = 0;
            // 
            // lblPeca
            // 
            lblPeca.AutoSize = true;
            lblPeca.Location = new Point(15, 17);
            lblPeca.Name = "lblPeca";
            lblPeca.Size = new Size(39, 20);
            lblPeca.TabIndex = 1;
            lblPeca.Text = "Peça";
            // 
            // numQuantidade
            // 
            numQuantidade.Location = new Point(58, 60);
            numQuantidade.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numQuantidade.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantidade.Name = "numQuantidade";
            numQuantidade.Size = new Size(146, 27);
            numQuantidade.TabIndex = 2;
            numQuantidade.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblQuantidade
            // 
            lblQuantidade.AutoSize = true;
            lblQuantidade.Location = new Point(15, 62);
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(37, 20);
            lblQuantidade.TabIndex = 3;
            lblQuantidade.Text = "Qtd.";
            // 
            // lblObs
            // 
            lblObs.AutoSize = true;
            lblObs.Location = new Point(14, 96);
            lblObs.Name = "lblObs";
            lblObs.Size = new Size(38, 20);
            lblObs.TabIndex = 4;
            lblObs.Text = "Obs.";
            // 
            // txtObservacao
            // 
            txtObservacao.Location = new Point(58, 93);
            txtObservacao.Multiline = true;
            txtObservacao.Name = "txtObservacao";
            txtObservacao.Size = new Size(452, 64);
            txtObservacao.TabIndex = 5;
            // 
            // btnRegistrarEntrada
            // 
            btnRegistrarEntrada.BackColor = Color.FromArgb(192, 255, 192);
            btnRegistrarEntrada.Location = new Point(15, 167);
            btnRegistrarEntrada.Name = "btnRegistrarEntrada";
            btnRegistrarEntrada.Size = new Size(175, 31);
            btnRegistrarEntrada.TabIndex = 6;
            btnRegistrarEntrada.Text = "Entrada";
            btnRegistrarEntrada.UseVisualStyleBackColor = false;
            btnRegistrarEntrada.Click += btnRegistrarEntrada_Click;
            // 
            // btnRegistrarSaida
            // 
            btnRegistrarSaida.BackColor = Color.FromArgb(255, 192, 192);
            btnRegistrarSaida.ForeColor = Color.Black;
            btnRegistrarSaida.Location = new Point(250, 167);
            btnRegistrarSaida.Name = "btnRegistrarSaida";
            btnRegistrarSaida.Size = new Size(175, 31);
            btnRegistrarSaida.TabIndex = 7;
            btnRegistrarSaida.Text = "Retirada";
            btnRegistrarSaida.UseVisualStyleBackColor = false;
            btnRegistrarSaida.Click += btnRegistrarSaida_Click;
            // 
            // dgvHistorico
            // 
            dgvHistorico.AllowUserToAddRows = false;
            dgvHistorico.AllowUserToDeleteRows = false;
            dgvHistorico.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorico.Location = new Point(15, 229);
            dgvHistorico.Name = "dgvHistorico";
            dgvHistorico.RowHeadersWidth = 51;
            dgvHistorico.Size = new Size(956, 512);
            dgvHistorico.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 206);
            label1.Name = "label1";
            label1.Size = new Size(202, 20);
            label1.TabIndex = 9;
            label1.Text = "Histórico de movimentações:";
            // 
            // frmMovimentacao
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 753);
            Controls.Add(label1);
            Controls.Add(dgvHistorico);
            Controls.Add(btnRegistrarSaida);
            Controls.Add(btnRegistrarEntrada);
            Controls.Add(txtObservacao);
            Controls.Add(lblObs);
            Controls.Add(lblQuantidade);
            Controls.Add(numQuantidade);
            Controls.Add(lblPeca);
            Controls.Add(cbPeca);
            Name = "frmMovimentacao";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Movimentação de Peças";
            Load += frmMovimentacao_Load;
            ((System.ComponentModel.ISupportInitialize)numQuantidade).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistorico).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbPeca;
        private Label lblPeca;
        private NumericUpDown numQuantidade;
        private Label lblQuantidade;
        private Label lblObs;
        private TextBox txtObservacao;
        private Button btnRegistrarEntrada;
        private Button btnRegistrarSaida;
        private DataGridView dgvHistorico;
        private Label label1;
    }
}