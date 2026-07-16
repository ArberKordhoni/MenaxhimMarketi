using System;
using System.Collections.Generic;

namespace MenaxhimMarketi.Modelet
{
    public class FatureShitje
    {
        public int Id { get; set; }

        public string NumriFatures { get; set; }

        public DateTime DataShitjes { get; set; }

        public int OperatorId { get; set; }

        public int? KlientId { get; set; }

        public decimal Nentotali { get; set; }

        public decimal Zbritja { get; set; }

        public decimal Totali { get; set; }

        public string MenyraPageses { get; set; }

        public virtual Perdorues Operatori { get; set; }

        public virtual Klient Klienti { get; set; }

        public virtual ICollection<ArtikullFatureShitje> Artikujt { get; set; }

        public FatureShitje()
        {
            DataShitjes = DateTime.Now;
            Artikujt = new HashSet<ArtikullFatureShitje>();
        }
    }
}