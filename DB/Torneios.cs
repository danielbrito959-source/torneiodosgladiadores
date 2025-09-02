using System.ComponentModel.DataAnnotations;

namespace Torneio_dos_Gladiadores.DB
{
    public class Torneios
    {
        [Required(ErrorMessage = "Ocorreu um erro.")]
        public int ID { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        [StringLength(500)]
        public required string NAME { get; set; }

        [Required(ErrorMessage = "Necessário data de ínicio.")]
        public required DateTime START_DATE { get; set; }

        public DateTime? END_DATE { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        public required bool ACTIVE { get; set; }

        public int? WINNER { get; set; }

        public int? MVP { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        public required bool INSCRICOES { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        public required bool ONLY_SUBS { get; set; }

        [StringLength(500)]
        public string? VIDEO { get; set; }
    }
}
