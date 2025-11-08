using SistemaEstoque.Model;
using SistemaEstoque.Model.Controllers;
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
        // --- REMOVIDO ---
        // As variáveis de Contexto e Controller foram removidas daqui
        // para evitar problemas de cache do Entity Framework.
        // Elas serão criadas "sob demanda" dentro do AplicarFiltro().

        public frmPesquisarPeca()
        {
            InitializeComponent();

            // --- REMOVIDO ---
            // A inicialização do _context foi removida daqui.
        }

        // Evento LOAD do formulário
        private void frmPesquisarPeca_Load(object sender, EventArgs e)
        {
            // --- REMOVIDO ---
            // O 'if (_pecaController == null)' foi removido.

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
            // --- MUDANÇA PRINCIPAL ---
            // O Contexto e o Controller são criados AQUI, dentro de um 'using'.
            // Isso garante que o contexto é novo (sem cache) e é destruído
            // logo após o uso, sempre buscando dados novos do banco.
            using (var context = new EstoquePecasContext())
            {
                var pecaController = new PecaController(context);

                try
                {
                    string filtro = txtPesquisa.Text;
                    string metodo = cmbMetodoFiltro.SelectedItem.ToString();

                    // 1. Busca as peças (usando o controller local 'pecaController')
                    List<Peca> pecasFiltradas = pecaController.ListarPecasFiltradas(metodo, filtro);

                    // 2. Transforme (achate) a lista para o grid
                    var dadosParaGrid = pecasFiltradas.Select(p => new
                    {
                        // Colunas da 'Peca' que você quer
                        p.IdPeca,
                        p.Nome,
                        p.Quantidade,
                        p.EstoqueMinimo,

                        // Colunas dos objetos relacionados
                        Fabricante = p.IdFabricanteNavigation?.Nome,
                        Bin = p.IdBinNavigation?.Codigo

                    }).ToList();

                    // 3. Atualiza o DataGridView com os DADOS NOVOS
                    dgvResultados.DataSource = null;
                    dgvResultados.DataSource = dadosParaGrid;

                    // 4. Configura as colunas
                    ConfigurarColunasGrid();
                }
                catch (Exception ex)
                {
                    // Se o banco falhar na primeira carga (no Load), o usuário verá o erro
                    MessageBox.Show("Erro ao aplicar filtro: ".PadRight(10) + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } // O 'context' é destruído aqui automaticamente.
        }

        /// <summary>
        /// Oculta colunas desnecessárias do EF Core e renomeia outras.
        /// </summary>
        private void ConfigurarColunasGrid()
        {
            if (dgvResultados.DataSource == null) return;

            // Renomeia colunas para ficarem mais amigáveis
            if (dgvResultados.Columns.Contains("IdPeca"))
                dgvResultados.Columns["IdPeca"].HeaderText = "ID";

            if (dgvResultados.Columns.Contains("Nome"))
                dgvResultados.Columns["Nome"].HeaderText = "Nome da Peça";

            if (dgvResultados.Columns.Contains("EstoqueMinimo"))
                dgvResultados.Columns["EstoqueMinimo"].HeaderText = "Est. Mínimo";

            if (dgvResultados.Columns.Contains("Quantidade"))
                dgvResultados.Columns["Quantidade"].HeaderText = "Qtde. Atual";

            // --- ADICIONAMOS AS NOVAS COLUNAS ---
            if (dgvResultados.Columns.Contains("Fabricante"))
                dgvResultados.Columns["Fabricante"].HeaderText = "Fabricante";

            if (dgvResultados.Columns.Contains("Bin"))
                dgvResultados.Columns["Bin"].HeaderText = "Local (BIN)";

            // (Opcional) Faz as colunas preencherem o espaço
            dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // --- REMOVIDO ---
        // O método 'frmPesquisarPeca_FormClosed' foi removido
        // pois não há mais um '_context' global para destruir.

        private void btnRegistrarIO_Click(object sender, EventArgs e)
        {
            // 1. Verifica se tem uma linha selecionada
            if (dgvResultados.CurrentRow == null)
            {
                MessageBox.Show("Por favor, selecione uma peça na tabela.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int idSelecionado = Convert.ToInt32(dgvResultados.CurrentRow.Cells["IdPeca"].Value);

                frmMovimentacao frmIO = new frmMovimentacao(idSelecionado);

                // 1. ABRE A TELA DE I/O E "PAUSA" ESTE CÓDIGO
                frmIO.ShowDialog();

                // 2. --- AGORA ISTO VAI FUNCIONAR ---
                // QUANDO A TELA DE I/O FECHA, O CÓDIGO CONTINUA DAQUI.
                // Chamamos o 'AplicarFiltro()', que criará um NOVO CONTEXTO
                // e buscará os dados atualizados do banco.
                AplicarFiltro();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao tentar abrir formulário de I/O: " + ex.Message);
            }
        }
    }
}

