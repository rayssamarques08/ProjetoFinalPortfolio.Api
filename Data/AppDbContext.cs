using Microsoft.EntityFrameworkCore;
using ProjetoFinalPortfolio.Api.Models;
namespace ProjetoFinalPortfolio.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Turma> Turma { get; set; }
        public DbSet<Aluno> Aluno { get; set; }
        public DbSet<Projeto> Projeto { get; set; }
        public DbSet<Usuario> Usuario { get; set; }
    }
}
