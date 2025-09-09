using Checkpoint2.Models;
using ConsoleApp1.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Checkpoint2.Data
{
    public class DatabaseContext : DbContext
    {
        public DbSet<RM550295_Fornecedor> Fornecedores { get; set; }
        public DbSet<RM550295_Produto> Produtos { get; set; }
        public DbSet<RM550295_Pedido> Pedidos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Use o SQL Server LocalDB. A string de conexão aponta para um banco local.
            // O nome do banco será "Checkpoint2DB"
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=Checkpoint2DB;Trusted_Connection=True;");
        }
    }
}