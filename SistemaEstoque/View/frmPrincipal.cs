namespace SistemaEstoque
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void frmPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Força a aplicação a fechar completamente
            Application.Exit();
        }

        private void fabricantesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Cria uma nova instância da tela de cadastro
            frmCadastroFabricante telaCadastro = new frmCadastroFabricante();

            // Mostra a tela
            telaCadastro.Show();

            // (Opcional, se você quiser que ela fique "dentro" da janela principal)
            // telaCadastro.MdiParent = this; // -> Isso exige mudar uma propriedade do frmPrincipal
        }

        private void prateleirasEBinsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCadastroLocalizacao tela = new frmCadastroLocalizacao();
            tela.Show();
        }

        private void peçasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCadastroPeca tela = new frmCadastroPeca();
            tela.Show();
        }

        private void registrarEntradaSaídaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMovimentacao tela = new frmMovimentacao();
            tela.Show();
        }

        private void usuáriosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCadastroUsuario tela = new frmCadastroUsuario();
            tela.Show();
        }

        private void daToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDashboard tela = new frmDashboard();
            tela.Show();
        }
    }
}
