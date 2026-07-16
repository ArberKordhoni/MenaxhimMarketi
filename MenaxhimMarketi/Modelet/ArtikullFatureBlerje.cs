namespace MenaxhimMarketi.Modelet
{
    public class ArtikullFatureBlerje
    {
        public int Id { get; set; }

        public int FatureBlerjeId { get; set; }

        public int ProduktId { get; set; }

        public int Sasia { get; set; }

        public decimal CmimiBlerjesNjesi { get; set; }

        public decimal Totali { get; set; }

        public virtual FatureBlerje FaturaBlerjes { get; set; }

        public virtual Produkt Produkti { get; set; }
    }
}