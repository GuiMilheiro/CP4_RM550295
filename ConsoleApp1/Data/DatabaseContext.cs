using Microsoft.EntityFrameworkCore;
using ConsoleApp1.Models; // Importa a pasta onde suas entidades estão

namespace ConsoleApp1.Data
{
    public class DatabaseContext : DbContext
    {
        // Cada DbSet representa uma tabela no banco de dados
        public DbSet<RM550295_Fornecedor> Fornecedores { get; set; }
        public DbSet<RM550295_Produto> Produtos { get; set; }
        public DbSet<RM550295_Pedido> Pedidos { get; set; }

        // Este método configura a conexão com o banco de dados
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Estamos dizendo para usar o SQL Server LocalDB.
            // O nome do banco de dados será "Checkpoint2DB".
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=Checkpoint2DB;Trusted_Connection=True;");
        }
    }
}