namespace SistemaEstoque
{
    partial class frmDashboard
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
            btnAtualizar = new Button();
            gpTotalDeItensEstoque = new GroupBox();
            lblTotalItens = new Label();
            groupBox1 = new GroupBox();
            lblAlertasEstoque = new Label();
            label1 = new Label();
            dgvAlertas = new DataGridView();
            dgvHistorico = new DataGridView();
            label2 = new Label();
            gpTotalDeItensEstoque.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlertas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistorico).BeginInit();
            SuspendLayout();
            // 
            // btnAtualizar
            // 
            btnAtualizar.Location = new Point(876, 5);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(94, 29);
            btnAtualizar.TabIndex = 0;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = true;
            btnAtualizar.Click += btnAtualizar_Click;
            // 
            // gpTotalDeItensEstoque
            // 
            gpTotalDeItensEstoque.Controls.Add(lblTotalItens);
            gpTotalDeItensEstoque.Location = new Point(12, 12);
            gpTotalDeItensEstoque.Name = "gpTotalDeItensEstoque";
            gpTotalDeItensEstoque.Size = new Size(213, 93);
            gpTotalDeItensEstoque.TabIndex = 1;
            gpTotalDeItensEstoque.TabStop = false;
            gpTotalDeItensEstoque.Text = "Total de Itens em Estoque:";
            // 
            // lblTotalItens
            // 
            lblTotalItens.AutoSize = true;
            lblTotalItens.Location = new Point(92, 52);
            lblTotalItens.Name = "lblTotalItens";
            lblTotalItens.Size = new Size(17, 20);
            lblTotalItens.TabIndex = 0;
            lblTotalItens.Text = "0";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblAlertasEstoque);
            groupBox1.Location = new Point(15, 111);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(210, 92);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Peças Com Estoque Baixo:";
            // 
            // lblAlertasEstoque
            // 
            lblAlertasEstoque.AutoSize = true;
            lblAlertasEstoque.Location = new Point(92, 52);
            lblAlertasEstoque.Name = "lblAlertasEstoque";
            lblAlertasEstoque.Size = new Size(17, 20);
            lblAlertasEstoque.TabIndex = 0;
            lblAlertasEstoque.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(262, 17);
            label1.Name = "label1";
            label1.Size = new Size(177, 20);
            label1.TabIndex = 3;
            label1.Text = "Alertas de Estoque Baixo:";
            // 
            // dgvAlertas
            // 
            dgvAlertas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlertas.Location = new Point(262, 40);
            dgvAlertas.Name = "dgvAlertas";
            dgvAlertas.ReadOnly = true;
            dgvAlertas.RowHeadersWidth = 51;
            dgvAlertas.Size = new Size(689, 306);
            dgvAlertas.TabIndex = 4;
            // 
            // dgvHistorico
            // 
            dgvHistorico.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorico.Location = new Point(262, 385);
            dgvHistorico.Name = "dgvHistorico";
            dgvHistorico.ReadOnly = true;
            dgvHistorico.RowHeadersWidth = 51;
            dgvHistorico.Size = new Size(708, 356);
            dgvHistorico.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(262, 362);
            label2.Name = "label2";
            label2.Size = new Size(171, 20);
            label2.TabIndex = 6;
            label2.Text = "Últimas Movimentações:";
            // 
            // frmDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 753);
            Controls.Add(label2);
            Controls.Add(dgvHistorico);
            Controls.Add(dgvAlertas);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Controls.Add(gpTotalDeItensEstoque);
            Controls.Add(btnAtualizar);
            Name = "frmDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard Estoque de Peças";
            Load += frmDashboard_Load;
            gpTotalDeItensEstoque.ResumeLayout(false);
            gpTotalDeItensEstoque.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlertas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistorico).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAtualizar;
        private GroupBox gpTotalDeItensEstoque;
        private Label lblTotalItens;
        private GroupBox groupBox1;
        private Label lblAlertasEstoque;
        private Label label1;
        private DataGridView dgvAlertas;
        private DataGridView dgvHistorico;
        private Label label2;
    }
}