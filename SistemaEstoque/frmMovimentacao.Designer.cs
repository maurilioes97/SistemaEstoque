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
            ((System.ComponentModel.ISupportInitialize)numQuantidade).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistorico).BeginInit();
            SuspendLayout();
            // 
            // cbPeca
            // 
            cbPeca.FormattingEnabled = true;
            cbPeca.Location = new Point(145, 9);
            cbPeca.Name = "cbPeca";
            cbPeca.Size = new Size(367, 28);
            cbPeca.TabIndex = 0;
            // 
            // lblPeca
            // 
            lblPeca.AutoSize = true;
            lblPeca.Location = new Point(98, 9);
            lblPeca.Name = "lblPeca";
            lblPeca.Size = new Size(39, 20);
            lblPeca.TabIndex = 1;
            lblPeca.Text = "Peça";
            // 
            // numQuantidade
            // 
            numQuantidade.Location = new Point(145, 52);
            numQuantidade.Name = "numQuantidade";
            numQuantidade.Size = new Size(76, 27);
            numQuantidade.TabIndex = 2;
            numQuantidade.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblQuantidade
            // 
            lblQuantidade.AutoSize = true;
            lblQuantidade.Location = new Point(100, 54);
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(37, 20);
            lblQuantidade.TabIndex = 3;
            lblQuantidade.Text = "Qtd.";
            // 
            // lblObs
            // 
            lblObs.AutoSize = true;
            lblObs.Location = new Point(50, 95);
            lblObs.Name = "lblObs";
            lblObs.Size = new Size(87, 20);
            lblObs.TabIndex = 4;
            lblObs.Text = "Observação";
            // 
            // txtObservacao
            // 
            txtObservacao.Location = new Point(145, 92);
            txtObservacao.Multiline = true;
            txtObservacao.Name = "txtObservacao";
            txtObservacao.Size = new Size(367, 64);
            txtObservacao.TabIndex = 5;
            // 
            // btnRegistrarEntrada
            // 
            btnRegistrarEntrada.BackColor = Color.FromArgb(192, 255, 192);
            btnRegistrarEntrada.Location = new Point(145, 174);
            btnRegistrarEntrada.Name = "btnRegistrarEntrada";
            btnRegistrarEntrada.Size = new Size(150, 53);
            btnRegistrarEntrada.TabIndex = 6;
            btnRegistrarEntrada.Text = "Entrada";
            btnRegistrarEntrada.UseVisualStyleBackColor = false;
            btnRegistrarEntrada.Click += btnRegistrarEntrada_Click;
            // 
            // btnRegistrarSaida
            // 
            btnRegistrarSaida.BackColor = Color.FromArgb(255, 192, 192);
            btnRegistrarSaida.ForeColor = Color.Black;
            btnRegistrarSaida.Location = new Point(362, 174);
            btnRegistrarSaida.Name = "btnRegistrarSaida";
            btnRegistrarSaida.Size = new Size(150, 53);
            btnRegistrarSaida.TabIndex = 7;
            btnRegistrarSaida.Text = "Saída";
            btnRegistrarSaida.UseVisualStyleBackColor = false;
            btnRegistrarSaida.Click += btnRegistrarSaida_Click;
            // 
            // dgvHistorico
            // 
            dgvHistorico.AllowUserToAddRows = false;
            dgvHistorico.AllowUserToDeleteRows = false;
            dgvHistorico.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorico.Location = new Point(547, 13);
            dgvHistorico.Name = "dgvHistorico";
            dgvHistorico.RowHeadersWidth = 51;
            dgvHistorico.Size = new Size(623, 315);
            dgvHistorico.TabIndex = 8;
            // 
            // frmMovimentacao
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1194, 373);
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
            Text = "frmMovimentacao";
            Shown += frmMovimentacao_Shown;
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
    }
}