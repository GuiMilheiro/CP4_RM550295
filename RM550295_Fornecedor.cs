using System.ComponentModel.DataAnnotations;

namespace ConsoleApp1.Models
{
    public class RM550295_Fornecedor
    {
        [Key]
        public int idFornecedor { get; set; }
        public string? nrCEP { get; set; }
        public string? dsEndereco { get; set; }
        public string? Estado { get; set; }
        public string? Cidade { get; set; }
    }
}