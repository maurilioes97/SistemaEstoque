using Microsoft.EntityFrameworkCore; // Precisamos disso para o FindAsync
using SistemaEstoque.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaEstoque.Model.Controllers
{
    public class FabricanteController
    {
        // 1. O Controller agora TEM um campo para o contexto
        private readonly EstoquePecasContext _context;

        // 2. Ele RECEBE o contexto pelo construtor (Injeção)
        public FabricanteController(EstoquePecasContext context)
        {
            _context = context;
        }

        // 3. O método GetContext() FOI REMOVIDO.

        // 4. Os métodos agora usam o _context (sem 'using')
        public List<Fabricante> ListarTodos()
        {
            return _context.Fabricantes.OrderBy(f => f.Nome).ToList();
        }

        public async Task SalvarNovoFabricante(string nomeFabricante)
        {
            if (string.IsNullOrWhiteSpace(nomeFabricante))
            {
                throw new System.Exception("O nome não pode estar vazio.");
            }

            var novoFabricante = new Fabricante
            {
                Nome = nomeFabricante
            };

            _context.Fabricantes.Add(novoFabricante);
            await _context.SaveChangesAsync(); // Salva no _context
        }

        public async Task AtualizarFabricante(int idFabricante, string novoNome)
        {
            if (string.IsNullOrWhiteSpace(novoNome))
            {
                throw new System.Exception("O nome não pode estar vazio.");
            }
            if (idFabricante == 0)
            {
                throw new System.Exception("Nenhum fabricante foi selecionado.");
            }

            var fabricante = await _context.Fabricantes.FindAsync(idFabricante);

            if (fabricante != null)
            {
                fabricante.Nome = novoNome;
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new System.Exception("Fabricante não encontrado.");
            }
        }

        public async Task ExcluirFabricante(int idFabricante)
        {
            if (idFabricante == 0)
            {
                throw new System.Exception("Nenhum fabricante foi selecionado.");
            }

            var fabricante = await _context.Fabricantes.FindAsync(idFabricante);

            if (fabricante != null)
            {
                _context.Fabricantes.Remove(fabricante);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new System.Exception("Fabricante não encontrado.");
            }
        }
    }
}
