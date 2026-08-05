using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GameLibraryAPI.Models;

public class Jogo
{
    public int Id { get; set; }

    public string Nome { get; set; } = "";

    public decimal Preco { get; set; }

    public int GeneroId { get; set; }

    public Genero? Genero { get; set; }

    public List<Biblioteca> Bibliotecas { get; set; } = new();
}