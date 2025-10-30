// Em: SistemaEstoque/frmCadastroPeca.cs

using Microsoft.EntityFrameworkCore;
using SistemaEstoque.Model;
using SistemaEstoque.Model.Controllers;
using System.Linq;
using System.Windows.Forms;

namespace SistemaEstoque
{
    public partial class frmCadastroPeca : Form
    {
        private readonly EstoquePecasContext _context;
        private readonly PecaController _controller;
        private int idPecaSelecionada = 0; // Guarda o ID da peça clicada

        public frmCadastroPeca()
        {
            InitializeComponent();
            _context = new EstoquePecasContext();
            _controller = new PecaController(_context);
        }

        // LIGAR NO DESIGNER: Evento 'FormClosed'
        private void frmCadastroPeca_FormClosed(object sender, FormClosedEventArgs e)
        {
            _context.Dispose();
        }

        // LIGAR NO DESIGNER: Evento 'Shown'
        private void frmCadastroPeca_Load(object sender, EventArgs e)
        {
            CarregarPecasGrid();
            CarregarComboBoxes(null); // Carrega ComboBoxes
        }

        // --- MÉTODOS DE CARREGAMENTO ---

        private void CarregarPecasGrid()
        {
            try
            {
                var pecas = _controller.ListarPecas();
                var displayList = pecas.Select(p => new
                {
                    ID = p.IdPeca,
                    Nome = p.Nome,
                    Descricao = p.Descricao,
                    Fabricante = p.IdFabricanteNavigation?.Nome,
                    Bin = p.IdBinNavigation?.Codigo,
                    Qtde = p.Quantidade,
                    EstoqueMin = p.EstoqueMinimo
                }).ToList();

                dgvPecas.DataSource = null;
                dgvPecas.DataSource = displayList;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar lista de peças: " + ex.Message);
            }
        }

        private void CarregarComboBoxes(Bin? binAtual)
        {
            try
            {
                // Carrega Fabricantes
                cbFabricante.DataSource = null;
                cbFabricante.DataSource = _controller.ListarFabricantes();
                cbFabricante.DisplayMember = "Nome";
                cbFabricante.ValueMember = "IdFabricante";
                cbFabricante.SelectedIndex = -1;

                // Carrega Bins (APENAS os disponíveis)
                var binsDisponiveis = _controller.ListarBinsDisponiveis();

                // Se estamos editando, o Bin *atual* da peça
                // também deve aparecer na lista (mesmo que já esteja "usado")
                if (binAtual != null)
                {
                    // Adiciona o Bin atual à lista SE ele não estiver lá
                    if (!binsDisponiveis.Any(b => b.IdBin == binAtual.IdBin))
                    {
                        binsDisponiveis.Add(binAtual);
                    }
                }

                cbBin.DataSource = null;
                cbBin.DataSource = binsDisponiveis.OrderBy(b => b.Codigo).ToList();
                cbBin.DisplayMember = "Codigo";
                cbBin.ValueMember = "IdBin";
                cbBin.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar listas: " + ex.Message);
            }
        }

        // --- LÓGICA DE SELEÇÃO (NOVO) ---

        // LIGAR NO DESIGNER: Evento 'CellClick' do 'dgvPecas'
        private void dgvPecas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    int idClicado = (int)dgvPecas.Rows[e.RowIndex].Cells["ID"].Value;
                    idPecaSelecionada = idClicado; // Guarda o ID

                    // Pede ao EF para buscar a Peça COMPLETA no contexto
                    var peca = _context.Pecas
                                     .Include(p => p.IdBinNavigation) // Precisamos do Bin
                                     .FirstOrDefault(p => p.IdPeca == idClicado);

                    if (peca == null) return;

                    // 1. Recarrega os ComboBoxes, passando o Bin atual da peça
                    CarregarComboBoxes(peca.IdBinNavigation);

                    // 2. Preenche os campos da tela
                    txtNome.Text = peca.Nome;
                    txtDescricao.Text = peca.Descricao;
                    numEstoqueMinimo.Value = peca.EstoqueMinimo;
                    cbFabricante.SelectedValue = peca.IdFabricante;
                    cbBin.SelectedValue = peca.IdBin;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao selecionar peça: " + ex.Message);
                }
            }
        }

        // --- BOTÕES DE AÇÃO ---

        // LIGAR NO DESIGNER: Evento 'Click' do 'btnNovo'
        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        // LIGAR NO DESIGNER: Evento 'Click' do 'btnSalvar'
        private async void btnSalvar_Click(object sender, EventArgs e)
        {
            // O botão "inteligente"

            if (idPecaSelecionada > 0)
            {
                // Se um ID está selecionado, o usuário quer EDITAR
                await EditarPeca();
            }
            else
            {
                // Se não, o usuário quer SALVAR UM NOVO
                await SalvarNovaPeca();
            }
        }

        // Método helper para Salvar
        private async Task SalvarNovaPeca()
        {
            try
            {
                if (cbFabricante.SelectedValue == null) throw new Exception("Selecione um fabricante.");
                if (cbBin.SelectedValue == null) throw new Exception("Selecione um bin.");

                int idFab = (int)cbFabricante.SelectedValue;
                int idBin = (int)cbBin.SelectedValue;

                await _controller.SalvarPeca(
                    txtNome.Text,
                    txtDescricao.Text,
                    (int)numEstoqueMinimo.Value,
                    idFab,
                    idBin
                );

                MessageBox.Show("Peça salva com sucesso! O Interlock foi ativado.");
                LimparCampos();
                CarregarPecasGrid();
                CarregarComboBoxes(null); // Recarrega ComboBoxes (Bin usado vai sumir)
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message, "Erro");
            }
        }

        // Método helper para Editar
        private async Task EditarPeca()
        {
            try
            {
                if (cbFabricante.SelectedValue == null) throw new Exception("Selecione um fabricante.");
                if (cbBin.SelectedValue == null) throw new Exception("Selecione um bin.");

                int idFab = (int)cbFabricante.SelectedValue;
                int idBin = (int)cbBin.SelectedValue;

                await _controller.AtualizarPeca(
                    idPecaSelecionada, // <-- O ID que guardamos
                    txtNome.Text,
                    txtDescricao.Text,
                    (int)numEstoqueMinimo.Value,
                    idFab,
                    idBin
                );

                MessageBox.Show("Peça atualizada com sucesso!");
                LimparCampos();
                CarregarPecasGrid();
                CarregarComboBoxes(null); // Recarrega ComboBoxes
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar: " + ex.Message, "Erro");
            }
        }


        // LIGAR NO DESIGNER: Evento 'Click' do 'btnExcluir'
        private async void btnExcluir_Click(object sender, EventArgs e)
        {
            if (idPecaSelecionada == 0)
            {
                MessageBox.Show("Selecione uma peça da lista para excluir.");
                return;
            }

            var confirm = MessageBox.Show("Tem certeza? (Peças com estoque ou histórico não podem ser excluídas)", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    await _controller.ExcluirPeca(idPecaSelecionada);
                    MessageBox.Show("Peça excluída com sucesso.");
                    LimparCampos();
                    CarregarPecasGrid();
                    CarregarComboBoxes(null); // Recarrega ComboBoxes (o Bin liberado vai reaparecer)
                }
                catch (Exception ex)
                {
                    // Captura erros do Controller (ex: "possui histórico")
                    MessageBox.Show("Erro ao excluir: " + ex.Message, "Erro");
                }
            }
        }


        private void LimparCampos()
        {
            txtNome.Clear();
            txtDescricao.Clear();
            numEstoqueMinimo.Value = 5;
            cbFabricante.SelectedIndex = -1;
            cbBin.SelectedIndex = -1;

            idPecaSelecionada = 0; // <- O mais importante

            // Recarrega os Bins para mostrar *todos* disponíveis
            CarregarComboBoxes(null);
        }

        
    }
}
