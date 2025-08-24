using System.ComponentModel.DataAnnotations;

namespace Torneio_dos_Gladiadores.DB
{
    public class Permissions
    {
        [Required(ErrorMessage = "Ocorreu um erro.")]
        public int ID { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        [StringLength(45)]
        public required string USERNAME { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        [StringLength(50)]
        public required string TWITCH_ID { get; set; }

        [StringLength(45)]
        public string? PASSWORD { get; set; }

        [StringLength(500)]
        public string? EMAIL { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        [StringLength(45)]
        public required string ROLE { get; set; }

        [StringLength(100)]
        public string? TOKEN { get; set; }

        [StringLength(100)]
        public string? RENEW_TOKEN { get; set; }
    }
}