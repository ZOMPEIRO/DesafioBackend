using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.EntityFrameworkCore;
using CadastroUsuarios.Properties.Models;

namespace CadastroUsuarios.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {

        }

        public DbSet<Usuario> TB_USUARIOS { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>().ToTable("TB_USUARIOS");

            modelBuilder.Entity<Usuario>().HasData
            (
              new Usuario() { Id = 1, Nome = "Felipe", Email = "felipezompeiro@gmail.com", DataCriacao = DateTime.Today },
            new Usuario() { Id = 2, Nome = "Kaique", Email = "kaique@gmail.com", DataCriacao = DateTime.Today },
             new Usuario() { Id = 3, Nome = "Gustavo", Email = "gustavo@gmail.com", DataCriacao = DateTime.Today }
            );
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties
            <string>().HaveColumnType("varchar").HaveMaxLength(100);
        }
    

         
    }
}