using System.ComponentModel.DataAnnotations;

namespace Torneio_dos_Gladiadores.Models
{
    public class AccountModel
    {


        public class AccountLogin
        {
            [Required]
            [StringLength(45)]
            public required string Username { get; set; }

            [StringLength(500)]
            public string? Email { get; set; }

            [StringLength(45)]
            public string? Password { get; set; }

            [Required]
            [StringLength(50)]
            public required string Twitch { get; set; }

            [StringLength(100)]
            public string? Token { get; set; }
        }
    }
}