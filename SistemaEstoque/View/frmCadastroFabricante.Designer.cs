namespace SistemaEstoque
{
    partial class frmCadastroFabricante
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
            txtNome = new TextBox();
            dgvFabricantes = new DataGridView();
            lblNome = new Label();
            btnSalvar = new Button();
            btnEditar = new Button();
            btnExcluir = new Button();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvFabricantes).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txtNome
            // 
            txtNome.Location = new Point(54, 27);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(183, 27);
            txtNome.TabIndex = 0;
            // 
            // dgvFabricantes
            // 
            dgvFabricantes.AllowUserToAddRows = false;
            dgvFabricantes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFabricantes.Location = new Point(18, 62);
            dgvFabricantes.Name = "dgvFabricantes";
            dgvFabricantes.ReadOnly = true;
            dgvFabricantes.RowHeadersWidth = 51;
            dgvFabricantes.Size = new Size(412, 655);
            dgvFabricantes.TabIndex = 1;
            dgvFabricantes.CellClick += dgvFabricantes_CellClick;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(7, 30);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(50, 20);
            lblNome.TabIndex = 2;
            lblNome.Text = "Nome";
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(243, 27);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(64, 29);
            btnSalvar.TabIndex = 3;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(313, 26);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(63, 29);
            btnEditar.TabIndex = 4;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(383, 27);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(63, 29);
            btnExcluir.TabIndex = 5;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvFabricantes);
            groupBox1.Controls.Add(btnExcluir);
            groupBox1.Controls.Add(txtNome);
            groupBox1.Controls.Add(btnEditar);
            groupBox1.Controls.Add(lblNome);
            groupBox1.Controls.Add(btnSalvar);
            groupBox1.Location = new Point(271, 5);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(452, 736);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            // 
            // frmCadastroFabricante
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 753);
            Controls.Add(groupBox1);
            Name = "frmCadastroFabricante";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastrar Fabricantes";
            Load += frmCadastroFabricante_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFabricantes).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtNome;
        private DataGridView dgvFabricantes;
        private Label lblNome;
        private Button btnSalvar;
        private Button btnEditar;
        private Button btnExcluir;
        private GroupBox groupBox1;
    }
}