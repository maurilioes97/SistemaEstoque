// Em: SistemaEstoque.View/frmPesquisarPeca.cs

using SistemaEstoque.Model;
using SistemaEstoque.Model.Controllers; // <<< ADICIONE ESTE using
using SistemaEstoque.Model.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaEstoque
{
    public partial class frmPesquisarPeca : Form
    {
        // Variáveis para o Contexto e o Controller
        private readonly EstoquePecasContext _context;
        private readonly PecaController _pecaController;

        public frmPesquisarPeca()
        {
            InitializeComponent();

            // Inicializa o contexto e o controller
            // (Seu formulário principal pode passar o _context,
            // mas esta é a forma simples de garantir que ele exista)
            try
            {
                _context = new EstoquePecasContext();
                _pecaController = new PecaController(_context);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar ao banco de dados: " + ex.Message,
                                "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Fecha o formulário se não puder conectar
                this.Load += (s, e) => this.Close();
            }
        }

        // Evento LOAD do formulário
        private void frmPesquisarPeca_Load(object sender, EventArgs e)
        {
            // Só executa se o controller foi inicializado com sucesso
            if (_pecaController == null) return;

            // 1. Configura a ComboBox de Filtro
            cmbMetodoFiltro.Items.Clear();
            cmbMetodoFiltro.Items.Add("Nome");
            cmbMetodoFiltro.Items.Add("Fabricante");
            cmbMetodoFiltro.Items.Add("BIN");
            cmbMetodoFiltro.SelectedIndex = 0; // Deixa "Nome" selecionado

            // 2. Carrega todos os dados na primeira vez (simulando um clique no botão)
            AplicarFiltro();

            // 3. (BÔNUS) Configura o 'Enter' para pesquisar
            this.AcceptButton = btnPesquisar;
        }

        // Evento CLICK do botão 'btnPesquisar'
        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            // Apenas chama a função de filtro
            AplicarFiltro();
        }

        /// <summary>
        /// Função central que busca os dados no controller e atualiza o grid.
        /// </summary>
        private void AplicarFiltro()
        {
            // Garante que o controller existe antes de tentar usar
            if (_pecaController == null) return;

            try
            {
                // 1. Pega o texto da pesquisa
                string filtro = txtPesquisa.Text;

                // 2. Pega o método de filtro selecionado
                string metodo = cmbMetodoFiltro.SelectedItem.ToString();

                // 3. [MUDANÇA PRINCIPAL]
                // Chama o CONTROLLER para buscar os dados filtrados DO BANCO
                // Não usamos mais 'listaCompletaDePecas'
                List<Peca> pecasFiltradas = _pecaController.ListarPecasFiltradas(metodo, filtro);

                // 4. Atualiza o DataGridView
                dgvResultados.DataSource = null;
                dgvResultados.DataSource = pecasFiltradas;

                // 5. (Opcional) Configura as colunas do DataGridView
                ConfigurarColunasGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao aplicar filtro: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Oculta colunas desnecessárias do EF Core e renomeia outras.
        /// </summary>
        private void ConfigurarColunasGrid()
        {
            if (dgvResultados.DataSource == null) return;

            // Oculta colunas de navegação do EF
            if (dgvResultados.Columns.Contains("IdFabricanteNavigation"))
                dgvResultados.Columns["IdFabricanteNavigation"].Visible = false;

            if (dgvResultados.Columns.Contains("IdBinNavigation"))
                dgvResultados.Columns["IdBinNavigation"].Visible = false;

            if (dgvResultados.Columns.Contains("MovimentacaoEstoques"))
                dgvResultados.Columns["MovimentacaoEstoques"].Visible = false;

            // Oculta colunas de ID que o usuário não precisa ver
            if (dgvResultados.Columns.Contains("IdFabricante"))
                dgvResultados.Columns["IdFabricante"].Visible = false;

            if (dgvResultados.Columns.Contains("IdBin"))
                dgvResultados.Columns["IdBin"].Visible = false;

            // Renomeia colunas para ficarem mais amigáveis
            if (dgvResultados.Columns.Contains("IdPeca"))
                dgvResultados.Columns["IdPeca"].HeaderText = "ID";

            if (dgvResultados.Columns.Contains("Nome"))
                dgvResultados.Columns["Nome"].HeaderText = "Nome da Peça";

            if (dgvResultados.Columns.Contains("EstoqueMinimo"))
                dgvResultados.Columns["EstoqueMinimo"].HeaderText = "Est. Mínimo";
        }

        // Não se esqueça de liberar o Contexto quando o formulário fechar
        // para evitar vazamento de memória.
        private void frmPesquisarPeca_FormClosed(object sender, FormClosedEventArgs e)
        {
            _context?.Dispose();
        }

        // Seus outros métodos (ex: duplo-clique no grid) viriam aqui...
    }
}
