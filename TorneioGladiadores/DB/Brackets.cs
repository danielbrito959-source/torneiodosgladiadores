using System.ComponentModel.DataAnnotations;

namespace Torneio_dos_Gladiadores.DB
{
    public class Bracket
    {
        [Required(ErrorMessage = "Ocorreu um erro.")]
        public int ID { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        public int ID_CUP { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        [StringLength(100)]
        public required string TEAM { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        [StringLength(10)]
        public required string TEAM_TAG { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        public int TEAM_ID { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        [StringLength(5)]
        public string POSITION { get; set; }
    }
}