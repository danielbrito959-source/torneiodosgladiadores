using System.ComponentModel.DataAnnotations;

namespace Torneio_dos_Gladiadores.DB
{
    public class Logs
    {
        [Required(ErrorMessage = "Ocorreu um erro.")]
        public int ID { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        public int USER { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        [StringLength(500)]
        public required string ACTION { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        public DateTime DATE { get; set; }
    }
}