using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConsoleApp1.Models
{
    public class RM550295_Pedido
    {
        [Key]
        public int idPedido { get; set; }
        public DateTime dataPedido { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal valorTotal { get; set; }
    }
}