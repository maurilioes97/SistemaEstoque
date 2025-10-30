// Em: SistemaEstoque/frmDashboard.cs

using SistemaEstoque.Model.Controllers;
using System.Linq;
using System.Windows.Forms;

namespace SistemaEstoque
{
    public partial class frmDashboard : Form
    {
        // O Dashboard tem seu próprio Controller
        private readonly DashboardController _controller;

        public frmDashboard()
        {
            InitializeComponent();
            _controller = new DashboardController();
        }

        // --- EVENTOS (Ligar no Designer) ---

        // LIGAR NO DESIGNER: Evento 'Shown' do formulário
        private void frmDashboard_Load(object sender, EventArgs e)
        {
            CarregarDashboard();
        }

        // LIGAR NO DESIGNER: Evento 'Click' do 'btnAtualizar'
        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarDashboard();
        }

        // --- LÓGICA PRINCIPAL ---

        private void CarregarDashboard()
        {
            this.Cursor = Cursors.WaitCursor; // Mostra "carregando"

            try
            {
                // --- 1. Carregar Cards ---
                int totalItens = _controller.GetTotalItensEmEstoque();
                lblTotalItens.Text = totalItens.ToString();

                // --- 2. Carregar Alertas ---
                var alertas = _controller.GetAlertasEstoqueBaixo();
                lblAlertasEstoque.Text = alertas.Count.ToString(); // Mostra o NÚMERO de alertas

                // Preenche o grid de alertas
                dgvAlertas.DataSource = null;
                dgvAlertas.DataSource = alertas;
                // Renomeia colunas (opcional, mas recomendado)
                if (dgvAlertas.Columns.Contains("NomePeca"))
                    dgvAlertas.Columns["NomePeca"].HeaderText = "Peça";
                if (dgvAlertas.Columns.Contains("Localizacao"))
                    dgvAlertas.Columns["Localizacao"].HeaderText = "Local";
                if (dgvAlertas.Columns.Contains("QuantidadeAtual"))
                    dgvAlertas.Columns["QuantidadeAtual"].HeaderText = "Qtde. Atual";
                if (dgvAlertas.Columns.Contains("EstoqueMinimo"))
                    dgvAlertas.Columns["EstoqueMinimo"].HeaderText = "Qtde. Mínima";


                // --- 3. Carregar Histórico Recente ---
                var historico = _controller.GetHistoricoRecente();

                // Formata o histórico para o grid
                var displayHistorico = historico.Select(h => new
                {
                    Data = h.DataHora,
                    Peca = h.IdPecaNavigation?.Nome,
                    Tipo = h.Tipo,
                    Qtde = h.Quantidade,
                    Usuario = h.IdUsuarioNavigation?.Nome
                }).ToList();

                dgvHistorico.DataSource = null;
                dgvHistorico.DataSource = displayHistorico;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dashboard: " + ex.Message, "Erro");
            }
            finally
            {
                this.Cursor = Cursors.Default; // Volta ao normal
            }
        }

        
    }
}
