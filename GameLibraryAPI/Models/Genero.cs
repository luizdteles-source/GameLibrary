using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GameLibraryAPI.Models;

public class Genero
{
    public int Id { get; set; }

    public string Nome { get; set; } = "";

    public List<Jogo> Jogos { get; set; } = new();
}