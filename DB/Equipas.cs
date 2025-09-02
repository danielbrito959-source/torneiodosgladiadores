using System.ComponentModel.DataAnnotations;

namespace Torneio_dos_Gladiadores.DB
{
    public class Equipas
    {
        [Required(ErrorMessage = "Ocorreu um erro.")]
        public int IID { get; set; }

        [Required(ErrorMessage = "Ocorreu um erro.")]
        public int ID { get; set; }

        [Required(ErrorMessage = "O nome da equipa é obrigatório.")]
        [StringLength(300)]
        public string? NAME { get; set; }

        [Required(ErrorMessage = "O tag da equipa é obrigatório.")]
        [StringLength(5)]
        public string? TAG { get; set; }

        [Required(ErrorMessage = "O Top Laner é obrigatório.")]
        public int TOP { get; set; }

        [Required(ErrorMessage = "O rank do Top Laner é obrigatório.")]
        [StringLength(45)]
        public required string TOP_RANK { get; set; }

        [Required(ErrorMessage = "O nick do LoL do Top Laner é obrigatório.")]
        [StringLength(100)]
        public required string TOP_LOL { get; set; }

        [Required(ErrorMessage = "O nick da Twitch do Top Laner é obrigatório.")]
        [StringLength(100)]
        public required string TOP_TWITCH { get; set; }

        [Required(ErrorMessage = "O nick do Discord do Top Laner é obrigatório.")]
        [StringLength(100)]
        public required string TOP_DISCORD { get; set; }

        [Required(ErrorMessage = "O Jungler é obrigatório.")]
        public int JUNGLER { get; set; }

        [Required(ErrorMessage = "O rank do Jungler é obrigatório.")]
        [StringLength(45)]
        public required string JUNGLER_RANK { get; set; }

        [Required(ErrorMessage = "O nick do LoL do Jungler é obrigatório.")]
        [StringLength(100)]
        public required string JUNGLER_LOL { get; set; }

        [Required(ErrorMessage = "O nick da Twitch do Jungler é obrigatório.")]
        [StringLength(100)]
        public required string JUNGLER_TWITCH { get; set; }

        [Required(ErrorMessage = "O nick do Discord do Jungler é obrigatório.")]
        [StringLength(100)]
        public required string JUNGLER_DISCORD { get; set; }

        [Required(ErrorMessage = "O Mid Laner é obrigatório.")]
        public int MID { get; set; }

        [Required(ErrorMessage = "O rank do Mid Laner é obrigatório.")]
        [StringLength(45)]
        public required string MID_RANK { get; set; }

        [Required(ErrorMessage = "O nick do LoL do Mid Laner é obrigatório.")]
        [StringLength(100)]
        public required string MID_LOL { get; set; }

        [Required(ErrorMessage = "O nick da Twitch do Mid Laner é obrigatório.")]
        [StringLength(100)]
        public required string MID_TWITCH { get; set; }

        [Required(ErrorMessage = "O nick do Discord do Mid Laner é obrigatório.")]
        [StringLength(100)]
        public required string MID_DISCORD { get; set; }

        [Required(ErrorMessage = "O ADC é obrigatório.")]
        public int ADC { get; set; }

        [Required(ErrorMessage = "O rank do ADC é obrigatório.")]
        [StringLength(45)]
        public required string ADC_RANK { get; set; }

        [Required(ErrorMessage = "O nick do LoL do ADC é obrigatório.")]
        [StringLength(100)]
        public required string ADC_LOL { get; set; }

        [Required(ErrorMessage = "O nick da Twitch do ADC é obrigatório.")]
        [StringLength(100)]
        public required string ADC_TWITCH { get; set; }

        [Required(ErrorMessage = "O nick do Discord do ADC é obrigatório.")]
        [StringLength(100)]
        public required string ADC_DISCORD { get; set; }

        [Required(ErrorMessage = "O Support é obrigatório.")]
        public int SUPPORT { get; set; }

        [Required(ErrorMessage = "O rank do Support é obrigatório.")]
        [StringLength(45)]
        public required string SUPPORT_RANK { get; set; }

        [Required(ErrorMessage = "O nick do LoL do Support é obrigatório.")]
        [StringLength(100)]
        public required string SUPPORT_LOL { get; set; }

        [Required(ErrorMessage = "O nick da Twitch do Support é obrigatório.")]
        [StringLength(100)]
        public required string SUPPORT_TWITCH { get; set; }

        [Required(ErrorMessage = "O nick do Discord do Support é obrigatório.")]
        [StringLength(100)]
        public required string SUPPORT_DISCORD { get; set; }

        public int? SUPLENTE_1 { get; set; }

        public string? SUPLENTE_1_RANK { get; set; }
                     
        public string? SUPLENTE_1_ROLE { get; set; }
                     
        public string? SUPLENTE_1_LOL { get; set; }
                     
        public string? SUPLENTE_1_TWITCH { get; set; }
                     
        public string? SUPLENTE_1_DISCORD { get; set; }

        public int? SUPLENTE_2 { get; set; }

        public string? SUPLENTE_2_RANK { get; set; }

        public string? SUPLENTE_2_ROLE { get; set; }

        public string? SUPLENTE_2_LOL { get; set; }

        public string? SUPLENTE_2_TWITCH { get; set; }

        public string? SUPLENTE_2_DISCORD { get; set; }

        public int? SUPLENTE_3 { get; set; }

        public string? SUPLENTE_3_RANK { get; set; }

        public string? SUPLENTE_3_ROLE { get; set; }

        public string? SUPLENTE_3_LOL { get; set; }

        public string? SUPLENTE_3_TWITCH { get; set; }

        public string? SUPLENTE_3_DISCORD { get; set; }

        [Required(ErrorMessage = "A bracket é obrigatória.")]
        [StringLength(10)]
        public required string BRACKET { get; set; }

        [Required(ErrorMessage = "O round é obrigatório.")]
        public int ROUND { get; set; }

        [Required(ErrorMessage = "Necessário ID do Torneio")]
        public required int CUP_ID { get; set; }
    }
}