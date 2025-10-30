// Em: SistemaEstoque/frmMovimentacao.cs

using SistemaEstoque.Model;
using SistemaEstoque.Model.Controllers;
using SistemaEstoque.Model.Services;
using System.Linq;
using System.Windows.Forms;

namespace SistemaEstoque
{
    public partial class frmMovimentacao : Form
    {
        private int idUsuarioLogado = 1;

        public frmMovimentacao()
        {
            InitializeComponent();
        }

        // LIGAR NO DESIGNER: Evento 'Shown'
        private void frmMovimentacao_Load(object sender, EventArgs e)
        {
            CarregarComboBoxPecas();
            // Chama o ÚNICO método de carregar histórico
            CarregarHistorico();
        }

        // --- MÉTODOS DE CARREGAMENTO ---

        private void CarregarComboBoxPecas()
        {
            try
            {
                using (var context = new EstoquePecasContext())
                {
                    var pecaController = new PecaController(context);
                    var pecas = pecaController.ListarPecas();

                    var displayPecas = pecas.Select(p => new
                    {
                        IdPeca = p.IdPeca,
                        NomeFormatado = $"{p.Nome} (Qtde: {p.Quantidade}) - [{p.IdBinNavigation?.Codigo}]"
                    }).ToList();

                    cbPeca.DataSource = null;
                    cbPeca.DataSource = displayPecas;
                    cbPeca.DisplayMember = "NomeFormatado";
                    cbPeca.ValueMember = "IdPeca";
                    cbPeca.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar peças: " + ex.Message);
            }
        }

        // MÉTODO RENOMEADO: Carrega o grid com TUDO
        private void CarregarHistorico()
        {
            try
            {
                var controller = new MovimentacaoController();
                var historico = controller.ListarHistorico(); // Chama o único método

                var displayHistorico = historico.Select(h => new
                {
                    Data = h.DataHora,
                    Peca = h.IdPecaNavigation?.Nome,
                    Tipo = h.Tipo,
                    Qtde = h.Quantidade,
                    Usuario = h.IdUsuarioNavigation?.Nome,
                    Obs = h.Observacao
                }).ToList();

                dgvHistorico.DataSource = null;
                dgvHistorico.DataSource = displayHistorico;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar histórico: " + ex.Message);
            }
        }

        // MÉTODO REMOVIDO: CarregarHistoricoFiltrado() foi apagado.

        // EVENTO REMOVIDO: O 'SelectionChangeCommitted' do ComboBox foi apagado.
        // (Vá no [Design] -> cbPeca -> Eventos (raio) e APAGUE o texto
        //  ao lado de 'SelectionChangeCommitted' para desvinculá-lo)

        // --- BOTÕES DE AÇÃO ---

        private async void btnRegistrarEntrada_Click(object sender, EventArgs e)
        {
            await RegistrarMovimentacao("ENTRADA");
        }

        private async void btnRegistrarSaida_Click(object sender, EventArgs e)
        {
            await RegistrarMovimentacao("RETIRADA");
        }

        // --- LÓGICA PRINCIPAL ---

        private async Task RegistrarMovimentacao(string tipo)
        {
            try
            {
                if (cbPeca.SelectedValue == null)
                {
                    throw new Exception("Selecione uma peça.");
                }

                int idPeca = (int)cbPeca.SelectedValue;
                int qtde = (int)numQuantidade.Value;
                string obs = txtObservacao.Text;

                using (var context = new EstoquePecasContext())
                {
                    var estoqueService = new EstoqueService(context);
                    await estoqueService.RegistrarMovimentacaoAsync(idPeca, idUsuarioLogado, tipo, qtde, obs);
                }

                MessageBox.Show($"Movimentação ({tipo}) registrada com sucesso!");

                txtObservacao.Clear();
                numQuantidade.Value = 1;

                // ATUALIZA AS LISTAS
                CarregarComboBoxPecas();

                // MUDANÇA AQUI: Recarrega o histórico COMPLETO
                CarregarHistorico();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao registrar: " + ex.Message, "Erro");
            }
        }

        
    }
}
