using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MenaxhimMarketi.TeDhenat;
using MenaxhimMarketi.Modelet;
using System.Windows.Forms;


namespace MenaxhimMarketi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using (var db = new MarketDbContext())
            {
                if (!db.Perdoruesit.Any())
                {
                    var admin = new Perdorues
                    {
                        EmriPlote = "Administratori Kryesor",
                        EmerPerdoruesi = "admin",
                        Fjalekalimi = "1234",
                        Roli = RoliPerdoruesit.Administrator,
                        Aktiv = true
                    };

                    db.Perdoruesit.Add(admin);
                    db.SaveChanges();

                    MessageBox.Show("Databaza u krijua dhe administratori u shtua me sukses.");
                }
                else
                {
                    MessageBox.Show("Lidhja me databazën funksionon.");
                }
            }
        }
    }
}
