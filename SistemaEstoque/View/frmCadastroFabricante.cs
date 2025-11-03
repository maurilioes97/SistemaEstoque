// Importa as "caixas de ferramentas" que vamos usar:
using SistemaEstoque.Model; // Nossas classes (Fabricante, Peça, etc.)
using SistemaEstoque.Model.Controllers; // Nossos "cérebros" (os Controllers)
using System.Windows.Forms; // As ferramentas visuais do Windows (botões, forms, etc.)

namespace SistemaEstoque
{
    // Aqui definimos o "comportamento" da nossa tela de Cadastro de Fabricante
    public partial class frmCadastroFabricante : Form
    {
        // --- Nossas "Memórias" Internas da Tela ---

        // Esse é o "cérebro" que sabe a lógica de negócio (como salvar, como excluir).
        private readonly FabricanteController _controller;

        // Esse é o nosso "bloco de anotações" (a conexão com o banco).
        // Ele vai rastrear todas as mudanças que fizermos nesta tela.
        private readonly EstoquePecasContext _context;

        // Uma "memória" para guardar o ID de quem o usuário clicou na lista.
        // Começa com 0, que significa "ninguém selecionado".
        private int idFabricanteSelecionado = 0;

        // --- O que acontece quando a tela "nasce" ---

        // Este é o "Construtor". É o código que roda assim que
        // a tela é CRIADA (antes mesmo de aparecer).
        public frmCadastroFabricante()
        {
            // Isso aqui "desenha" todos os botões e campos que você colocou no modo Design.
            InitializeComponent();

            // 1. Criamos um "bloco de anotações" (Context) novinho, só para esta tela.
            _context = new EstoquePecasContext();

            // 2. Entregamos esse bloco de anotações para o "cérebro" (Controller).
            //    Agora o cérebro sabe exatamente onde anotar as coisas.
            _controller = new FabricanteController(_context);
        }

        // --- O que acontece quando a tela "morre" ---

        // Este evento roda quando o usuário FECHA a janela (clica no 'X').
        // (Você precisa ligar isso lá no Design -> Eventos (raio) -> FormClosed)
        private void frmCadastroFabricante_FormClosed(object sender, FormClosedEventArgs e)
        {
            // IMPORTANTE: "Jogamos fora" o bloco de anotações.
            // Isso libera a conexão com o banco e economiza memória. É a limpeza da casa.
            _context.Dispose();
        }

        // --- O que acontece quando a tela "aparece" ---

        // Este evento (Load ou Shown) roda quando a tela está pronta para ser exibida.
        private void frmCadastroFabricante_Load(object sender, EventArgs e)
        {
            // Mandamos buscar os dados mais recentes no banco para preencher a lista.
            CarregarFabricantes();
        }

        // --- Nossas Rotinas (Métodos) ---

        // Rotina responsável por buscar os dados e atualizar a tabela (DataGridView).
        private void CarregarFabricantes()
        {
            // Vamos "tentar" (try) fazer o seguinte...
            try
            {
                // 1. Pedimos ao "cérebro": "Me dá a lista de todos os fabricantes."
                var listaFabricantes = _controller.ListarTodos();

                // 2. Limpamos a tabela (pra não ficar dado antigo)
                dgvFabricantes.DataSource = null;

                // 3. "Despejamos" a lista nova na tabela.
                dgvFabricantes.DataSource = listaFabricantes;

                // 4. Ajustes visuais (só pra ficar bonito):
                // Renomeia o título da coluna
                dgvFabricantes.Columns["IdFabricante"].HeaderText = "ID";
                dgvFabricantes.Columns["Nome"].HeaderText = "Nome";

                // Se o banco (por ser "relacional") trouxer a coluna "Pecas" junto,
                // nós simplesmente escondemos ela. Não queremos vê-la aqui.
                if (dgvFabricantes.Columns.Contains("Pecas"))
                {
                    dgvFabricantes.Columns["Pecas"].Visible = false;
                }
            }
            // Se o "try" der errado (ex: banco de dados offline)...
            catch (Exception ex)
            {
                // ...avisamos o usuário do problema sem quebrar o programa.
                MessageBox.Show("Erro ao carregar fabricantes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Ações dos Botões (Eventos) ---

        // Quando o usuário clica em "Salvar".
        // O "async" diz ao sistema: "Essa operação pode demorar, não trave a tela!"
        private async void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                // O "await" é onde o sistema "espera" a resposta do banco.
                // Mandamos o "cérebro" salvar o que estiver na caixa de texto.
                await _controller.SalvarNovoFabricante(txtNome.Text);

                // Se chegou aqui, deu certo!
                MessageBox.Show("Fabricante salvo com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Limpamos a bagunça:
                txtNome.Clear(); // Limpa a caixa de texto
                CarregarFabricantes(); // Atualiza a lista (para mostrar o novo item)
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Quando o usuário clica em uma CÉLULA da tabela.
        private void dgvFabricantes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Primeiro, checamos se o clique foi em uma linha válida
            // (e não no cabeçalho, que é a linha -1)
            if (e.RowIndex >= 0)
            {
                // Pega a linha inteira que o usuário clicou
                DataGridViewRow linhaSelecionada = dgvFabricantes.Rows[e.RowIndex];

                // "Pescamos" o ID e o Nome dessa linha:
                // 1. Guardamos o ID na nossa "memória" (idFabricanteSelecionado)
                idFabricanteSelecionado = Convert.ToInt32(linhaSelecionada.Cells["IdFabricante"].Value);
                // 2. Jogamos o Nome na caixa de texto (para facilitar a edição)
                txtNome.Text = Convert.ToString(linhaSelecionada.Cells["Nome"].Value);
            }
        }

        // Quando o usuário clica em "Editar" (provavelmente).
        private async void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                // Pegamos o novo nome que o usuário digitou
                string novoNome = txtNome.Text;

                // Mandamos o "cérebro" atualizar, passando o ID (da nossa "memória") e o novo nome.
                await _controller.AtualizarFabricante(idFabricanteSelecionado, novoNome);

                MessageBox.Show("Fabricante atualizado com sucesso!");

                // Limpamos a bagunça:
                CarregarFabricantes(); // Atualiza a lista
                txtNome.Clear(); // Limpa o campo
                idFabricanteSelecionado = 0; // Zera a "memória"
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Quando o usuário clica em "Excluir".
        private async void btnExcluir_Click(object sender, EventArgs e)
        {
            // 1. Checagem de segurança: O usuário selecionou alguém?
            if (idFabricanteSelecionado == 0)
            {
                MessageBox.Show("Por favor, selecione um fabricante da lista para excluir.");
                return; // Para a execução aqui mesmo.
            }

            // 2. Pergunta de confirmação (MUITO IMPORTANTE!)
            var resultado = MessageBox.Show("Tem certeza que deseja excluir este fabricante?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            // 3. Se o usuário clicou em "Sim"...
            if (resultado == DialogResult.Yes)
            {
                try
                {
                    // ...mandamos o "cérebro" excluir o ID da nossa "memória".
                    await _controller.ExcluirFabricante(idFabricanteSelecionado);

                    MessageBox.Show("Fabricante excluído com sucesso!");

                    // Limpamos a bagunça:
                    CarregarFabricantes();
                    txtNome.Clear();
                    idFabricanteSelecionado = 0;
                }
                catch (Exception ex)
                {
                    // O "cérebro" pode dar um erro (ex: "Não pode excluir fabricante que tem peças"),
                    // e nós mostramos esse erro aqui.
                    MessageBox.Show("Erro ao excluir: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    } // Fim da classe (da tela)
} // Fim do namespace (do projeto)
