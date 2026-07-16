using System.Data.Entity;
using MenaxhimMarketi.Modelet;

namespace MenaxhimMarketi.TeDhenat
{
    public class MarketDbContext : DbContext
    {
        public MarketDbContext() : base("MarketDb")
        {
        }

        public DbSet<Perdorues> Perdoruesit { get; set; }

        public DbSet<Kategori> Kategorite { get; set; }

        public DbSet<Produkt> Produktet { get; set; }

        public DbSet<Klient> Klientet { get; set; }

        public DbSet<Furnitor> Furnitoret { get; set; }

        public DbSet<FatureBlerje> FaturatBlerjes { get; set; }

        public DbSet<ArtikullFatureBlerje> ArtikujtFaturaveTeBlerjes { get; set; }

        public DbSet<FatureShitje> FaturatShitjes { get; set; }

        public DbSet<ArtikullFatureShitje> ArtikujtFaturaveTeShitjes { get; set; }
    }
}