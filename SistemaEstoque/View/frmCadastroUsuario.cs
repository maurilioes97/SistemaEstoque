// Em: SistemaEstoque/frmCadastroUsuario.cs

using SistemaEstoque.Model;
using SistemaEstoque.Model.Controllers;
using System.Linq;
using System.Windows.Forms;

namespace SistemaEstoque
{
    public partial class frmCadastroUsuario : Form
    {
        private readonly EstoquePecasContext _context;
        private readonly UsuarioController _controller;
        private int idUsuarioSelecionado = 0;

        public frmCadastroUsuario()
        {
            InitializeComponent();
            _context = new EstoquePecasContext();
            _controller = new UsuarioController(_context);
        }

        // LIGAR NO DESIGNER: Evento 'FormClosed'
        private void frmCadastroUsuario_FormClosed(object sender, FormClosedEventArgs e)
        {
            _context.Dispose();
        }

        // LIGAR NO DESIGNER: Evento 'Load'
        private void frmCadastroUsuario_Load(object sender, EventArgs e)
        {
            CarregarUsuarios();
        }

        // --- MÉTODOS DE CARREGAMENTO ---
        private void CarregarUsuarios()
        {
            try
            {
                var usuarios = _controller.ListarUsuarios();

                // Formata para o grid, NUNCA mostrando a senha
                var displayList = usuarios.Select(u => new
                {
                    ID = u.IdUsuario,
                    Nome = u.Nome,
                    Login = u.Login
                    // Não inclua a Senha!
                }).ToList();

                dgvUsuarios.DataSource = null;
                dgvUsuarios.DataSource = displayList;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar usuários: " + ex.Message);
            }
        }

        // LIGAR NO DESIGNER: Evento 'CellClick' do 'dgvUsuarios'
        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    var linha = dgvUsuarios.Rows[e.RowIndex];
                    idUsuarioSelecionado = (int)linha.Cells["ID"].Value;

                    if (idUsuarioSelecionado == 1)
                    {
                        MessageBox.Show("O administrador principal (ID 1) não pode ser modificado por esta tela.",
                                        "Ação Bloqueada",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);

                        // Limpa os campos para que o admin não seja editado
                        LimparCampos();
                        return;
                    }

                    // Busca o usuário completo no contexto
                    var usuario = _context.Usuarios.Find(idUsuarioSelecionado);
                    if (usuario == null) return;

                    // Preenche os campos
                    txtNome.Text = usuario.Nome;
                    txtLogin.Text = usuario.Login;
                    txtSenha.Clear(); // Senha nunca é preenchida por segurança
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao selecionar usuário: " + ex.Message);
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
            try
            {
                if (idUsuarioSelecionado == 0) // Modo CRIAÇÃO
                {
                    await _controller.SalvarUsuario(
                        txtNome.Text,
                        txtLogin.Text,
                        txtSenha.Text
                    );
                    MessageBox.Show("Usuário salvo com sucesso!");
                }
                else // Modo EDIÇÃO
                {
                    await _controller.AtualizarUsuario(
                        idUsuarioSelecionado,
                        txtNome.Text,
                        txtLogin.Text,
                        txtSenha.Text // Controller sabe o que fazer se estiver em branco
                    );
                    MessageBox.Show("Usuário atualizado com sucesso!");
                }

                LimparCampos();
                CarregarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message, "Erro");
            }
        }

        // LIGAR NO DESIGNER: Evento 'Click' do 'btnExcluir'
        private async void btnExcluir_Click(object sender, EventArgs e)
        {
            if (idUsuarioSelecionado == 0)
            {
                MessageBox.Show("Selecione um usuário da lista para excluir.");
                return;
            }

            var confirm = MessageBox.Show("Tem certeza? (Usuários com histórico não podem ser excluídos)", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    await _controller.ExcluirUsuario(idUsuarioSelecionado);
                    MessageBox.Show("Usuário excluído com sucesso.");
                    LimparCampos();
                    CarregarUsuarios();
                }
                catch (Exception ex)
                {
                    // Captura erros do Controller (ex: "possui histórico", "não pode excluir admin")
                    MessageBox.Show("Erro ao excluir: " + ex.Message, "Erro");
                }
            }
        }

        private void LimparCampos()
        {
            txtNome.Clear();
            txtLogin.Clear();
            txtSenha.Clear();
            idUsuarioSelecionado = 0;
        }

        
    }
}
