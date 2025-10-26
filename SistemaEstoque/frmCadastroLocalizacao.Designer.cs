namespace SistemaEstoque
{
    partial class frmCadastroLocalizacao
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
            groupBox1 = new GroupBox();
            btnExcluirPrateleira = new Button();
            btnEditarPrateleira = new Button();
            dgvPrateleiras = new DataGridView();
            btnSalvarPrateleira = new Button();
            txtNomePrateleira = new TextBox();
            lvlNomePrateleira = new Label();
            groupBox2 = new GroupBox();
            txtCodigoBin = new TextBox();
            lblCodigoBin = new Label();
            btnExcluirBin = new Button();
            btnEditarBin = new Button();
            btnSalvarBin = new Button();
            dgvBins = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrateleiras).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBins).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnExcluirPrateleira);
            groupBox1.Controls.Add(btnEditarPrateleira);
            groupBox1.Controls.Add(dgvPrateleiras);
            groupBox1.Controls.Add(btnSalvarPrateleira);
            groupBox1.Controls.Add(txtNomePrateleira);
            groupBox1.Controls.Add(lvlNomePrateleira);
            groupBox1.Location = new Point(12, 82);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(495, 356);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Prateleiras";
            // 
            // btnExcluirPrateleira
            // 
            btnExcluirPrateleira.Location = new Point(387, 26);
            btnExcluirPrateleira.Name = "btnExcluirPrateleira";
            btnExcluirPrateleira.Size = new Size(69, 29);
            btnExcluirPrateleira.TabIndex = 5;
            btnExcluirPrateleira.Text = "Excluir";
            btnExcluirPrateleira.UseVisualStyleBackColor = true;
            btnExcluirPrateleira.Click += btnExcluirPrateleira_Click;
            // 
            // btnEditarPrateleira
            // 
            btnEditarPrateleira.Location = new Point(315, 26);
            btnEditarPrateleira.Name = "btnEditarPrateleira";
            btnEditarPrateleira.Size = new Size(66, 29);
            btnEditarPrateleira.TabIndex = 4;
            btnEditarPrateleira.Text = "Editar";
            btnEditarPrateleira.UseVisualStyleBackColor = true;
            btnEditarPrateleira.Click += btnEditarPrateleira_Click;
            // 
            // dgvPrateleiras
            // 
            dgvPrateleiras.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrateleiras.Location = new Point(6, 61);
            dgvPrateleiras.Name = "dgvPrateleiras";
            dgvPrateleiras.ReadOnly = true;
            dgvPrateleiras.RowHeadersWidth = 51;
            dgvPrateleiras.Size = new Size(454, 289);
            dgvPrateleiras.TabIndex = 3;
            dgvPrateleiras.CellClick += dgvPrateleiras_CellClick;
            // 
            // btnSalvarPrateleira
            // 
            btnSalvarPrateleira.Location = new Point(235, 26);
            btnSalvarPrateleira.Name = "btnSalvarPrateleira";
            btnSalvarPrateleira.Size = new Size(74, 29);
            btnSalvarPrateleira.TabIndex = 2;
            btnSalvarPrateleira.Text = "Salvar";
            btnSalvarPrateleira.UseVisualStyleBackColor = true;
            btnSalvarPrateleira.Click += btnSalvarPrateleira_Click;
            // 
            // txtNomePrateleira
            // 
            txtNomePrateleira.Location = new Point(87, 27);
            txtNomePrateleira.Name = "txtNomePrateleira";
            txtNomePrateleira.Size = new Size(142, 27);
            txtNomePrateleira.TabIndex = 1;
            // 
            // lvlNomePrateleira
            // 
            lvlNomePrateleira.AutoSize = true;
            lvlNomePrateleira.Location = new Point(39, 30);
            lvlNomePrateleira.Name = "lvlNomePrateleira";
            lvlNomePrateleira.Size = new Size(42, 20);
            lvlNomePrateleira.TabIndex = 0;
            lvlNomePrateleira.Text = "Letra";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtCodigoBin);
            groupBox2.Controls.Add(lblCodigoBin);
            groupBox2.Controls.Add(btnExcluirBin);
            groupBox2.Controls.Add(btnEditarBin);
            groupBox2.Controls.Add(btnSalvarBin);
            groupBox2.Controls.Add(dgvBins);
            groupBox2.Location = new Point(554, 82);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(485, 356);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Bins";
            // 
            // txtCodigoBin
            // 
            txtCodigoBin.Location = new Point(84, 26);
            txtCodigoBin.Name = "txtCodigoBin";
            txtCodigoBin.Size = new Size(142, 27);
            txtCodigoBin.TabIndex = 6;
            // 
            // lblCodigoBin
            // 
            lblCodigoBin.AutoSize = true;
            lblCodigoBin.Location = new Point(28, 30);
            lblCodigoBin.Name = "lblCodigoBin";
            lblCodigoBin.Size = new Size(58, 20);
            lblCodigoBin.TabIndex = 6;
            lblCodigoBin.Text = "Código";
            // 
            // btnExcluirBin
            // 
            btnExcluirBin.Location = new Point(382, 26);
            btnExcluirBin.Name = "btnExcluirBin";
            btnExcluirBin.Size = new Size(69, 29);
            btnExcluirBin.TabIndex = 8;
            btnExcluirBin.Text = "Excluir";
            btnExcluirBin.UseVisualStyleBackColor = true;
            btnExcluirBin.Click += btnExcluirBin_Click;
            // 
            // btnEditarBin
            // 
            btnEditarBin.Location = new Point(307, 26);
            btnEditarBin.Name = "btnEditarBin";
            btnEditarBin.Size = new Size(69, 29);
            btnEditarBin.TabIndex = 7;
            btnEditarBin.Text = "Editar";
            btnEditarBin.UseVisualStyleBackColor = true;
            btnEditarBin.Click += btnEditarBin_Click;
            // 
            // btnSalvarBin
            // 
            btnSalvarBin.Location = new Point(232, 26);
            btnSalvarBin.Name = "btnSalvarBin";
            btnSalvarBin.Size = new Size(69, 29);
            btnSalvarBin.TabIndex = 6;
            btnSalvarBin.Text = "Salvar";
            btnSalvarBin.UseVisualStyleBackColor = true;
            btnSalvarBin.Click += btnSalvarBin_Click;
            // 
            // dgvBins
            // 
            dgvBins.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBins.Location = new Point(6, 61);
            dgvBins.Name = "dgvBins";
            dgvBins.ReadOnly = true;
            dgvBins.RowHeadersWidth = 51;
            dgvBins.Size = new Size(449, 289);
            dgvBins.TabIndex = 6;
            dgvBins.CellClick += dgvBins_CellClick;
            // 
            // frmCadastroLocalizacao
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1079, 450);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmCadastroLocalizacao";
            Text = "frmCadastroLocalizacao";
            Shown += frmCadastroLocalizacao_Shown;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPrateleiras).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBins).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button btnExcluirPrateleira;
        private Button btnEditarPrateleira;
        private DataGridView dgvPrateleiras;
        private Button btnSalvarPrateleira;
        private TextBox txtNomePrateleira;
        private Label lvlNomePrateleira;
        private TextBox txtCodigoBin;
        private Label lblCodigoBin;
        private Button btnExcluirBin;
        private Button btnEditarBin;
        private Button btnSalvarBin;
        private DataGridView dgvBins;
    }
}