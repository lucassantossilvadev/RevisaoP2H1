using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Uniaraxa.Domain.Entities
{
    public class Jogo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Titulo é obrigatório")]
        [StringLength(100, ErrorMessage = "Titulo deve ter no máximo 100 caracteres")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Genero é obrigatório")]
        [StringLength(50, ErrorMessage = "Genero deve ter no máximo 50 caracteres")]
        public string Genero { get; set; } = string.Empty;

        [Range(1950, 2100, ErrorMessage = "AnoLancamento deve estar entre 1950 e 2100")]
        public int AnoLancamento { get; set; }

        [Required(ErrorMessage = "Desenvolvedora é obrigatória")]
        [StringLength(100, ErrorMessage = "Desenvolvedora deve ter no máximo 100 caracteres")]
        public string Desenvolvedora { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "999999", ErrorMessage = "Preco não pode ser negativo")]
        public decimal Preco { get; set; }

        public bool Ativo { get; set; } = true;
    }
}
