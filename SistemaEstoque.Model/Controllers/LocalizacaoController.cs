using Microsoft.EntityFrameworkCore;
using SistemaEstoque.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaEstoque.Model.Controllers
{
    public class LocalizacaoController
    {
        private readonly EstoquePecasContext _context;

        public LocalizacaoController(EstoquePecasContext context)
        {
            _context = context;
        }

        // --- MÉTODOS PARA PRATELEIRAS ---

        public List<Prateleira> ListarPrateleiras()
        {
            return _context.Prateleiras.OrderBy(p => p.Letra).ToList();
        }

        public async Task SalvarPrateleira(string letra)
        {
            if (string.IsNullOrWhiteSpace(letra))
            {
                throw new System.Exception("A letra da prateleira não pode estar vazia.");
            }

            if (await _context.Prateleiras.AnyAsync(p => p.Letra == letra))
            {
                throw new System.Exception("Esta prateleira já está cadastrada.");
            }

            var novaPrateleira = new Prateleira { Letra = letra };
            _context.Prateleiras.Add(novaPrateleira);
            await _context.SaveChangesAsync();
        }

        // --- MÉTODOS UPDATE/DELETE PARA PRATELEIRAS ---

        public async Task AtualizarPrateleira(int idPrateleira, string novaLetra)
        {
            if (idPrateleira == 0)
                throw new System.Exception("Nenhuma prateleira selecionada.");
            if (string.IsNullOrWhiteSpace(novaLetra))
                throw new System.Exception("A letra não pode estar vazia.");

            // Verifica se a nova letra já existe em OUTRA prateleira
            if (await _context.Prateleiras.AnyAsync(p => p.Letra == novaLetra && p.IdPrateleira != idPrateleira))
            {
                throw new System.Exception("Esta letra já está em uso por outra prateleira.");
            }

            var prateleira = await _context.Prateleiras.FindAsync(idPrateleira);
            if (prateleira != null)
            {
                prateleira.Letra = novaLetra;
                await _context.SaveChangesAsync();
            }
        }

        public async Task ExcluirPrateleira(int idPrateleira)
        {
            if (idPrateleira == 0)
                throw new System.Exception("Nenhuma prateleira selecionada.");

            // REGRA DE NEGÓCIO: Não pode excluir prateleira se ela tiver Bins
            if (await _context.Bins.AnyAsync(b => b.IdPrateleira == idPrateleira))
            {
                throw new System.Exception("Não é possível excluir esta prateleira, pois ela contém Bins. Exclua os Bins primeiro.");
            }

            var prateleira = await _context.Prateleiras.FindAsync(idPrateleira);
            if (prateleira != null)
            {
                _context.Prateleiras.Remove(prateleira);
                await _context.SaveChangesAsync();
            }
        }

        // --- MÉTODOS PARA BINS ---

        public List<Bin> ListarBins(int idPrateleira)
        {
            return _context.Bins
                .Where(b => b.IdPrateleira == idPrateleira)
                .OrderBy(b => b.Codigo)
                .ToList();
        }

        public async Task SalvarBin(int idPrateleira, string codigo)
        {
            if (idPrateleira == 0)
            {
                throw new System.Exception("Selecione uma prateleira primeiro.");
            }
            if (string.IsNullOrWhiteSpace(codigo))
            {
                throw new System.Exception("O código do bin não pode estar vazio.");
            }

            if (await _context.Bins.AnyAsync(b => b.Codigo == codigo))
            {
                throw new System.Exception("Este código de bin já existe.");
            }

            var novoBin = new Bin
            {
                IdPrateleira = idPrateleira,
                Codigo = codigo
            };
            _context.Bins.Add(novoBin);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarBin(int idBin, string novoCodigo)
        {
            if (idBin == 0)
                throw new System.Exception("Nenhum bin selecionado.");
            if (string.IsNullOrWhiteSpace(novoCodigo))
                throw new System.Exception("O código não pode estar vazio.");

            // Verifica se o novo código já existe em OUTRO bin
            if (await _context.Bins.AnyAsync(b => b.Codigo == novoCodigo && b.IdBin != idBin))
            {
                throw new System.Exception("Este código de bin já está em uso.");
            }

            var bin = await _context.Bins.FindAsync(idBin);
            if (bin != null)
            {
                bin.Codigo = novoCodigo;
                await _context.SaveChangesAsync();
            }
        }

        public async Task ExcluirBin(int idBin)
        {
            if (idBin == 0)
                throw new System.Exception("Nenhum bin selecionado.");

            // REGRA DE NEGÓCIO (INTERLOCK): Não pode excluir Bin se ele tiver Peças
            if (await _context.Pecas.AnyAsync(p => p.IdBin == idBin))
            {
                throw new System.Exception("Não é possível excluir este bin, pois ele está sendo usado por uma Peça (Interlock). Remova a peça primeiro.");
            }

            var bin = await _context.Bins.FindAsync(idBin);
            if (bin != null)
            {
                _context.Bins.Remove(bin);
                await _context.SaveChangesAsync();
            }
        }
    }
}
