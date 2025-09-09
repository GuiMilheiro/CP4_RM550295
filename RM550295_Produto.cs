using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConsoleApp1.Models
{
    public class RM550295_Produto
    {
        [Key]
        public int idProduto { get; set; }
        public string? nmProduto { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal preco { get; set; }
    }
}