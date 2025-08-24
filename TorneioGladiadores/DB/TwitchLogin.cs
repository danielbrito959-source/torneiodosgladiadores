using System.ComponentModel.DataAnnotations;

namespace Torneio_dos_Gladiadores.DB
{
    public class TwitchLogin
    {
        [Required(ErrorMessage = "Ocorreu um erro.")]
        public int ID { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        [StringLength(50)]
        public required string TWITCH_ID { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        [StringLength(300)]
        public required string NAME { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        [StringLength(500)]
        public required string EMAIL { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        public required DateTime LOGIN { get; set; }

        public DateTime? LOGOUT { get; set; }

        [Required]
        public bool IS_SUB { get; set; }
    }
}