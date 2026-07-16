using System;
using System.Linq;
using System.Windows.Forms;
using MenaxhimMarketi.Format;
using MenaxhimMarketi.Modelet;
using MenaxhimMarketi.TeDhenat;

namespace MenaxhimMarketi
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            InicializoDatabazen();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormaHyrjes());
        }

        private static void InicializoDatabazen()
        {
            using (var db = new MarketDbContext())
            {
                db.Database.Initialize(false);

                if (!db.Perdoruesit.Any(p => p.EmerPerdoruesi == "admin"))
                {
                    db.Perdoruesit.Add(new Perdorues
                    {
                        EmriPlote = "Administratori Kryesor",
                        EmerPerdoruesi = "admin",
                        Fjalekalimi = "1234",
                        Roli = RoliPerdoruesit.Administrator,
                        Aktiv = true
                    });
                }

                if (!db.Perdoruesit.Any(p => p.EmerPerdoruesi == "operator"))
                {
                    db.Perdoruesit.Add(new Perdorues
                    {
                        EmriPlote = "Operatori i Shitjeve",
                        EmerPerdoruesi = "operator",
                        Fjalekalimi = "1234",
                        Roli = RoliPerdoruesit.Operator,
                        Aktiv = true
                    });
                }

                if (!db.Kategorite.Any())
                {
                    db.Kategorite.Add(new Kategori
                    {
                        Emri = "Ushqimore",
                        Pershkrimi = "Produkte ushqimore për përdorim të përditshëm"
                    });

                    db.Kategorite.Add(new Kategori
                    {
                        Emri = "Pije",
                        Pershkrimi = "Pije freskuese, ujë dhe lëngje"
                    });

                    db.Kategorite.Add(new Kategori
                    {
                        Emri = "Higjienë",
                        Pershkrimi = "Produkte pastrimi dhe higjiene"
                    });
                }

                db.SaveChanges();
            }
        }
    }
}