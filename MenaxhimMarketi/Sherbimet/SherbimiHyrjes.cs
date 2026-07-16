using System.Linq;
using MenaxhimMarketi.Modelet;
using MenaxhimMarketi.TeDhenat;

namespace MenaxhimMarketi.Sherbimet
{
    public class SherbimiHyrjes
    {
        public Perdorues HyrNeSistem(string emerPerdoruesi, string fjalekalimi)
        {
            using (var db = new MarketDbContext())
            {
                var perdoruesi = db.Perdoruesit
                    .FirstOrDefault(p =>
                        p.EmerPerdoruesi == emerPerdoruesi &&
                        p.Fjalekalimi == fjalekalimi &&
                        p.Aktiv == true);

                return perdoruesi;
            }
        }
    }
}