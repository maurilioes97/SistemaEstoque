// Em: SistemaEstoque.Model/Controllers/UsuarioController.cs

using Microsoft.EntityFrameworkCore;
using SistemaEstoque.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaEstoque.Model.Controllers
{
    public class UsuarioController
    {
        private readonly EstoquePecasContext _context;

        public UsuarioController(EstoquePecasContext context)
        {
            _context = context;
        }

        // --- MÉTODOS DE BUSCA (READ) ---
        public List<Usuario> ListarUsuarios()
        {
            // Ordena por nome e retorna a lista
            return _context.Usuarios.OrderBy(u => u.Nome).ToList();
        }

        // --- MÉTODO DE CRIAÇÃO (CREATE) ---
        public async Task SalvarUsuario(string nome, string login, string senha)
        {
            // Validações
            if (string.IsNullOrWhiteSpace(nome))
                throw new System.Exception("O Nome é obrigatório.");
            if (string.IsNullOrWhiteSpace(login))
                throw new System.Exception("O Login é obrigatório.");
            if (string.IsNullOrWhiteSpace(senha))
                throw new System.Exception("A Senha é obrigatória.");

            // Regra de Negócio: Login deve ser único
            if (await _context.Usuarios.AnyAsync(u => u.Login == login))
            {
                throw new System.Exception("Este Login já está em uso.");
            }

            var novoUsuario = new Usuario
            {
                Nome = nome,
                Login = login,
                Senha = senha // Senha em texto plano (como definido para o projeto)
            };

            _context.Usuarios.Add(novoUsuario);
            await _context.SaveChangesAsync();
        }

        // --- MÉTODO DE ATUALIZAÇÃO (UPDATE) ---
        public async Task AtualizarUsuario(int idUsuario, string nome, string login, string senha)
        {
            if (idUsuario == 0)
                throw new System.Exception("Nenhum usuário selecionado.");
            if (string.IsNullOrWhiteSpace(nome))
                throw new System.Exception("O Nome é obrigatório.");
            if (string.IsNullOrWhiteSpace(login))
                throw new System.Exception("O Login é obrigatório.");
            // (Nota: Permitimos senha em branco na atualização, 
            //  caso o usuário não queira mudá-la)

            var usuario = await _context.Usuarios.FindAsync(idUsuario);
            if (usuario == null)
            {
                throw new System.Exception("Usuário não encontrado.");
            }

            // Regra de Negócio: Login deve ser único (e não ser dele mesmo)
            if (await _context.Usuarios.AnyAsync(u => u.Login == login && u.IdUsuario != idUsuario))
            {
                throw new System.Exception("Este Login já está em uso por outro usuário.");
            }

            // Atualiza os dados
            usuario.Nome = nome;
            usuario.Login = login;

            // Só atualiza a senha se o usuário digitou uma nova
            if (!string.IsNullOrWhiteSpace(senha))
            {
                usuario.Senha = senha;
            }

            await _context.SaveChangesAsync();
        }

        // --- MÉTODO DE EXCLUSÃO (DELETE) ---
        public async Task ExcluirUsuario(int idUsuario)
        {
            if (idUsuario == 0)
                throw new System.Exception("Nenhum usuário selecionado.");

            // Regra de Negócio: Não pode excluir usuário 'admin' (ID 1)
            if (idUsuario == 1)
            {
                throw new System.Exception("Não é permitido excluir o usuário Administrador principal.");
            }

            var usuario = await _context.Usuarios.FindAsync(idUsuario);
            if (usuario == null)
            {
                throw new System.Exception("Usuário não encontrado.");
            }

            // Regra de Negócio: Não pode excluir se tiver movimentações
            if (await _context.MovimentacaoEstoques.AnyAsync(m => m.IdUsuario == idUsuario))
            {
                throw new System.Exception("Não é possível excluir: Este usuário possui um histórico de movimentações.");
            }

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
        }
    }
}