// Em: SistemaEstoque.Model/Controllers/DashboardController.cs

using Microsoft.EntityFrameworkCore;
using SistemaEstoque.Model; // Onde está EstoquePecasContext e AlertaEstoque
using System.Collections.Generic;
using System.Linq;

namespace SistemaEstoque.Model.Controllers
{
    public class DashboardController
    {
        private EstoquePecasContext GetContext()
        {
            return new EstoquePecasContext();
        }

        // Total de Peças no Estoque
        public int GetTotalItensEmEstoque()
        {
            using (var context = GetContext())
            {
                // Soma a coluna 'Quantidade' de todas as peças
                return context.Pecas.Sum(p => p.Quantidade);
            }
        }

        // Alertas de Estoque Baixo
        public List<AlertaEstoque> GetAlertasEstoqueBaixo()
        {
            using (var context = GetContext())
            {
                // Busca peças ONDE a Qtde é Menor ou Igual ao Mínimo
                return context.Pecas
                    .Where(p => p.Quantidade <= p.EstoqueMinimo)
                    .Include(p => p.IdBinNavigation) // Para sabermos o Código do Bin
                    .Select(p => new AlertaEstoque
                    {
                        NomePeca = p.Nome,
                        Localizacao = p.IdBinNavigation.Codigo,
                        QuantidadeAtual = p.Quantidade,
                        EstoqueMinimo = p.EstoqueMinimo
                    })
                    .OrderBy(a => a.QuantidadeAtual) // Mostra os piores casos primeiro
                    .ToList();
            }
        }

        // Últimas Movimentações
        public List<MovimentacaoEstoque> GetHistoricoRecente()
        {
            using (var context = GetContext())
            {
                return context.MovimentacaoEstoques
                    .Include(m => m.IdUsuarioNavigation) // Traz o nome do usuário
                    .Include(m => m.IdPecaNavigation)   // Traz o nome da peça
                    .OrderByDescending(m => m.DataHora) // Mais recentes primeiro
                    .Take(50) // Pega apenas as últimas 50
                    .ToList();
            }
        }
    }
}