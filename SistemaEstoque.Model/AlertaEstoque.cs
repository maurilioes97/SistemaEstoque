// Em: SistemaEstoque.Model/Models/AlertaEstoque.cs
// Esta NÃO é uma tabela do banco, é apenas uma classe auxiliar (DTO)

namespace SistemaEstoque.Model
{
    public class AlertaEstoque
    {
        public string NomePeca { get; set; }
        public string Localizacao { get; set; }
        public int QuantidadeAtual { get; set; }
        public int EstoqueMinimo { get; set; }
    }
}