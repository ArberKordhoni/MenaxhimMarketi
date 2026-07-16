using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MenaxhimMarketi.Modelet
{
    public class Kategori
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(80)]
        public string Emri { get; set; }

        [MaxLength(250)]
        public string Pershkrimi { get; set; }

        public bool Aktiv { get; set; }

        public virtual ICollection<Produkt> Produktet { get; set; }

        public Kategori()
        {
            Aktiv = true;
            Produktet = new HashSet<Produkt>();
        }
    }
}