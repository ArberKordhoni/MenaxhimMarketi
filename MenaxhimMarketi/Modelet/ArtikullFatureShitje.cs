namespace MenaxhimMarketi.Modelet
{
    public class ArtikullFatureShitje
    {
        public int Id { get; set; }

        public int FatureShitjeId { get; set; }

        public int ProduktId { get; set; }

        public int Sasia { get; set; }

        public decimal CmimiNjesi { get; set; }

        public decimal CmimiBlerjesNeMomentinEShitjes { get; set; }

        public decimal Totali { get; set; }

        public virtual FatureShitje FaturaShitjes { get; set; }

        public virtual Produkt Produkti { get; set; }
    }
}