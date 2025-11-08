namespace SistemaEstoque
{
    partial class frmPesquisarPeca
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
            dgvResultados = new DataGridView();
            cmbMetodoFiltro = new ComboBox();
            txtPesquisa = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnPesquisar = new Button();
            btnRegistrarIO = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).BeginInit();
            SuspendLayout();
            // 
            // dgvResultados
            // 
            dgvResultados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResultados.Location = new Point(12, 108);
            dgvResultados.Name = "dgvResultados";
            dgvResultados.RowHeadersWidth = 51;
            dgvResultados.Size = new Size(943, 539);
            dgvResultados.TabIndex = 0;
            // 
            // cmbMetodoFiltro
            // 
            cmbMetodoFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMetodoFiltro.FormattingEnabled = true;
            cmbMetodoFiltro.Items.AddRange(new object[] { "Nome", "", "Fabricante", "", "BIN" });
            cmbMetodoFiltro.Location = new Point(541, 28);
            cmbMetodoFiltro.Name = "cmbMetodoFiltro";
            cmbMetodoFiltro.Size = new Size(151, 28);
            cmbMetodoFiltro.TabIndex = 1;
            // 
            // txtPesquisa
            // 
            txtPesquisa.Location = new Point(181, 28);
            txtPesquisa.Name = "txtPesquisa";
            txtPesquisa.Size = new Size(295, 27);
            txtPesquisa.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(492, 31);
            label1.Name = "label1";
            label1.Size = new Size(43, 20);
            label1.TabIndex = 3;
            label1.Text = "Filtro";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 31);
            label2.Name = "label2";
            label2.Size = new Size(163, 20);
            label2.TabIndex = 4;
            label2.Text = "Peça, Fabricante ou Bin:";
            // 
            // btnPesquisar
            // 
            btnPesquisar.Location = new Point(12, 72);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(943, 30);
            btnPesquisar.TabIndex = 5;
            btnPesquisar.Text = "Pesquisar";
            btnPesquisar.UseVisualStyleBackColor = true;
            btnPesquisar.Click += btnPesquisar_Click;
            // 
            // btnRegistrarIO
            // 
            btnRegistrarIO.Location = new Point(11, 669);
            btnRegistrarIO.Name = "btnRegistrarIO";
            btnRegistrarIO.Size = new Size(944, 29);
            btnRegistrarIO.TabIndex = 6;
            btnRegistrarIO.Text = "Movimentar Peça";
            btnRegistrarIO.UseVisualStyleBackColor = true;
            btnRegistrarIO.Click += btnRegistrarIO_Click;
            // 
            // frmPesquisarPeca
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 753);
            Controls.Add(btnRegistrarIO);
            Controls.Add(btnPesquisar);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtPesquisa);
            Controls.Add(cmbMetodoFiltro);
            Controls.Add(dgvResultados);
            Name = "frmPesquisarPeca";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmPesquisarPeca";
            Load += frmPesquisarPeca_Load;
            ((System.ComponentModel.ISupportInitialize)dgvResultados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvResultados;
        private ComboBox cmbMetodoFiltro;
        private TextBox txtPesquisa;
        private Label label1;
        private Label label2;
        private Button btnPesquisar;
        private Button btnRegistrarIO;
    }
}