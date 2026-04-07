using Microsoft.EntityFrameworkCore;
using RotaFilho.Entity;
using System;

namespace RotaFilho.Data.DbContext
{
    public class DbContextRotaFilho : Microsoft.EntityFrameworkCore.DbContext
    {


        public DbContextRotaFilho(DbContextOptions<DbContextRotaFilho> options) : base(options)
        {
        }

        public DbSet<Entity.Filho> Filhos { get; set; }
        public DbSet<Entity.Dispositivo> Dispositivos { get; set; }
        public DbSet<Entity.HistoricoLocalizacao> HistoricoLocalizacoes { get; set; }
        public DbSet<Entity.LocalizacaoAtual> LocalizacaoAtual { get; set; }

        public DbSet<Entity.Usuario> Usuarios { get; set; }

        public DbSet<Entity.StatusDispositivo> StatusDispositivos { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configurações adicionais do modelo podem ser feitas aqui
            modelBuilder.Entity<Filho>()
            .HasIndex(u => u.Email)
            .IsUnique();
        }




    }
}
