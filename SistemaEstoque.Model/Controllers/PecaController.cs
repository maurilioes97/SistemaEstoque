// Em: SistemaEstoque.Model/Controllers/PecaController.cs

using Microsoft.EntityFrameworkCore;
using SistemaEstoque.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaEstoque.Model.Controllers
{
    public class PecaController
    {
        private readonly EstoquePecasContext _context;

        public PecaController(EstoquePecasContext context)
        {
            _context = context;
        }

        // --- MÉTODOS DE BUSCA (READ) ---

        public List<Peca> ListarPecas()
        {
            return _context.Pecas
                .Include(p => p.IdFabricanteNavigation)
                .Include(p => p.IdBinNavigation)
                .OrderBy(p => p.Nome)
                .ToList();
        }

        public List<Fabricante> ListarFabricantes()
        {
            return _context.Fabricantes.OrderBy(f => f.Nome).ToList();
        }

        // Lógica do Interlock: Lista apenas Bins que não estão em uso
        public List<Bin> ListarBinsDisponiveis()
        {
            var idsBinsEmUso = _context.Pecas.Select(p => p.IdBin);
            return _context.Bins
                .Where(b => !idsBinsEmUso.Contains(b.IdBin))
                .OrderBy(b => b.Codigo)
                .ToList();
        }

        // --- MÉTODO DE CRIAÇÃO (CREATE) ---

        public async Task SalvarPeca(string nome, string descricao, int estoqueMinimo, int idFabricante, int idBin)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new System.Exception("O nome da peça é obrigatório.");
            if (idFabricante == 0)
                throw new System.Exception("Selecione um fabricante.");
            if (idBin == 0)
                throw new System.Exception("Selecione um bin (localização).");

            // Checagem de segurança do Interlock
            if (await _context.Pecas.AnyAsync(p => p.IdBin == idBin))
            {
                throw new System.Exception("Erro de Interlock: Este Bin já está sendo usado por outra peça. Atualize a lista.");
            }

            var novaPeca = new Peca
            {
                Nome = nome,
                Descricao = descricao,
                EstoqueMinimo = estoqueMinimo,
                IdFabricante = idFabricante,
                IdBin = idBin,
                Quantidade = 0
            };

            _context.Pecas.Add(novaPeca);
            await _context.SaveChangesAsync();
        }

        // --- MÉTODO DE ATUALIZAÇÃO (UPDATE) ---

        public async Task AtualizarPeca(int idPeca, string nome, string descricao, int estoqueMinimo, int idFabricante, int idBin)
        {
            if (idPeca == 0)
                throw new System.Exception("Nenhuma peça selecionada.");
            if (string.IsNullOrWhiteSpace(nome))
                throw new System.Exception("O nome da peça é obrigatório.");
            if (idFabricante == 0)
                throw new System.Exception("Selecione um fabricante.");
            if (idBin == 0)
                throw new System.Exception("Selecione um bin (localização).");

            var peca = await _context.Pecas.FindAsync(idPeca);
            if (peca == null)
            {
                throw new System.Exception("Peça não encontrada.");
            }

            // LÓGICA DO INTERLOCK (EDIÇÃO):
            // O usuário está tentando MUDAR o Bin?
            if (peca.IdBin != idBin)
            {
                // Sim, ele está mudando. Precisamos verificar se o NOVO Bin está livre.
                if (await _context.Pecas.AnyAsync(p => p.IdBin == idBin))
                {
                    throw new System.Exception("Erro de Interlock: O novo Bin selecionado já está em uso.");
                }
            }

            peca.Nome = nome;
            peca.Descricao = descricao;
            peca.EstoqueMinimo = estoqueMinimo;
            peca.IdFabricante = idFabricante;
            peca.IdBin = idBin;

            await _context.SaveChangesAsync();
        }

        // --- MÉTODO DE EXCLUSÃO (DELETE) ---

        public async Task ExcluirPeca(int idPeca)
        {
            if (idPeca == 0)
                throw new System.Exception("Nenhuma peça selecionada.");

            var peca = await _context.Pecas.FindAsync(idPeca);
            if (peca == null)
            {
                throw new System.Exception("Peça não encontrada.");
            }

            if (await _context.MovimentacaoEstoques.AnyAsync(m => m.IdPeca == idPeca))
            {
                throw new System.Exception("Não é possível excluir: Esta peça possui um histórico de movimentações.");
            }
            if (peca.Quantidade != 0)
            {
                throw new System.Exception("Não é possível excluir: A quantidade em estoque não é zero. Faça um ajuste de saída primeiro.");
            }

            _context.Pecas.Remove(peca);
            await _context.SaveChangesAsync();
        }
    }
}