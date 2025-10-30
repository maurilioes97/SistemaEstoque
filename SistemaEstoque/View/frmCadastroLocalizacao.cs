using SistemaEstoque.Model;
using SistemaEstoque.Model.Controllers;
using System.Windows.Forms;

namespace SistemaEstoque
{
    public partial class frmCadastroLocalizacao : Form
    {
        private readonly EstoquePecasContext _context;
        private readonly LocalizacaoController _controller;

        // Nossas variáveis de estado (para saber o que foi clicado)
        private int idPrateleiraSelecionada = 0;
        private int idBinSelecionado = 0; // <-- NOVA VARIÁVEL

        public frmCadastroLocalizacao()
        {
            InitializeComponent();
            _context = new EstoquePecasContext();
            _controller = new LocalizacaoController(_context);
        }

        private void frmCadastroLocalizacao_FormClosed(object sender, FormClosedEventArgs e)
        {
            _context.Dispose();
        }

        private void frmCadastroLocalizacao_Load(object sender, EventArgs e)
        {
            CarregarPrateleiras();
        }

        private void CarregarPrateleiras()
        {
            try
            {
                var prateleiras = _controller.ListarPrateleiras();
                dgvPrateleiras.DataSource = null;
                dgvPrateleiras.DataSource = prateleiras;

                //... (configuração de colunas) ...
                dgvPrateleiras.Columns["IdPrateleira"].HeaderText = "ID";
                dgvPrateleiras.Columns["Letra"].HeaderText = "Prateleira";
                if (dgvPrateleiras.Columns.Contains("Bins"))
                    dgvPrateleiras.Columns["Bins"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar prateleiras: " + ex.Message, "Erro");
            }
        }

        // --- EVENTOS DE CLIQUE NOS GRIDS ---

        // Ligar este evento (dgvPrateleiras_CellClick)
        private void dgvPrateleiras_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var linha = dgvPrateleiras.Rows[e.RowIndex];
                idPrateleiraSelecionada = Convert.ToInt32(linha.Cells["IdPrateleira"].Value);

                // ATUALIZAÇÃO: Coloca o nome no TextBox para edição
                txtNomePrateleira.Text = Convert.ToString(linha.Cells["Letra"].Value);

                CarregarBins(idPrateleiraSelecionada);

                // Limpa a seleção de Bin, pois clicamos na Prateleira
                LimparCamposBin();
            }
        }

        // Em: SistemaEstoque/frmCadastroLocalizacao.cs

        private void CarregarBins(int idPrateleira)
        {
            try
            {
                var bins = _controller.ListarBins(idPrateleira);
                dgvBins.DataSource = null;
                dgvBins.DataSource = bins;

                // --- Configuração das Colunas ---
                dgvBins.Columns["IdBin"].HeaderText = "ID";
                dgvBins.Columns["Codigo"].HeaderText = "Código";

                // --- ESCONDER COLUNAS DE NAVEGAÇÃO ---

                // ESTA É A LINHA QUE VOCÊ PRECISA ADICIONAR:
                if (dgvBins.Columns.Contains("IdPrateleiraNavigation"))
                {
                    dgvBins.Columns["IdPrateleiraNavigation"].Visible = false;
                }

                // (Você também pode ter uma 'Pecas' aparecendo)
                if (dgvBins.Columns.Contains("Pecas"))
                {
                    dgvBins.Columns["Pecas"].Visible = false;
                }

                // (E a 'Prateleira' - o nome pode variar)
                if (dgvBins.Columns.Contains("Prateleira"))
                {
                    dgvBins.Columns["Prateleira"].Visible = false;
                }

                // (E o ID da chave estrangeira, que é redundante)
                if (dgvBins.Columns.Contains("IdPrateleira"))
                {
                    dgvBins.Columns["IdPrateleira"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar bins: " + ex.Message, "Erro");
            }
        }

        // NOVO EVENTO: Ligar no [Design] -> dgvBins -> Eventos (raio) -> CellClick
        private void dgvBins_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var linha = dgvBins.Rows[e.RowIndex];
                idBinSelecionado = Convert.ToInt32(linha.Cells["IdBin"].Value);

                // ATUALIZAÇÃO: Coloca o código no TextBox para edição
                txtCodigoBin.Text = Convert.ToString(linha.Cells["Codigo"].Value);
            }
        }

        // --- BOTÕES DE SALVAR (CREATE) ---

        private async void btnSalvarPrateleira_Click(object sender, EventArgs e)
        {
            try
            {
                await _controller.SalvarPrateleira(txtNomePrateleira.Text);
                MessageBox.Show("Prateleira salva com sucesso!");
                LimparCamposPrateleira();
                CarregarPrateleiras();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message, "Erro");
            }
        }

        private async void btnSalvarBin_Click(object sender, EventArgs e)
        {
            try
            {
                await _controller.SalvarBin(idPrateleiraSelecionada, txtCodigoBin.Text);
                MessageBox.Show("Bin salvo com sucesso!");
                LimparCamposBin();
                CarregarBins(idPrateleiraSelecionada);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message, "Erro");
            }
        }

        // --- NOVOS BOTÕES (UPDATE) ---

        // LIGAR NO DESIGNER: Evento 'Click' do btnEditarPrateleira
        private async void btnEditarPrateleira_Click(object sender, EventArgs e)
        {
            try
            {
                await _controller.AtualizarPrateleira(idPrateleiraSelecionada, txtNomePrateleira.Text);
                MessageBox.Show("Prateleira atualizada com sucesso!");
                LimparCamposPrateleira();
                CarregarPrateleiras();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar: " + ex.Message, "Erro");
            }
        }

        // LIGAR NO DESIGNER: Evento 'Click' do btnEditarBin
        private async void btnEditarBin_Click(object sender, EventArgs e)
        {
            try
            {
                await _controller.AtualizarBin(idBinSelecionado, txtCodigoBin.Text);
                MessageBox.Show("Bin atualizado com sucesso!");
                LimparCamposBin();
                CarregarBins(idPrateleiraSelecionada);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar: " + ex.Message, "Erro");
            }
        }

        // --- NOVOS BOTÕES (DELETE) ---

        // LIGAR NO DESIGNER: Evento 'Click' do btnExcluirPrateleira
        private async void btnExcluirPrateleira_Click(object sender, EventArgs e)
        {
            if (idPrateleiraSelecionada == 0)
            {
                MessageBox.Show("Selecione uma prateleira da lista.", "Aviso");
                return;
            }

            var confirm = MessageBox.Show("Tem certeza? Excluir a prateleira NÃO é permitido se ela tiver bins.", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    await _controller.ExcluirPrateleira(idPrateleiraSelecionada);
                    MessageBox.Show("Prateleira excluída!");
                    LimparCamposPrateleira();
                    CarregarPrateleiras();
                }
                catch (Exception ex)
                {
                    // Captura o erro "Não é possível excluir..." do Controller
                    MessageBox.Show("Erro ao excluir: " + ex.Message, "Erro");
                }
            }
        }

        // LIGAR NO DESIGNER: Evento 'Click' do btnExcluirBin
        private async void btnExcluirBin_Click(object sender, EventArgs e)
        {
            if (idBinSelecionado == 0)
            {
                MessageBox.Show("Selecione um bin da lista.", "Aviso");
                return;
            }

            var confirm = MessageBox.Show("Tem certeza? Excluir o bin NÃO é permitido se ele estiver em uso por uma peça.", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    await _controller.ExcluirBin(idBinSelecionado);
                    MessageBox.Show("Bin excluído!");
                    LimparCamposBin();
                    CarregarBins(idPrateleiraSelecionada);
                }
                catch (Exception ex)
                {
                    // Captura o erro "Não é possível excluir..." (Interlock)
                    MessageBox.Show("Erro ao excluir: " + ex.Message, "Erro");
                }
            }
        }

        // --- MÉTODOS HELPER (LIMPEZA) ---

        private void LimparCamposPrateleira()
        {
            txtNomePrateleira.Clear();
            idPrateleiraSelecionada = 0;
            // Limpa também a seleção de Bins
            LimparCamposBin();
            dgvBins.DataSource = null;
        }

        private void LimparCamposBin()
        {
            txtCodigoBin.Clear();
            idBinSelecionado = 0;
        }

        
    }
}