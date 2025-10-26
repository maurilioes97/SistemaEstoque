// Em: SistemaEstoque.Model/Services/EstoqueService.cs

using Microsoft.EntityFrameworkCore;
using SistemaEstoque.Model; // Onde está seu EstoquePecasContext
using System.Threading.Tasks;

namespace SistemaEstoque.Model.Services
{
    public class EstoqueService
    {
        // 1. O campo para guardar o contexto
        private readonly EstoquePecasContext _context;

        // 2. O construtor que recebe o contexto (Injeção de Dependência)
        public EstoqueService(EstoquePecasContext context)
        {
            _context = context;
        }

        //
        // 3. O MÉTODO CORRIGIDO (com string?)
        //
        public async Task RegistrarMovimentacaoAsync(int idPeca, int idUsuario, string tipo, int quantidade, string? observacao = null)
        {
            // Validações
            if (quantidade <= 0)
            {
                throw new System.Exception("A quantidade deve ser maior que zero.");
            }
            if (tipo == "RETIRADA" || tipo == "AJUSTE_NEGATIVO")
            {
                // A Stored Procedure já faz isso, mas é bom checar no C# também
                var peca = await _context.Pecas.FindAsync(idPeca);
                if (peca == null)
                    throw new System.Exception("Peça não encontrada.");
                if (peca.Quantidade < quantidade)
                    throw new System.Exception("Estoque insuficiente (verificado pelo C#).");
            }

            // Constrói os parâmetros para a Stored Procedure
            var pIdPeca = new Microsoft.Data.SqlClient.SqlParameter("@IdPeca", idPeca);
            var pIdUsuario = new Microsoft.Data.SqlClient.SqlParameter("@IdUsuario", idUsuario);
            var pTipoMov = new Microsoft.Data.SqlClient.SqlParameter("@TipoMovimentacao", tipo);
            var pQtde = new Microsoft.Data.SqlClient.SqlParameter("@QtdeMovimentada", quantidade);

            // Se 'observacao' for nulo, envia o DBNull.Value para o SQL
            var pObs = new Microsoft.Data.SqlClient.SqlParameter("@Observacao", observacao == null ? System.DBNull.Value : observacao);

            // Executa a Stored Procedure (que tem a transação)
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_RegistrarMovimentacao @IdPeca, @IdUsuario, @TipoMovimentacao, @QtdeMovimentada, @Observacao",
                pIdPeca, pIdUsuario, pTipoMov, pQtde, pObs
            );
        }
    }
}