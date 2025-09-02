using Torneio_dos_Gladiadores.DB;

namespace Torneio_dos_Gladiadores.Models
{
    public class HomeModel
    {
        public bool ActiveCup { get; set; }
        public int CUP_ID { get; set; }
        public string? CUP_ID_ROMANO { get; set; }
        public string? MVP { get; set; }
        public bool InscricoesOpen { get; set; }
        public bool OnlySubs { get; set; }
        public bool SideBar { get; set; }
        public string? CupName { get; set; }
        public List<Torneio_dos_Gladiadores.DB.Inscricoes>? Inscricoes { get; set; }
        public List<Torneio_dos_Gladiadores.DB.Equipas>? TeamsList { get; set; }
        public List<Team>? Teams { get; set; }
        public List<Torneio_dos_Gladiadores.DB.Bracket>? BracketLists { get; set; }
        public MVPMembers? MVPList { get; set; }
        public List<Torneios>? Torneios { get; set; }
        public List<Equipas>? Equipas { get; set; }
        public List<Bracket>? Brackets { get; set; }

        public class Inscricao
        {
            public int ID { get; set; }
            public required string RANK { get; set; }
            public required string MAIN_ROLE { get; set; }
            public required string SEC_ROLE { get; set; }
            public required string TWITCH { get; set; }
            public required string LOL { get; set; }
            public required string TAG { get; set; }
            public required string DISCORD { get; set; }
            public required DateTime DATE_REGISTERED { get; set; }
            public required bool DELETED { get; set; }
        }

        public class TeamBuilder
        {
            public required int TEAM { get; set; }
            public required string NAME { get; set; }
            public required string TAG { get; set; }
            public required int TOP { get; set; }
            public required int JUNGLER { get; set; }
            public required int MID { get; set; }
            public required int ADC { get; set; }
            public required int SUPPORT { get; set; }
            public int? SUPLENTE_1 { get; set; }
            public string? SUPLENTE_1_ROLE { get; set; }
            public int? SUPLENTE_2 { get; set; }
            public string? SUPLENTE_2_ROLE { get; set; }
            public int? SUPLENTE_3 { get; set; }
            public string? SUPLENTE_3_ROLE { get; set; }
        }

        public class Team
        {
            public required int TEAM { get; set; }
            public required string NAME { get; set; }
            public required string TAG { get; set; }
            public required int TOP { get; set; }
            public required string TOP_RANK { get; set; }
            public required string TOP_LOL { get; set; }
            public required string TOP_TWITCH { get; set; }
            public required string TOP_DISCORD { get; set; }
            public required int JUNGLER { get; set; }
            public required string JUNGLER_RANK { get; set; }
            public required string JUNGLER_LOL { get; set; }
            public required string JUNGLER_TWITCH { get; set; }
            public required string JUNGLER_DISCORD { get; set; }
            public required int MID { get; set; }
            public required string MID_RANK { get; set; }
            public required string MID_LOL { get; set; }
            public required string MID_TWITCH { get; set; }
            public required string MID_DISCORD { get; set; }
            public required int ADC { get; set; }
            public required string ADC_RANK { get; set; }
            public required string ADC_LOL { get; set; }
            public required string ADC_TWITCH { get; set; }
            public required string ADC_DISCORD { get; set; }
            public required int SUPPORT { get; set; }
            public required string SUPPORT_RANK { get; set; }
            public required string SUPPORT_LOL { get; set; }
            public required string SUPPORT_TWITCH { get; set; }
            public required string SUPPORT_DISCORD { get; set; }
            public required int SUPLENTE_1 { get; set; }
            public required string SUPLENTE_1_RANK { get; set; }
            public required string SUPLENTE_1_ROLE { get; set; }
            public required string SUPLENTE_1_LOL { get; set; }
            public required string SUPLENTE_1_TWITCH { get; set; }
            public required string SUPLENTE_1_DISCORD { get; set; }
            public required int SUPLENTE_2 { get; set; }
            public required string SUPLENTE_2_RANK { get; set; }
            public required string SUPLENTE_2_ROLE { get; set; }
            public required string SUPLENTE_2_LOL { get; set; }
            public required string SUPLENTE_2_TWITCH { get; set; }
            public required string SUPLENTE_2_DISCORD { get; set; }
            public required int SUPLENTE_3 { get; set; }
            public required string SUPLENTE_3_RANK { get; set; }
            public required string SUPLENTE_3_ROLE { get; set; }
            public required string SUPLENTE_3_LOL { get; set; }
            public required string SUPLENTE_3_TWITCH { get; set; }
            public required string SUPLENTE_3_DISCORD { get; set; }
        }

        public class SaveBracket
        {
            public int other { get; set; }
            public int team { get; set; }
            public required string loserPos { get; set; }
            public required string winnerPos { get; set; }
            public string? finalPos { get; set; }
        }

        public class StreamerData
        {
            public List<StreamerInfo> data { get; set; }
        }

        public class StreamerInfo
        {
            public string broadcaster_type { get; set; }
            public DateTime created_at { get; set; }
            public string description { get; set; }
            public string display_name { get; set; }
            public int id { get; set; }
            public string login { get; set; }
            public string offline_image_url { get; set; }
            public string profile_image_url { get; set; }
            public string type { get; set; }
            public int view_count { get; set; }
        }

        public class MVPMembers
        {
            public int id_top { get; set; }
            public required string name_top { get; set; }
            public int id_jungler { get; set; }
            public required string name_jungler { get; set; }
            public int id_mid { get; set; }
            public required string name_mid { get; set; }
            public int id_adc { get; set; }
            public required string name_adc { get; set; }
            public int id_supp { get; set; }
            public required string name_supp { get; set; }
            public int? id_sup_1 { get; set; }
            public string? name_sup_1 { get; set; }
            public int? id_sup_2 { get; set; }
            public string? name_sup_2 { get; set; }
            public int? id_sup_3 { get; set; }
            public string? name_sup_3 { get; set; }
        }

        public class WinnerTeam
        {
            public string TOP_NAME { get; set; }
            public string TOP_ROLE { get; set; }
            public string JUNGLER_NAME { get; set; }
            public string JUNGLER_ROLE { get; set; }
            public string MID_NAME { get; set; }
            public string MID_ROLE { get; set; }
            public string ADC_NAME { get; set; }
            public string ADC_ROLE { get; set; }
            public string SUPPORT_NAME { get; set; }
            public string SUPPORT_ROLE { get; set; }
        }
    }
}