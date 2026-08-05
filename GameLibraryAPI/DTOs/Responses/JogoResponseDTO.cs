using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GameLibraryAPI.DTOs.Responses;

public class JogoResponseDTO
{
    public int Id { get; set; }

    public string Nome { get; set; } = "";

    public decimal Preco { get; set; }

    public string Genero { get; set; } = "";
}