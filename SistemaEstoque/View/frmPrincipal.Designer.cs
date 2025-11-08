namespace SistemaEstoque
{
    partial class frmPrincipal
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
            menuStrip1 = new MenuStrip();
            cadastrosToolStripMenuItem = new ToolStripMenuItem();
            fabricantesToolStripMenuItem = new ToolStripMenuItem();
            prateleirasEBinsToolStripMenuItem = new ToolStripMenuItem();
            peçasToolStripMenuItem = new ToolStripMenuItem();
            usuáriosToolStripMenuItem = new ToolStripMenuItem();
            movimentaçãoToolStripMenuItem = new ToolStripMenuItem();
            registrarEntradaSaídaToolStripMenuItem = new ToolStripMenuItem();
            pesquisarToolStripMenuItem = new ToolStripMenuItem();
            daToolStripMenuItem = new ToolStripMenuItem();
            sairToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.AutoSize = false;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { cadastrosToolStripMenuItem, movimentaçãoToolStripMenuItem, pesquisarToolStripMenuItem, daToolStripMenuItem, sairToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(982, 52);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // cadastrosToolStripMenuItem
            // 
            cadastrosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { fabricantesToolStripMenuItem, prateleirasEBinsToolStripMenuItem, peçasToolStripMenuItem, usuáriosToolStripMenuItem });
            cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            cadastrosToolStripMenuItem.Size = new Size(88, 48);
            cadastrosToolStripMenuItem.Text = "&Cadastros";
            // 
            // fabricantesToolStripMenuItem
            // 
            fabricantesToolStripMenuItem.Name = "fabricantesToolStripMenuItem";
            fabricantesToolStripMenuItem.Size = new Size(224, 26);
            fabricantesToolStripMenuItem.Text = "&Fabricantes";
            fabricantesToolStripMenuItem.Click += fabricantesToolStripMenuItem_Click;
            // 
            // prateleirasEBinsToolStripMenuItem
            // 
            prateleirasEBinsToolStripMenuItem.Name = "prateleirasEBinsToolStripMenuItem";
            prateleirasEBinsToolStripMenuItem.Size = new Size(224, 26);
            prateleirasEBinsToolStripMenuItem.Text = "&Prateleiras e Bins";
            prateleirasEBinsToolStripMenuItem.Click += prateleirasEBinsToolStripMenuItem_Click;
            // 
            // peçasToolStripMenuItem
            // 
            peçasToolStripMenuItem.Name = "peçasToolStripMenuItem";
            peçasToolStripMenuItem.Size = new Size(224, 26);
            peçasToolStripMenuItem.Text = "&Peças";
            peçasToolStripMenuItem.Click += peçasToolStripMenuItem_Click;
            // 
            // usuáriosToolStripMenuItem
            // 
            usuáriosToolStripMenuItem.Name = "usuáriosToolStripMenuItem";
            usuáriosToolStripMenuItem.Size = new Size(224, 26);
            usuáriosToolStripMenuItem.Text = "&Usuários";
            usuáriosToolStripMenuItem.Click += usuáriosToolStripMenuItem_Click;
            // 
            // movimentaçãoToolStripMenuItem
            // 
            movimentaçãoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { registrarEntradaSaídaToolStripMenuItem });
            movimentaçãoToolStripMenuItem.Enabled = false;
            movimentaçãoToolStripMenuItem.Name = "movimentaçãoToolStripMenuItem";
            movimentaçãoToolStripMenuItem.Size = new Size(44, 48);
            movimentaçãoToolStripMenuItem.Text = "&I/O";
            movimentaçãoToolStripMenuItem.Visible = false;
            // 
            // registrarEntradaSaídaToolStripMenuItem
            // 
            registrarEntradaSaídaToolStripMenuItem.Name = "registrarEntradaSaídaToolStripMenuItem";
            registrarEntradaSaídaToolStripMenuItem.Size = new Size(257, 26);
            registrarEntradaSaídaToolStripMenuItem.Text = "&Registrar Entrada / Saída";
            registrarEntradaSaídaToolStripMenuItem.Click += registrarEntradaSaídaToolStripMenuItem_Click;
            // 
            // pesquisarToolStripMenuItem
            // 
            pesquisarToolStripMenuItem.Name = "pesquisarToolStripMenuItem";
            pesquisarToolStripMenuItem.Size = new Size(103, 48);
            pesquisarToolStripMenuItem.Text = "&Movimentar";
            pesquisarToolStripMenuItem.Click += pesquisarToolStripMenuItem_Click;
            // 
            // daToolStripMenuItem
            // 
            daToolStripMenuItem.Name = "daToolStripMenuItem";
            daToolStripMenuItem.Size = new Size(96, 48);
            daToolStripMenuItem.Text = "&Dashboard";
            daToolStripMenuItem.Click += daToolStripMenuItem_Click;
            // 
            // sairToolStripMenuItem
            // 
            sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            sairToolStripMenuItem.Size = new Size(48, 48);
            sairToolStripMenuItem.Text = "&Sair";
            sairToolStripMenuItem.Click += sairToolStripMenuItem_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 753);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menu Estoque de Peças";
            FormClosed += frmPrincipal_FormClosed;
            Load += frmPrincipal_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem cadastrosToolStripMenuItem;
        private ToolStripMenuItem fabricantesToolStripMenuItem;
        private ToolStripMenuItem prateleirasEBinsToolStripMenuItem;
        private ToolStripMenuItem peçasToolStripMenuItem;
        private ToolStripMenuItem usuáriosToolStripMenuItem;
        private ToolStripMenuItem movimentaçãoToolStripMenuItem;
        private ToolStripMenuItem registrarEntradaSaídaToolStripMenuItem;
        private ToolStripMenuItem daToolStripMenuItem;
        private ToolStripMenuItem sairToolStripMenuItem;
        private ToolStripMenuItem pesquisarToolStripMenuItem;
    }
}
