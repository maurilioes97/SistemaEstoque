namespace SistemaEstoque
{
    partial class frmCadastroPeca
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
            btnSalvar = new Button();
            lblNome = new Label();
            txtNome = new TextBox();
            lblDescricao = new Label();
            txtDescricao = new TextBox();
            lblNumMinimo = new Label();
            numEstoqueMinimo = new NumericUpDown();
            lblFabricante = new Label();
            cbFabricante = new ComboBox();
            lblBin = new Label();
            cbBin = new ComboBox();
            dgvPecas = new DataGridView();
            btnNovo = new Button();
            btnExcluir = new Button();
            ((System.ComponentModel.ISupportInitialize)numEstoqueMinimo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPecas).BeginInit();
            SuspendLayout();
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(814, 84);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(75, 28);
            btnSalvar.TabIndex = 0;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(24, 9);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(50, 20);
            lblNome.TabIndex = 1;
            lblNome.Text = "Nome";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(74, 6);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(398, 27);
            txtNome.TabIndex = 2;
            // 
            // lblDescricao
            // 
            lblDescricao.AutoSize = true;
            lblDescricao.Location = new Point(2, 49);
            lblDescricao.Name = "lblDescricao";
            lblDescricao.Size = new Size(74, 20);
            lblDescricao.TabIndex = 3;
            lblDescricao.Text = "Descrição";
            // 
            // txtDescricao
            // 
            txtDescricao.Location = new Point(74, 39);
            txtDescricao.Multiline = true;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.Size = new Size(398, 65);
            txtDescricao.TabIndex = 4;
            // 
            // lblNumMinimo
            // 
            lblNumMinimo.AutoSize = true;
            lblNumMinimo.Location = new Point(490, 88);
            lblNumMinimo.Name = "lblNumMinimo";
            lblNumMinimo.Size = new Size(86, 20);
            lblNumMinimo.TabIndex = 5;
            lblNumMinimo.Text = "Est. Mínimo";
            // 
            // numEstoqueMinimo
            // 
            numEstoqueMinimo.Location = new Point(582, 84);
            numEstoqueMinimo.Name = "numEstoqueMinimo";
            numEstoqueMinimo.Size = new Size(96, 27);
            numEstoqueMinimo.TabIndex = 6;
            numEstoqueMinimo.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // lblFabricante
            // 
            lblFabricante.AutoSize = true;
            lblFabricante.Location = new Point(499, 15);
            lblFabricante.Name = "lblFabricante";
            lblFabricante.Size = new Size(77, 20);
            lblFabricante.TabIndex = 7;
            lblFabricante.Text = "Fabricante";
            // 
            // cbFabricante
            // 
            cbFabricante.FormattingEnabled = true;
            cbFabricante.Location = new Point(582, 12);
            cbFabricante.Name = "cbFabricante";
            cbFabricante.Size = new Size(198, 28);
            cbFabricante.TabIndex = 8;
            // 
            // lblBin
            // 
            lblBin.AutoSize = true;
            lblBin.Location = new Point(546, 53);
            lblBin.Name = "lblBin";
            lblBin.Size = new Size(30, 20);
            lblBin.TabIndex = 9;
            lblBin.Text = "Bin";
            // 
            // cbBin
            // 
            cbBin.FormattingEnabled = true;
            cbBin.Location = new Point(582, 50);
            cbBin.Name = "cbBin";
            cbBin.Size = new Size(96, 28);
            cbBin.TabIndex = 10;
            // 
            // dgvPecas
            // 
            dgvPecas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPecas.Location = new Point(12, 125);
            dgvPecas.Name = "dgvPecas";
            dgvPecas.ReadOnly = true;
            dgvPecas.RowHeadersWidth = 51;
            dgvPecas.Size = new Size(958, 616);
            dgvPecas.TabIndex = 11;
            dgvPecas.CellClick += dgvPecas_CellClick;
            // 
            // btnNovo
            // 
            btnNovo.Location = new Point(733, 84);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(75, 28);
            btnNovo.TabIndex = 12;
            btnNovo.Text = "Novo";
            btnNovo.UseVisualStyleBackColor = true;
            btnNovo.Click += btnNovo_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(895, 84);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(75, 28);
            btnExcluir.TabIndex = 13;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // frmCadastroPeca
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 753);
            Controls.Add(btnExcluir);
            Controls.Add(btnNovo);
            Controls.Add(dgvPecas);
            Controls.Add(cbBin);
            Controls.Add(lblBin);
            Controls.Add(cbFabricante);
            Controls.Add(lblFabricante);
            Controls.Add(numEstoqueMinimo);
            Controls.Add(lblNumMinimo);
            Controls.Add(txtDescricao);
            Controls.Add(lblDescricao);
            Controls.Add(txtNome);
            Controls.Add(lblNome);
            Controls.Add(btnSalvar);
            Name = "frmCadastroPeca";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastrar Peças";
            Load += frmCadastroPeca_Load;
            ((System.ComponentModel.ISupportInitialize)numEstoqueMinimo).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPecas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSalvar;
        private Label lblNome;
        private TextBox txtNome;
        private Label lblDescricao;
        private TextBox txtDescricao;
        private Label lblNumMinimo;
        private NumericUpDown numEstoqueMinimo;
        private Label lblFabricante;
        private ComboBox cbFabricante;
        private Label lblBin;
        private ComboBox cbBin;
        private DataGridView dgvPecas;
        private Button btnNovo;
        private Button btnExcluir;
    }
}