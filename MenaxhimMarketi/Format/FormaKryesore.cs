using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MenaxhimMarketi.Modelet;
using MenaxhimMarketi.Sherbimet;
using MenaxhimMarketi.TeDhenat;

namespace MenaxhimMarketi.Format
{
    public class FormaKryesore : Form
    {
        private Panel menuMajtas;
        private Panel panelPermbajtja;
        private Panel panelLart;
        private Panel panelQendror;
        private Label lblTitulli;
        private Label lblInfoPerdoruesi;

        public FormaKryesore()
        {
            NdertoFormen();
            NdertoMenu();
        }

        private void NdertoFormen()
        {
            this.Text = "Aplikacion për Menaxhimin e Marketit";
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.MinimumSize = new Size(1100, 650);

            menuMajtas = new Panel();
            menuMajtas.Left = 0;
            menuMajtas.Top = 0;
            menuMajtas.Width = 250;
            menuMajtas.Height = this.ClientSize.Height;
            menuMajtas.BackColor = Color.FromArgb(35, 47, 62);
            menuMajtas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            this.Controls.Add(menuMajtas);

            panelPermbajtja = new Panel();
            panelPermbajtja.Left = 250;
            panelPermbajtja.Top = 0;
            panelPermbajtja.Width = this.ClientSize.Width - 250;
            panelPermbajtja.Height = this.ClientSize.Height;
            panelPermbajtja.BackColor = Color.White;
            panelPermbajtja.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(panelPermbajtja);

            panelLart = new Panel();
            panelLart.Left = 0;
            panelLart.Top = 0;
            panelLart.Width = panelPermbajtja.Width;
            panelLart.Height = 75;
            panelLart.BackColor = Color.White;
            panelLart.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelPermbajtja.Controls.Add(panelLart);

            lblTitulli = new Label();
            lblTitulli.Text = "Paneli kryesor";
            lblTitulli.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitulli.ForeColor = Color.FromArgb(35, 47, 62);
            lblTitulli.AutoSize = true;
            lblTitulli.Left = 30;
            lblTitulli.Top = 18;
            panelLart.Controls.Add(lblTitulli);

            lblInfoPerdoruesi = new Label();
            lblInfoPerdoruesi.Text = "";
            lblInfoPerdoruesi.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblInfoPerdoruesi.ForeColor = Color.FromArgb(80, 80, 80);
            lblInfoPerdoruesi.AutoSize = false;
            lblInfoPerdoruesi.Dock = DockStyle.Right;
            lblInfoPerdoruesi.Width = 420;
            lblInfoPerdoruesi.TextAlign = ContentAlignment.MiddleRight;
            lblInfoPerdoruesi.Padding = new Padding(0, 0, 30, 0);
            panelLart.Controls.Add(lblInfoPerdoruesi);

            panelQendror = new Panel();
            panelQendror.Left = 0;
            panelQendror.Top = 75;
            panelQendror.Width = panelPermbajtja.Width;
            panelQendror.Height = panelPermbajtja.Height - 75;
            panelQendror.BackColor = Color.FromArgb(245, 247, 250);
            panelQendror.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelPermbajtja.Controls.Add(panelQendror);

            this.Resize += FormaKryesore_Resize;

            ShfaqPanelinKryesor();

            if (Sesioni.PerdoruesiAktual != null)
            {
                lblInfoPerdoruesi.Text =
                    "Përdoruesi: " + Sesioni.PerdoruesiAktual.EmriPlote +
                    Environment.NewLine +
                    "Roli: " + Sesioni.PerdoruesiAktual.Roli.ToString();
            }
        }

        private void FormaKryesore_Resize(object sender, EventArgs e)
        {
            if (menuMajtas == null || panelPermbajtja == null || panelLart == null || panelQendror == null)
                return;

            menuMajtas.Left = 0;
            menuMajtas.Top = 0;
            menuMajtas.Width = 250;
            menuMajtas.Height = this.ClientSize.Height;

            panelPermbajtja.Left = 250;
            panelPermbajtja.Top = 0;
            panelPermbajtja.Width = this.ClientSize.Width - 250;
            panelPermbajtja.Height = this.ClientSize.Height;

            panelLart.Left = 0;
            panelLart.Top = 0;
            panelLart.Width = panelPermbajtja.Width;
            panelLart.Height = 75;

            panelQendror.Left = 0;
            panelQendror.Top = 75;
            panelQendror.Width = panelPermbajtja.Width;
            panelQendror.Height = panelPermbajtja.Height - 75;
        }

        private void NdertoMenu()
        {
            menuMajtas.Controls.Clear();

            Label lblLogo = new Label();
            lblLogo.Text = "MARKET";
            lblLogo.ForeColor = Color.White;
            lblLogo.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblLogo.AutoSize = false;
            lblLogo.Height = 80;
            lblLogo.Dock = DockStyle.Top;
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            menuMajtas.Controls.Add(lblLogo);

            ShtoButonMenuje("Paneli Kryesor", ShfaqPanelinKryesor);

            if (Sesioni.PerdoruesiAktual.Roli == RoliPerdoruesit.Administrator)
            {
                ShtoButonMenuje("Produktet", HapProduktet);
                ShtoButonMenuje("Kategoritë", HapKategorite);
                ShtoButonMenuje("Furnitorët", HapFurnitoret);
                ShtoButonMenuje("Klientët", HapKlientet);
                ShtoButonMenuje("Faturë Shitje", HapFatureShitje);
                ShtoButonMenuje("Faturë Blerje", HapFatureBlerje);
                ShtoButonMenuje("Raportet", HapRaportet);
                ShtoButonMenuje("Përdoruesit", HapPerdoruesit);
            }
            else
            {
                ShtoButonMenuje("Klientët", HapKlientet);
                ShtoButonMenuje("Faturë Shitje", HapFatureShitje);
                ShtoButonMenuje("Raportet e Mia", HapRaportet);
            }

            ShtoButonMenuje("Dil nga sistemi", DilNgaSistemi);
        }

        private void ShtoButonMenuje(string tekst, Action veprimi)
        {
            Button btn = new Button();
            btn.Text = tekst;
            btn.Dock = DockStyle.Top;
            btn.Height = 48;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.FromArgb(35, 47, 62);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(20, 0, 0, 0);
            btn.Cursor = Cursors.Hand;

            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(52, 73, 94);
            };

            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(35, 47, 62);
            };

            btn.Click += (s, e) =>
            {
                veprimi();
            };

            menuMajtas.Controls.Add(btn);
            btn.BringToFront();
        }

        private void PastroPanelin()
        {
            panelQendror.Controls.Clear();
        }

        private void ShfaqPanelinKryesor()
        {
            if (panelQendror == null)
                return;

            PastroPanelin();
            lblTitulli.Text = "Paneli kryesor";

            decimal shitjetSot = 0;
            decimal shitjetMuaj = 0;
            decimal blerjetMuaj = 0;
            decimal fitimiMuaj = 0;
            int nrProdukte = 0;
            int nrKliente = 0;
            int nrStokUlet = 0;

            DateTime sot = DateTime.Now.Date;
            DateTime neser = sot.AddDays(1);

            DateTime fillimiMuajit = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime fillimiMuajitTjeter = fillimiMuajit.AddMonths(1);

            using (var db = new MarketDbContext())
            {
                shitjetSot = db.FaturatShitjes
                    .Where(f => f.DataShitjes >= sot && f.DataShitjes < neser)
                    .Select(f => (decimal?)f.Totali)
                    .Sum() ?? 0;

                shitjetMuaj = db.FaturatShitjes
                    .Where(f => f.DataShitjes >= fillimiMuajit && f.DataShitjes < fillimiMuajitTjeter)
                    .Select(f => (decimal?)f.Totali)
                    .Sum() ?? 0;

                blerjetMuaj = db.FaturatBlerjes
                    .Where(f => f.DataBlerjes >= fillimiMuajit && f.DataBlerjes < fillimiMuajitTjeter)
                    .Select(f => (decimal?)f.Totali)
                    .Sum() ?? 0;

                fitimiMuaj = shitjetMuaj - blerjetMuaj;

                nrProdukte = db.Produktet.Count(p => p.Aktiv == true);

                nrKliente = db.Klientet.Count(k => k.Aktiv == true);

                nrStokUlet = db.Produktet.Count(p =>
                    p.Aktiv == true &&
                    p.SasiaNeStok <= p.SasiaMinimale);
            }

            Label lblMireseardhje = new Label();
            lblMireseardhje.Text = "Mirë se erdhët në sistemin e menaxhimit të marketit";
            lblMireseardhje.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblMireseardhje.ForeColor = Color.FromArgb(35, 47, 62);
            lblMireseardhje.AutoSize = true;
            lblMireseardhje.Left = 40;
            lblMireseardhje.Top = 35;
            panelQendror.Controls.Add(lblMireseardhje);

            Label lblPershkrim = new Label();
            lblPershkrim.Text = "Përmbledhje e aktivitetit të marketit bazuar në të dhënat reale të regjistruara në sistem.";
            lblPershkrim.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            lblPershkrim.ForeColor = Color.Gray;
            lblPershkrim.AutoSize = true;
            lblPershkrim.Left = 42;
            lblPershkrim.Top = 85;
            panelQendror.Controls.Add(lblPershkrim);

            ShtoKarteInformuese("Shitjet e ditës", shitjetSot.ToString("0.00") + " Lekë", 40, 140);
            ShtoKarteInformuese("Blerjet e muajit", blerjetMuaj.ToString("0.00") + " Lekë", 300, 140);
            ShtoKarteInformuese("Fitimi i muajit", fitimiMuaj.ToString("0.00") + " Lekë", 560, 140);

            ShtoKarteInformuese("Produktet", nrProdukte.ToString(), 40, 290);
            ShtoKarteInformuese("Klientët", nrKliente.ToString(), 300, 290);
            ShtoKarteInformuese("Stok i ulët", nrStokUlet + " produkte", 560, 290);

            ShtoListeStokuTeUlet(830, 140);
            ShtoShitjetEFundit(40, 455);
        }

        private void ShtoKarteInformuese(string titulli, string vlera, int x, int y)
        {
            Panel karta = new Panel();
            karta.Left = x;
            karta.Top = y;
            karta.Width = 230;
            karta.Height = 120;
            karta.BackColor = Color.White;
            karta.BorderStyle = BorderStyle.FixedSingle;
            panelQendror.Controls.Add(karta);

            Label lblTitullKarte = new Label();
            lblTitullKarte.Text = titulli;
            lblTitullKarte.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            lblTitullKarte.ForeColor = Color.FromArgb(90, 90, 90);
            lblTitullKarte.AutoSize = true;
            lblTitullKarte.Left = 20;
            lblTitullKarte.Top = 20;
            karta.Controls.Add(lblTitullKarte);

            Label lblVlera = new Label();
            lblVlera.Text = vlera;
            lblVlera.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblVlera.ForeColor = Color.FromArgb(35, 47, 62);
            lblVlera.AutoSize = false;
            lblVlera.Left = 20;
            lblVlera.Top = 55;
            lblVlera.Width = 190;
            lblVlera.Height = 45;
            karta.Controls.Add(lblVlera);
        }

        private void ShtoListeStokuTeUlet(int x, int y)
        {
            Panel panel = new Panel();
            panel.Left = x;
            panel.Top = y;
            panel.Width = 360;
            panel.Height = 270;
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.FixedSingle;
            panelQendror.Controls.Add(panel);

            Label lblTitull = new Label();
            lblTitull.Text = "Produktet me stok të ulët";
            lblTitull.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitull.ForeColor = Color.FromArgb(35, 47, 62);
            lblTitull.Left = 20;
            lblTitull.Top = 15;
            lblTitull.AutoSize = true;
            panel.Controls.Add(lblTitull);

            DataGridView tabela = new DataGridView();
            tabela.Left = 20;
            tabela.Top = 55;
            tabela.Width = 320;
            tabela.Height = 190;
            tabela.BackgroundColor = Color.White;
            tabela.BorderStyle = BorderStyle.None;
            tabela.AllowUserToAddRows = false;
            tabela.AllowUserToDeleteRows = false;
            tabela.ReadOnly = true;
            tabela.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabela.MultiSelect = false;
            tabela.AutoGenerateColumns = true;
            tabela.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabela.RowHeadersVisible = false;
            panel.Controls.Add(tabela);

            using (var db = new MarketDbContext())
            {
                var produktet = db.Produktet
                    .Where(p => p.Aktiv == true && p.SasiaNeStok <= p.SasiaMinimale)
                    .OrderBy(p => p.SasiaNeStok)
                    .Take(5)
                    .ToList()
                    .Select(p => new
                    {
                        Produkti = p.Emri,
                        Stoku = p.SasiaNeStok,
                        Minimumi = p.SasiaMinimale
                    })
                    .ToList();

                tabela.DataSource = produktet;
            }
        }

        private void ShtoShitjetEFundit(int x, int y)
        {
            Panel panel = new Panel();
            panel.Left = x;
            panel.Top = y;
            panel.Width = panelQendror.Width - 80;
            panel.Height = 260;
            panel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.FixedSingle;
            panelQendror.Controls.Add(panel);

            Label lblTitull = new Label();
            lblTitull.Text = "Shitjet e fundit";
            lblTitull.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitull.ForeColor = Color.FromArgb(35, 47, 62);
            lblTitull.Left = 20;
            lblTitull.Top = 15;
            lblTitull.AutoSize = true;
            panel.Controls.Add(lblTitull);

            DataGridView tabela = new DataGridView();
            tabela.Left = 20;
            tabela.Top = 55;
            tabela.Width = panel.Width - 40;
            tabela.Height = 180;
            tabela.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tabela.BackgroundColor = Color.White;
            tabela.BorderStyle = BorderStyle.None;
            tabela.AllowUserToAddRows = false;
            tabela.AllowUserToDeleteRows = false;
            tabela.ReadOnly = true;
            tabela.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabela.MultiSelect = false;
            tabela.AutoGenerateColumns = true;
            tabela.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            tabela.ScrollBars = ScrollBars.Both;
            tabela.RowHeadersVisible = false;
            panel.Controls.Add(tabela);

            using (var db = new MarketDbContext())
            {
                var faturat = db.FaturatShitjes
                    .OrderByDescending(f => f.DataShitjes)
                    .Take(8)
                    .ToList();

                var klientet = db.Klientet
                    .ToList()
                    .ToDictionary(k => k.Id, k => k.EmriPlote);

                var perdoruesit = db.Perdoruesit
                    .ToList()
                    .ToDictionary(p => p.Id, p => p.EmriPlote);

                var lista = faturat
                    .Select(f => new
                    {
                        Fatura = f.NumriFatures,
                        Data = f.DataShitjes.ToString("dd/MM/yyyy HH:mm"),

                        Klienti = f.KlientId.HasValue && klientet.ContainsKey(f.KlientId.Value)
                            ? klientet[f.KlientId.Value]
                            : "Klient i përgjithshëm",

                        Operatori = perdoruesit.ContainsKey(f.OperatorId)
                            ? perdoruesit[f.OperatorId]
                            : "Operator i panjohur",

                        Totali = f.Totali,
                        Pagesa = f.MenyraPageses
                    })
                    .ToList();

                tabela.DataSource = lista;
            }

            if (tabela.Columns.Contains("Fatura"))
            {
                tabela.Columns["Fatura"].HeaderText = "Fatura";
                tabela.Columns["Fatura"].Width = 170;
            }

            if (tabela.Columns.Contains("Data"))
            {
                tabela.Columns["Data"].HeaderText = "Data";
                tabela.Columns["Data"].Width = 150;
            }

            if (tabela.Columns.Contains("Klienti"))
            {
                tabela.Columns["Klienti"].HeaderText = "Klienti";
                tabela.Columns["Klienti"].Width = 230;
            }

            if (tabela.Columns.Contains("Operatori"))
            {
                tabela.Columns["Operatori"].HeaderText = "Operatori";
                tabela.Columns["Operatori"].Width = 230;
            }

            if (tabela.Columns.Contains("Totali"))
            {
                tabela.Columns["Totali"].HeaderText = "Totali";
                tabela.Columns["Totali"].Width = 130;
                tabela.Columns["Totali"].DefaultCellStyle.Format = "0.00";
                tabela.Columns["Totali"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (tabela.Columns.Contains("Pagesa"))
            {
                tabela.Columns["Pagesa"].HeaderText = "Mënyra e pagesës";
                tabela.Columns["Pagesa"].Width = 180;
            }
        }

        private void HapProduktet()
        {
            PastroPanelin();

            lblTitulli.Text = "Produktet";

            FormaProdukteve formaProdukteve = new FormaProdukteve();
            formaProdukteve.Dock = DockStyle.Fill;

            panelQendror.Controls.Add(formaProdukteve);
        }

        private void HapKategorite()
        {
            PastroPanelin();

            lblTitulli.Text = "Kategoritë";

            FormaKategorive formaKategorive = new FormaKategorive();
            formaKategorive.Dock = DockStyle.Fill;

            panelQendror.Controls.Add(formaKategorive);
        }

        private void HapFurnitoret()
        {
            PastroPanelin();

            lblTitulli.Text = "Furnitorët";

            FormaFurnitoreve formaFurnitoreve = new FormaFurnitoreve();
            formaFurnitoreve.Dock = DockStyle.Fill;

            panelQendror.Controls.Add(formaFurnitoreve);
        }

        private void HapKlientet()
        {
            PastroPanelin();

            lblTitulli.Text = "Klientët";

            FormaKlienteve formaKlienteve = new FormaKlienteve();
            formaKlienteve.Dock = DockStyle.Fill;

            panelQendror.Controls.Add(formaKlienteve);
        }

        private void HapFatureShitje()
        {
            PastroPanelin();

            lblTitulli.Text = "Faturë Shitje";

            FormaShitjeve formaShitjeve = new FormaShitjeve();
            formaShitjeve.Dock = DockStyle.Fill;

            panelQendror.Controls.Add(formaShitjeve);
        }

        private void HapFatureBlerje()
        {
            PastroPanelin();

            lblTitulli.Text = "Faturë Blerje";

            FormaBlerjeve formaBlerjeve = new FormaBlerjeve();
            formaBlerjeve.Dock = DockStyle.Fill;

            panelQendror.Controls.Add(formaBlerjeve);
        }

        private void HapRaportet()
        {
            PastroPanelin();

            if (Sesioni.PerdoruesiAktual != null &&
                Sesioni.PerdoruesiAktual.Roli == RoliPerdoruesit.Operator)
            {
                lblTitulli.Text = "Raportet e mia";
            }
            else
            {
                lblTitulli.Text = "Raportet";
            }

            FormaRaporteve formaRaporteve = new FormaRaporteve();
            formaRaporteve.Dock = DockStyle.Fill;

            panelQendror.Controls.Add(formaRaporteve);
        }

        private void HapPerdoruesit()
        {
            PastroPanelin();

            lblTitulli.Text = "Përdoruesit";

            FormaPerdoruesve formaPerdoruesve = new FormaPerdoruesve();
            formaPerdoruesve.Dock = DockStyle.Fill;

            panelQendror.Controls.Add(formaPerdoruesve);
        }

        private void DilNgaSistemi()
        {
            DialogResult result = MessageBox.Show(
                "Jeni i sigurt që doni të dilni nga sistemi?",
                "Konfirmim",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Sesioni.PerdoruesiAktual = null;

                FormaHyrjes formaHyrjes = new FormaHyrjes();
                formaHyrjes.Show();

                this.Close();
            }
        }
    }
}