using SistemaEstoque.Model;
using SistemaEstoque.Model.Controllers;
using System.Windows.Forms;

namespace SistemaEstoque
{
    public partial class frmCadastroFabricante : Form
    {
        private readonly FabricanteController _controller;

        // 1. O formulário agora GERENCIA o contexto
        private readonly EstoquePecasContext _context;
        private int idFabricanteSelecionado = 0;

        public frmCadastroFabricante()
        {
            InitializeComponent();

            // 2. O formulário CRIA o contexto (o "bloco de anotações")
            _context = new EstoquePecasContext();

            // 3. O formulário PASSA (injeta) o contexto no controller
            _controller = new FabricanteController(_context);
        }

        // 4. Precisamos "ligar" o evento FormClosed
        //    Vá no [Design] -> Eventos (raio) -> Dê um duplo-clique em FormClosed
        private void frmCadastroFabricante_FormClosed(object sender, FormClosedEventArgs e)
        {
            // 5. Joga o "bloco de anotações" fora quando o form fechar
            _context.Dispose();
        }

        // O evento Shown (ou Load, se você preferir)
        private void frmCadastroFabricante_Load(object sender, EventArgs e)
        {
            CarregarFabricantes();
        }

        private void CarregarFabricantes()
        {
            try
            {
                var listaFabricantes = _controller.ListarTodos();
                dgvFabricantes.DataSource = null; // Força atualização
                dgvFabricantes.DataSource = listaFabricantes;

                dgvFabricantes.Columns["IdFabricante"].HeaderText = "ID";
                dgvFabricantes.Columns["Nome"].HeaderText = "Nome";
                if (dgvFabricantes.Columns.Contains("Pecas"))
                {
                    dgvFabricantes.Columns["Pecas"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar fabricantes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                await _controller.SalvarNovoFabricante(txtNome.Text);

                MessageBox.Show("Fabricante salvo com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNome.Clear();
                CarregarFabricantes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- O resto do seu código (CellClick, Editar, Excluir) ---
        // --- continua igual e vai funcionar ---

        private void dgvFabricantes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow linhaSelecionada = dgvFabricantes.Rows[e.RowIndex];
                idFabricanteSelecionado = Convert.ToInt32(linhaSelecionada.Cells["IdFabricante"].Value);
                txtNome.Text = Convert.ToString(linhaSelecionada.Cells["Nome"].Value);
            }
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                string novoNome = txtNome.Text;
                await _controller.AtualizarFabricante(idFabricanteSelecionado, novoNome);

                MessageBox.Show("Fabricante atualizado com sucesso!");
                CarregarFabricantes();
                txtNome.Clear();
                idFabricanteSelecionado = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnExcluir_Click(object sender, EventArgs e)
        {
            if (idFabricanteSelecionado == 0)
            {
                MessageBox.Show("Por favor, selecione um fabricante da lista para excluir.");
                return;
            }
            var resultado = MessageBox.Show("Tem certeza que deseja excluir este fabricante?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    await _controller.ExcluirFabricante(idFabricanteSelecionado);
                    MessageBox.Show("Fabricante excluído com sucesso!");
                    CarregarFabricantes();
                    txtNome.Clear();
                    idFabricanteSelecionado = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao excluir: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        
    }
}
