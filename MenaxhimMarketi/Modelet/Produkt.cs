using System;
using System.ComponentModel.DataAnnotations;

namespace MenaxhimMarketi.Modelet
{
    public class Produkt
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(120)]
        public string Emri { get; set; }

        [MaxLength(50)]
        public string Barkodi { get; set; }

        public int KategoriId { get; set; }

        public decimal CmimiBlerjes { get; set; }

        public decimal CmimiShitjes { get; set; }

        public int SasiaNeStok { get; set; }

        public int SasiaMinimale { get; set; }

        public bool Aktiv { get; set; }

        public DateTime DataKrijimit { get; set; }

        public virtual Kategori Kategoria { get; set; }

        public Produkt()
        {
            Aktiv = true;
            DataKrijimit = DateTime.Now;
            SasiaMinimale = 5;
        }
    }
}