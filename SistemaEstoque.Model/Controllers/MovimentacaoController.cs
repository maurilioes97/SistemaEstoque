// Em: SistemaEstoque.Model/Controllers/MovimentacaoController.cs

using Microsoft.EntityFrameworkCore;
using SistemaEstoque.Model;
using System.Collections.Generic;
using System.Linq;

namespace SistemaEstoque.Model.Controllers
{
    public class MovimentacaoController
    {
        // Este é o único método de que precisamos
        public List<MovimentacaoEstoque> ListarHistorico()
        {
            using (var context = new EstoquePecasContext())
            {
                return context.MovimentacaoEstoques
                    .Include(m => m.IdUsuarioNavigation) // Traz o nome do usuário
                    .Include(m => m.IdPecaNavigation)   // Traz o nome da peça
                    .OrderByDescending(m => m.DataHora) // Mais recentes primeiro
                    .Take(100) // Pega apenas os 100 mais recentes
                    .ToList();
            }
        }

        // O método ListarHistoricoPorPeca(int idPeca) foi REMOVIDO.
    }
}