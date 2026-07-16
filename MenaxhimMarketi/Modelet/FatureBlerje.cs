using System;
using System.Collections.Generic;

namespace MenaxhimMarketi.Modelet
{
    public class FatureBlerje
    {
        public int Id { get; set; }

        public string NumriFatures { get; set; }

        public DateTime DataBlerjes { get; set; }

        public int FurnitorId { get; set; }

        public int PerdoruesId { get; set; }

        public decimal Totali { get; set; }

        public virtual Furnitor Furnitori { get; set; }

        public virtual Perdorues Perdoruesi { get; set; }

        public virtual ICollection<ArtikullFatureBlerje> Artikujt { get; set; }

        public FatureBlerje()
        {
            DataBlerjes = DateTime.Now;
            Artikujt = new HashSet<ArtikullFatureBlerje>();
        }
    }
}