using Microsoft.EntityFrameworkCore;
using BibliotecaOnline.Domain.Entities;

namespace BibliotecaOnline.Infrastructure.Data
{
    /// <summary>
    /// Contexto do Entity Framework para a aplicação
    /// </summary>
    public class BibliotecaContext : DbContext
    {
        public BibliotecaContext(DbContextOptions<BibliotecaContext> options) : base(options)
        {
        }

        public DbSet<Genero> Generos { get; set; }
        public DbSet<Autor> Autores { get; set; }
        public DbSet<Livro> Livros { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurações de mapeamento
            modelBuilder.Entity<Genero>(entity =>
            {
                entity.ToTable("generos");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Nome).HasColumnName("nome").HasMaxLength(100).IsRequired();
                entity.Property(e => e.Descricao).HasColumnName("descricao").HasMaxLength(500);
                entity.Property(e => e.DataCriacao).HasColumnName("data_criacao").IsRequired();
                entity.Property(e => e.DataAtualizacao).HasColumnName("data_atualizacao");
                entity.Property(e => e.Ativo).HasColumnName("ativo").IsRequired();

                entity.HasIndex(e => e.Nome).IsUnique();
            });

            modelBuilder.Entity<Autor>(entity =>
            {
                entity.ToTable("autores");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Nome).HasColumnName("nome").HasMaxLength(200).IsRequired();
                entity.Property(e => e.Biografia).HasColumnName("biografia").HasMaxLength(2000);
                entity.Property(e => e.DataNascimento).HasColumnName("data_nascimento");
                entity.Property(e => e.Nacionalidade).HasColumnName("nacionalidade").HasMaxLength(100);
                entity.Property(e => e.DataCriacao).HasColumnName("data_criacao").IsRequired();
                entity.Property(e => e.DataAtualizacao).HasColumnName("data_atualizacao");
                entity.Property(e => e.Ativo).HasColumnName("ativo").IsRequired();
            });

            modelBuilder.Entity<Livro>(entity =>
            {
                entity.ToTable("livros");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Titulo).HasColumnName("titulo").HasMaxLength(300).IsRequired();
                entity.Property(e => e.Subtitulo).HasColumnName("subtitulo").HasMaxLength(200);
                entity.Property(e => e.ISBN).HasColumnName("isbn").HasMaxLength(20);
                entity.Property(e => e.AnoPublicacao).HasColumnName("ano_publicacao").IsRequired();
                entity.Property(e => e.NumeroPaginas).HasColumnName("numero_paginas");
                entity.Property(e => e.Editora).HasColumnName("editora").HasMaxLength(200);
                entity.Property(e => e.Sinopse).HasColumnName("sinopse").HasMaxLength(2000);
                entity.Property(e => e.Idioma).HasColumnName("idioma").HasMaxLength(50);
                entity.Property(e => e.AutorId).HasColumnName("autor_id").IsRequired();
                entity.Property(e => e.GeneroId).HasColumnName("genero_id").IsRequired();
                entity.Property(e => e.DataCriacao).HasColumnName("data_criacao").IsRequired();
                entity.Property(e => e.DataAtualizacao).HasColumnName("data_atualizacao");
                entity.Property(e => e.Ativo).HasColumnName("ativo").IsRequired();

                entity.HasIndex(e => e.ISBN).IsUnique();

                entity.HasOne(e => e.Autor)
                      .WithMany(a => a.Livros)
                      .HasForeignKey(e => e.AutorId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Genero)
                      .WithMany(g => g.Livros)
                      .HasForeignKey(e => e.GeneroId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}