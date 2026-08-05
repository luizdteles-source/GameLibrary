using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace GameLibraryAPI.DTOs.Requests;

public class CriarJogoDTO
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100)]
    public string Nome { get; set; } = "";

    [Range(0.01, 10000)]
    public decimal Preco { get; set; }

    [Required]
    public int GeneroId { get; set; }
}