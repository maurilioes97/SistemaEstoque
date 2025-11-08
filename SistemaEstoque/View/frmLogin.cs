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
            //Pegar os dados da tela
            string login = txtLogin.Text;
            string senha = txtSenha.Text;

            //Conectar ao banco de dados
            // O 'using' garante que a conexão será fechada automaticamente
            using (var context = new EstoquePecasContext())
            {
                //Procurar o usuário no banco
                var usuario = context.Usuarios.FirstOrDefault(u => u.Login == login && u.Senha == senha);

                //Verificar se o usuário foi encontrado
                if (usuario != null)
                {
                    //VERIFICAR SE É ADMIN (ID == 1)
                    bool eAdmin = (usuario.IdUsuario == 1); // Assumindo que seu 'usuario' tem a prop 'Id'


                    // Nós passamos o ID, o Nome e o status de Admin
                    SessaoUsuario.IniciarSessao(usuario.IdUsuario, usuario.Nome, eAdmin);
                    MessageBox.Show($"Bem-vindo, {usuario.Nome}!");
                    frmPrincipal telaPrincipal = new frmPrincipal();
                    telaPrincipal.Show();

                    // Esconder tela de login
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

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
