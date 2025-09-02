using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Torneio_dos_Gladiadores.DB
{
    public class TorneioGladiadoresDB : DbContext
    {
        public TorneioGladiadoresDB(DbContextOptions<TorneioGladiadoresDB> options) : base(options) { }

        public DbSet<Torneios> Torneios { get; set; }
        public DbSet<Inscricoes> Inscricoes { get; set; }
        public DbSet<Equipas> Equipas { get; set; }
        public DbSet<Bracket> Bracket { get; set; }
        public DbSet<TwitchLogin> TwitchLogin { get; set; }
        public DbSet<Permissions> Permissions { get; set; }
        public DbSet<Logs> Logs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Torneios>(entity =>
            {
                entity.ToTable("torneios");

                entity.HasKey(e => e.ID);

                entity.Property(e => e.ID)
                      .HasColumnName("ID")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.NAME)
                      .HasColumnName("NAME")
                      .HasColumnType("VARCHAR(500)")
                      .IsRequired();

                entity.Property(e => e.START_DATE)
                      .HasColumnName("START_DATE")
                      .HasColumnType("DATETIME")
                      .IsRequired();

                entity.Property(e => e.END_DATE)
                      .HasColumnName("END_DATE")
                      .HasColumnType("DATETIME");

                entity.Property(e => e.ACTIVE)
                      .HasColumnName("ACTIVE")
                      .HasColumnType("BIT(1)")
                      .IsRequired();

                entity.Property(e => e.WINNER)
                      .HasColumnName("WINNER")
                      .HasColumnType("INT");

                entity.Property(e => e.MVP)
                      .HasColumnName("MVP")
                      .HasColumnType("INT");

                entity.Property(e => e.INSCRICOES)
                      .HasColumnName("INSCRICOES")
                      .HasColumnType("BIT(1)")
                      .IsRequired();

                entity.Property(e => e.ONLY_SUBS)
                      .HasColumnName("ONLY_SUBS")
                      .HasColumnType("BIT(1)")
                      .IsRequired();

                entity.Property(e => e.VIDEO)
                      .HasColumnName("VIDEO")
                      .HasColumnType("VARCHAR(300)");
            });

            modelBuilder.Entity<Inscricoes>(entity =>
            {
                entity.ToTable("inscricoes");

                entity.HasKey(e => e.ID);

                entity.Property(e => e.ID)
                      .HasColumnName("ID")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.RANK)
                      .HasColumnName("RANK")
                      .HasColumnType("varchar(45)")
                      .IsRequired();

                entity.Property(e => e.MAIN_LANE)
                      .HasColumnName("MAIN_LANE")
                      .HasColumnType("varchar(45)")
                      .IsRequired();

                entity.Property(e => e.SEC_LANE)
                      .HasColumnName("SEC_LANE")
                      .HasColumnType("varchar(45)")
                      .IsRequired();

                entity.Property(e => e.TWITCH)
                      .HasColumnName("TWITCH")
                      .HasColumnType("varchar(100)")
                      .IsRequired();

                entity.Property(e => e.LOL)
                      .HasColumnName("LOL")
                      .HasColumnType("varchar(100)")
                      .IsRequired();

                entity.Property(e => e.TAG)
                      .HasColumnName("TAG")
                      .HasColumnType("varchar(5)")
                      .IsRequired();

                entity.Property(e => e.DISCORD)
                      .HasColumnName("DISCORD")
                      .HasColumnType("varchar(100)")
                      .IsRequired();

                entity.Property(e => e.IS_SUB)
                      .HasColumnName("IS_SUB")
                      .HasColumnType("BIT(1)")
                      .IsRequired();

                entity.Property(e => e.DATE_REGISTERED)
                      .HasColumnName("DATE_REGISTERED")
                      .HasColumnType("DATETIME")
                      .IsRequired();

                entity.Property(e => e.TEAM_ID)
                      .HasColumnName("TEAM_ID")
                      .HasColumnType("INT");

                entity.Property(e => e.CUP_ID)
                      .HasColumnName("CUP_ID")
                      .HasColumnType("INT")
                      .IsRequired();

                entity.Property(e => e.DELETED)
                      .HasColumnName("DELETED")
                      .HasColumnType("BIT(1)")
                      .IsRequired();
            });

            modelBuilder.Entity<Equipas>(entity =>
            {
                entity.ToTable("equipas");

                entity.HasKey(e => e.IID);

                entity.Property(e => e.IID)
                      .HasColumnName("IID")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.ID)
                      .HasColumnName("ID")
                      .HasColumnType("INT")
                      .IsRequired();

                entity.Property(e => e.NAME)
                      .HasColumnName("NAME")
                      .HasColumnType("varchar(300)");

                entity.Property(e => e.TAG)
                      .HasColumnName("TAG")
                      .HasColumnType("varchar(5)");

                entity.Property(e => e.TOP)
                      .HasColumnName("TOP")
                      .HasColumnType("INT")
                      .IsRequired();

                entity.Property(e => e.TOP_RANK)
                      .HasColumnName("TOP_RANK")
                      .HasColumnType("varchar(45)")
                      .IsRequired();

                entity.Property(e => e.TOP_LOL)
                      .HasColumnName("TOP_LOL")
                      .HasColumnType("varchar(100)")
                      .IsRequired();

                entity.Property(e => e.TOP_TWITCH)
                      .HasColumnName("TOP_TWITCH")
                      .HasColumnType("varchar(100)")
                      .IsRequired();

                entity.Property(e => e.TOP_DISCORD)
                      .HasColumnName("TOP_DISCORD")
                      .HasColumnType("varchar(100)")
                      .IsRequired();

                entity.Property(e => e.JUNGLER)
                      .HasColumnName("JUNGLER")
                      .HasColumnType("INT")
                      .IsRequired();

                entity.Property(e => e.JUNGLER_RANK)
                      .HasColumnName("JUNGLER_RANK")
                      .HasColumnType("varchar(45)")
                      .IsRequired();

                entity.Property(e => e.JUNGLER_LOL)
                      .HasColumnName("JUNGLER_LOL")
                      .HasColumnType("varchar(100)")
                      .IsRequired();

                entity.Property(e => e.JUNGLER_TWITCH)
                      .HasColumnName("JUNGLER_TWITCH")
                      .HasColumnType("varchar(100)")
                      .IsRequired();

                entity.Property(e => e.JUNGLER_DISCORD)
                      .HasColumnName("JUNGLER_DISCORD")
                      .HasColumnType("varchar(100)")
                      .IsRequired();

                entity.Property(e => e.MID)
                      .HasColumnName("MID")
                      .HasColumnType("INT")
                      .IsRequired();

                entity.Property(e => e.MID_RANK)
                      .HasColumnName("MID_RANK")
                      .HasColumnType("varchar(45)")
                      .IsRequired();

                entity.Property(e => e.MID_LOL)
                      .HasColumnName("MID_LOL")
                      .HasColumnType("varchar(100)")
                      .IsRequired();

                entity.Property(e => e.MID_TWITCH)
                      .HasColumnName("MID_TWITCH")
                      .HasColumnType("varchar(100)")
                      .IsRequired();

                entity.Property(e => e.MID_DISCORD)
                      .HasColumnName("MID_DISCORD")
                      .HasColumnType("varchar(100)")
                      .IsRequired();

                entity.Property(e => e.ADC)
                      .HasColumnName("ADC")
                      .HasColumnType("INT")
                      .IsRequired();

                entity.Property(e => e.ADC_RANK)
                      .HasColumnName("ADC_RANK")
                      .HasColumnType("varchar(45)")
                      .IsRequired();

                entity.Property(e => e.ADC_LOL)
                      .HasColumnName("ADC_LOL")
                      .HasColumnType("varchar(100)")
                      .IsRequired();

                entity.Property(e => e.ADC_TWITCH)
                      .HasColumnName("ADC_TWITCH")
                      .HasColumnType("varchar(100)")
                      .IsRequired();

                entity.Property(e => e.ADC_DISCORD)
                      .HasColumnName("ADC_DISCORD")
                      .HasColumnType("varchar(100)")
                      .IsRequired();

                entity.Property(e => e.SUPPORT)
                      .HasColumnName("SUPPORT")
                      .HasColumnType("INT")
                      .IsRequired();

                entity.Property(e => e.SUPPORT_RANK)
                      .HasColumnName("SUPPORT_RANK")
                      .HasColumnType("varchar(45)")
                      .IsRequired();

                entity.Property(e => e.SUPPORT_LOL)
                      .HasColumnName("SUPPORT_LOL")
                      .HasColumnType("varchar(100)")
                      .IsRequired();

                entity.Property(e => e.SUPPORT_TWITCH)
                      .HasColumnName("SUPPORT_TWITCH")
                      .HasColumnType("varchar(100)")
                      .IsRequired();

                entity.Property(e => e.SUPPORT_DISCORD)
                      .HasColumnName("SUPPORT_DISCORD")
                      .HasColumnType("varchar(100)")
                      .IsRequired();

                entity.Property(e => e.SUPLENTE_1)
                      .HasColumnName("SUPLENTE_1")
                      .HasColumnType("INT");

                entity.Property(e => e.SUPLENTE_1_RANK)
                      .HasColumnName("SUPLENTE_1_RANK")
                      .HasColumnType("varchar(45)");

                entity.Property(e => e.SUPLENTE_1_ROLE)
                      .HasColumnName("SUPLENTE_1_ROLE")
                      .HasColumnType("varchar(45)");

                entity.Property(e => e.SUPLENTE_1_LOL)
                      .HasColumnName("SUPLENTE_1_LOL")
                      .HasColumnType("varchar(100)");

                entity.Property(e => e.SUPLENTE_1_TWITCH)
                      .HasColumnName("SUPLENTE_1_TWITCH")
                      .HasColumnType("varchar(100)");

                entity.Property(e => e.SUPLENTE_1_DISCORD)
                      .HasColumnName("SUPLENTE_1_DISCORD")
                      .HasColumnType("varchar(100)");

                entity.Property(e => e.SUPLENTE_2)
                      .HasColumnName("SUPLENTE_2")
                      .HasColumnType("INT");

                entity.Property(e => e.SUPLENTE_2_RANK)
                      .HasColumnName("SUPLENTE_2_RANK")
                      .HasColumnType("varchar(45)");

                entity.Property(e => e.SUPLENTE_2_ROLE)
                      .HasColumnName("SUPLENTE_2_ROLE")
                      .HasColumnType("varchar(45)");

                entity.Property(e => e.SUPLENTE_2_LOL)
                      .HasColumnName("SUPLENTE_2_LOL")
                      .HasColumnType("varchar(100)");

                entity.Property(e => e.SUPLENTE_2_TWITCH)
                      .HasColumnName("SUPLENTE_2_TWITCH")
                      .HasColumnType("varchar(100)");

                entity.Property(e => e.SUPLENTE_2_DISCORD)
                      .HasColumnName("SUPLENTE_2_DISCORD")
                      .HasColumnType("varchar(100)");

                entity.Property(e => e.SUPLENTE_3)
                      .HasColumnName("SUPLENTE_3")
                      .HasColumnType("INT");

                entity.Property(e => e.SUPLENTE_3_RANK)
                      .HasColumnName("SUPLENTE_3_RANK")
                      .HasColumnType("varchar(45)");

                entity.Property(e => e.SUPLENTE_3_ROLE)
                      .HasColumnName("SUPLENTE_3_ROLE")
                      .HasColumnType("varchar(45)");

                entity.Property(e => e.SUPLENTE_3_LOL)
                      .HasColumnName("SUPLENTE_3_LOL")
                      .HasColumnType("varchar(100)");

                entity.Property(e => e.SUPLENTE_3_TWITCH)
                      .HasColumnName("SUPLENTE_3_TWITCH")
                      .HasColumnType("varchar(100)");

                entity.Property(e => e.SUPLENTE_3_DISCORD)
                      .HasColumnName("SUPLENTE_3_DISCORD")
                      .HasColumnType("varchar(100)");

                entity.Property(e => e.BRACKET)
                      .HasColumnName("BRACKET")
                      .HasColumnType("varchar(10)")
                      .IsRequired();

                entity.Property(e => e.ROUND)
                      .HasColumnName("ROUND")
                      .HasColumnType("INT")
                      .IsRequired();

                entity.Property(e => e.CUP_ID)
                      .HasColumnName("CUP_ID")
                      .HasColumnType("INT")
                      .IsRequired();
            });

            modelBuilder.Entity<Bracket>(entity =>
            {
                entity.ToTable("brackets");

                entity.HasKey(e => e.ID);

                entity.Property(e => e.ID)
                      .HasColumnName("ID")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.ID_CUP)
                      .HasColumnName("ID_CUP")
                      .HasColumnType("INT")
                      .IsRequired();

                entity.Property(e => e.TEAM)
                      .HasColumnName("TEAM")
                      .HasColumnType("varchar(100)")
                      .IsRequired();

                entity.Property(e => e.TEAM_TAG)
                      .HasColumnName("TEAM_TAG")
                      .HasColumnType("varchar(10)")
                      .IsRequired();

                entity.Property(e => e.TEAM_ID)
                      .HasColumnName("TEAM_ID")
                      .HasColumnType("INT")
                      .IsRequired();

                entity.Property(e => e.POSITION)
                      .HasColumnName("POSITION")
                      .HasColumnType("varchar(5)")
                      .IsRequired();
            });

            modelBuilder.Entity<TwitchLogin>(entity =>
            {
                entity.ToTable("twitch_login");

                entity.HasKey(e => e.ID);

                entity.Property(e => e.ID)
                      .HasColumnName("ID")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.TWITCH_ID)
                      .HasColumnName("TWITCH_ID")
                      .HasColumnType("varchar(50)")
                      .IsRequired();

                entity.Property(e => e.NAME)
                      .HasColumnName("NAME")
                      .HasColumnType("varchar(300)")
                      .IsRequired();

                entity.Property(e => e.EMAIL)
                      .HasColumnName("EMAIL")
                      .HasColumnType("varchar(500)")
                      .IsRequired();

                entity.Property(e => e.LOGIN)
                      .HasColumnName("LOGIN")
                      .HasColumnType("DATETIME")
                      .IsRequired();

                entity.Property(e => e.LOGOUT)
                      .HasColumnName("LOGOUT")
                      .HasColumnType("DATETIME");

                entity.Property(e => e.IS_SUB)
                      .HasColumnName("IS_SUB")
                      .HasColumnType("BIT(1)")
                      .IsRequired();
            });

            modelBuilder.Entity<Permissions>(entity =>
            {
                entity.ToTable("permissions");

                entity.HasKey(e => e.ID);

                entity.Property(e => e.ID)
                      .HasColumnName("ID")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.USERNAME)
                      .HasColumnName("USERNAME")
                      .HasColumnType("varchar(45)")
                      .IsRequired();

                entity.Property(e => e.TWITCH_ID)
                      .HasColumnName("TWITCH_ID")
                      .HasColumnType("varchar(50)")
                      .IsRequired();

                entity.Property(e => e.PASSWORD)
                      .HasColumnName("PASSWORD")
                      .HasColumnType("varchar(45)");

                entity.Property(e => e.EMAIL)
                      .HasColumnName("EMAIL")
                      .HasColumnType("varchar(500)");

                entity.Property(e => e.ROLE)
                      .HasColumnName("ROLE")
                      .HasColumnType("varchar(45)")
                      .IsRequired();

                entity.Property(e => e.TOKEN)
                      .HasColumnName("TOKEN")
                      .HasColumnType("varchar(100)");

                entity.Property(e => e.RENEW_TOKEN)
                      .HasColumnName("RENEW_TOKEN")
                      .HasColumnType("varchar(100)");
            });

            modelBuilder.Entity<Logs>(entity =>
            {
                entity.ToTable("logs");

                entity.HasKey(e => e.ID);

                entity.Property(e => e.ID)
                      .HasColumnName("ID")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.USER)
                      .HasColumnName("USER")
                      .HasColumnType("INT")
                      .IsRequired();

                entity.Property(e => e.ACTION)
                      .HasColumnName("ACTION")
                      .HasColumnType("MEDIUMTEXT")
                      .IsRequired();

                entity.Property(e => e.DATE)
                      .HasColumnName("DATE")
                      .HasColumnType("DATETIME")
                      .IsRequired();
            });
        }
    }
}