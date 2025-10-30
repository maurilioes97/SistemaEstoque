using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaEstoque.Model;

namespace SistemaEstoque
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 1. Pegar os dados da tela
            string login = txtLogin.Text;
            string senha = txtSenha.Text;

            // 2. Conectar ao banco de dados
            // O 'using' garante que a conexão será fechada automaticamente
            using (var context = new EstoquePecasContext())
            {
                // 3. Procurar o usuário no banco
                // Lembre-se que, no banco, a senha está em texto plano (como pedimos)
                var usuario = context.Usuarios.FirstOrDefault(u => u.Login == login && u.Senha == senha);

                // 4. Verificar se o usuário foi encontrado
                if (usuario != null)
                {
                    // Deu certo!
                    MessageBox.Show($"Bem-vindo, {usuario.Nome}!");

                    // Abrir a tela principal
                    frmPrincipal telaPrincipal = new frmPrincipal();
                    telaPrincipal.Show();

                    // Esconder esta tela de login
                    this.Hide();
                }
                else
                {
                    // Deu errado!
                    MessageBox.Show("Login ou senha inválidos.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtSenha_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
