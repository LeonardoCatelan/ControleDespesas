using ControleDespesas.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ControleDespesas.Infra
{
    public class AppDbContext : DbContext
    {
        public DbSet<Despesa> Despesas => Set<Despesa>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //Cria o .db na pasta da aplicação
            var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "despesas.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Despesa>(e =>
            {
                e.Property(x => x.Descricao).HasMaxLength(200).IsRequired();
                e.Property(x => x.Valor).HasColumnType("TEXT");
            });
        }
    }
}
