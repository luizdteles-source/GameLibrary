using Microsoft.EntityFrameworkCore;
using GameLibraryAPI.Models;

namespace GameLibraryAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Jogo> Jogos => Set<Jogo>();

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    public DbSet<Genero> Generos => Set<Genero>();

    public DbSet<Biblioteca> Bibliotecas => Set<Biblioteca>();

   protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Jogo>()
        .Property(j => j.Preco)
        .HasPrecision(18, 2);

        modelBuilder.Entity<Biblioteca>()
            .HasKey(b => new
            {
                b.UsuarioId,
                b.JogoId
            });

        modelBuilder.Entity<Biblioteca>()
            .HasOne(b => b.Usuario)
            .WithMany(u => u.Bibliotecas)
            .HasForeignKey(b => b.UsuarioId);

        modelBuilder.Entity<Biblioteca>()
            .HasOne(b => b.Jogo)
            .WithMany(j => j.Bibliotecas)
            .HasForeignKey(b => b.JogoId);

        modelBuilder.Entity<Genero>().HasData(
new Genero { Id = 1, Nome = "RPG" },
new Genero { Id = 2, Nome = "FPS" },
new Genero { Id = 3, Nome = "Aventura" }
);

        modelBuilder.Entity<Jogo>().HasData(
            new Jogo
            {
                Id = 1,
                Nome = "Elden Ring",
                Preco = 249.90m,
                GeneroId = 1
            },
            new Jogo
            {
                Id = 2,
                Nome = "Minecraft",
                Preco = 99.90m,
                GeneroId = 3
            }
        );

        modelBuilder.Entity<Usuario>().HasData(
            new Usuario
            {
                Id = 1,
                Nome = "Luiz",
                Email = "luiz@email.com"
            },
            new Usuario
            {
                Id = 2,
                Nome = "Maria",
                Email = "maria@email.com"
            }
        );
    }
}