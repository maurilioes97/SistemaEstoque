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
            telaCadastro.ShowDialog();
        }

        private void prateleirasEBinsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCadastroLocalizacao tela = new frmCadastroLocalizacao();
            tela.ShowDialog();
        }

        private void peçasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCadastroPeca tela = new frmCadastroPeca();
            tela.ShowDialog();
        }

        private void registrarEntradaSaídaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMovimentacao tela = new frmMovimentacao();
            tela.ShowDialog();
        }

        private void usuáriosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCadastroUsuario tela = new frmCadastroUsuario();
            tela.ShowDialog();
        }

        private void daToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDashboard tela = new frmDashboard();
            tela.ShowDialog();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            // esconde ou mostra o botão cadastrar usuario
            cadastrosToolStripMenuItem.Visible = SessaoUsuario.IsAdmin;
        }

        private void pesquisarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPesquisarPeca tela = new frmPesquisarPeca();
            tela.ShowDialog();
        }
    }
}
