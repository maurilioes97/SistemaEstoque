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
            ((System.ComponentModel.ISupportInitialize)dgvFabricantes).BeginInit();
            SuspendLayout();
            // 
            // txtNome
            // 
            txtNome.Location = new Point(129, 67);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(183, 27);
            txtNome.TabIndex = 0;
            // 
            // dgvFabricantes
            // 
            dgvFabricantes.AllowUserToAddRows = false;
            dgvFabricantes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFabricantes.Location = new Point(72, 116);
            dgvFabricantes.Name = "dgvFabricantes";
            dgvFabricantes.ReadOnly = true;
            dgvFabricantes.RowHeadersWidth = 51;
            dgvFabricantes.Size = new Size(621, 188);
            dgvFabricantes.TabIndex = 1;
            dgvFabricantes.CellClick += dgvFabricantes_CellClick;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(73, 67);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(50, 20);
            lblNome.TabIndex = 2;
            lblNome.Text = "Nome";
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(331, 66);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(94, 29);
            btnSalvar.TabIndex = 3;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(443, 67);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(94, 29);
            btnEditar.TabIndex = 4;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(553, 66);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(94, 29);
            btnExcluir.TabIndex = 5;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // frmCadastroFabricante
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExcluir);
            Controls.Add(btnEditar);
            Controls.Add(btnSalvar);
            Controls.Add(lblNome);
            Controls.Add(dgvFabricantes);
            Controls.Add(txtNome);
            Name = "frmCadastroFabricante";
            Text = "frmCadastroFabricante";
            Shown += frmCadastroFabricante_Shown;
            ((System.ComponentModel.ISupportInitialize)dgvFabricantes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNome;
        private DataGridView dgvFabricantes;
        private Label lblNome;
        private Button btnSalvar;
        private Button btnEditar;
        private Button btnExcluir;
    }
}