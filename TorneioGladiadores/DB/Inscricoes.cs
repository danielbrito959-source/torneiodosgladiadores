using System.ComponentModel.DataAnnotations;

namespace Torneio_dos_Gladiadores.DB
{
    public class Inscricoes
    {
        [Required(ErrorMessage = "Ocorreu um erro.")]
        public int ID { get; set; }

        [Required(ErrorMessage = "O campo RANK é obrigatório.")]
        [StringLength(45)]
        public required string RANK { get; set; }

        [Required(ErrorMessage = "O campo Main Role é obrigatório.")]
        [StringLength(45)]
        public required string MAIN_LANE { get; set; }

        [Required(ErrorMessage = "O campo Secondary Role é obrigatório.")]
        [StringLength(45)]
        public required string SEC_LANE { get; set; }

        [Required(ErrorMessage = "O campo Nick da Twitch é obrigatório.")]
        [StringLength(100)]
        public required string TWITCH { get; set; }

        [Required(ErrorMessage = "O campo Nick do LOL é obrigatório.")]
        [StringLength(100)]
        public required string LOL { get; set; }

        [Required(ErrorMessage = "O campo TAG do LOL é obrigatório.")]
        [StringLength(5)]
        public required string TAG { get; set; }

        [Required(ErrorMessage = "O campo Nick do Discord é obrigatório.")]
        [StringLength(100)]
        public required string DISCORD { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        public bool IS_SUB { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        public required DateTime DATE_REGISTERED { get; set; }

        public int? TEAM_ID { get; set; }

        [Required(ErrorMessage = "Necessário ID do Torneio")]
        public required int CUP_ID { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        public required bool DELETED { get; set; }
    }
}