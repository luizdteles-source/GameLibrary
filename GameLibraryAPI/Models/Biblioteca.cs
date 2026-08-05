using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GameLibraryAPI.Models;

public class Biblioteca
{
    public int UsuarioId { get; set; }

    public Usuario? Usuario { get; set; }

    public int JogoId { get; set; }

    public Jogo? Jogo { get; set; }

    public DateTime DataCompra { get; set; }
}