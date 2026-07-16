using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MenaxhimMarketi.Modelet;
using MenaxhimMarketi.Sherbimet;
using MenaxhimMarketi.TeDhenat;

namespace MenaxhimMarketi.Format
{
    public class FormaRaporteve : UserControl
    {
        private DateTimePicker dtpNga;
        private DateTimePicker dtpDeri;

        private Button btnShitje;
        private Button btnBlerje;
        private Button btnFitim;
        private Button btnStokUlet;

        private Label lblTitulliRaportit;
        private Label lblTotali1;
        private Label lblTotali2;
        private Label lblTotali3;

        private DataGridView tabelaRaporteve;

        public FormaRaporteve()
        {
            NdertoFormen();
            NgarkoRaportShitjesh();
        }

        private void NdertoFormen()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 247, 250);

            Panel panelFiltra = new Panel();
            panelFiltra.Left = 30;
            panelFiltra.Top = 30;
            panelFiltra.Width = 1150;
            panelFiltra.Height = 120;
            panelFiltra.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelFiltra.BackColor = Color.White;
            panelFiltra.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelFiltra);

            Label lblFiltra = new Label();
            lblFiltra.Text = "Filtrat e raportit";
            lblFiltra.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lblFiltra.ForeColor = Color.FromArgb(35, 47, 62);
            lblFiltra.Left = 20;
            lblFiltra.Top = 15;
            lblFiltra.AutoSize = true;
            panelFiltra.Controls.Add(lblFiltra);

            Label lblNga = new Label();
            lblNga.Text = "Nga data";
            lblNga.Font = new Font("Segoe UI", 10);
            lblNga.Left = 20;
            lblNga.Top = 65;
            lblNga.AutoSize = true;
            panelFiltra.Controls.Add(lblNga);

            dtpNga = new DateTimePicker();
            dtpNga.Font = new Font("Segoe UI", 10);
            dtpNga.Left = 90;
            dtpNga.Top = 60;
            dtpNga.Width = 150;
            dtpNga.Format = DateTimePickerFormat.Short;
            dtpNga.Value = DateTime.Now.Date;
            panelFiltra.Controls.Add(dtpNga);

            Label lblDeri = new Label();
            lblDeri.Text = "Deri më";
            lblDeri.Font = new Font("Segoe UI", 10);
            lblDeri.Left = 260;
            lblDeri.Top = 65;
            lblDeri.AutoSize = true;
            panelFiltra.Controls.Add(lblDeri);

            dtpDeri = new DateTimePicker();
            dtpDeri.Font = new Font("Segoe UI", 10);
            dtpDeri.Left = 325;
            dtpDeri.Top = 60;
            dtpDeri.Width = 150;
            dtpDeri.Format = DateTimePickerFormat.Short;
            dtpDeri.Value = DateTime.Now.Date;
            panelFiltra.Controls.Add(dtpDeri);

            btnShitje = new Button();
            btnShitje.Text = "Raport shitjesh";
            btnShitje.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnShitje.BackColor = Color.FromArgb(0, 120, 215);
            btnShitje.ForeColor = Color.White;
            btnShitje.FlatStyle = FlatStyle.Flat;
            btnShitje.FlatAppearance.BorderSize = 0;
            btnShitje.Left = 510;
            btnShitje.Top = 55;
            btnShitje.Width = 140;
            btnShitje.Height = 38;
            btnShitje.Cursor = Cursors.Hand;
            btnShitje.Click += BtnShitje_Click;
            panelFiltra.Controls.Add(btnShitje);

            btnBlerje = new Button();
            btnBlerje.Text = "Raport blerjesh";
            btnBlerje.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnBlerje.BackColor = Color.FromArgb(108, 117, 125);
            btnBlerje.ForeColor = Color.White;
            btnBlerje.FlatStyle = FlatStyle.Flat;
            btnBlerje.FlatAppearance.BorderSize = 0;
            btnBlerje.Left = 665;
            btnBlerje.Top = 55;
            btnBlerje.Width = 140;
            btnBlerje.Height = 38;
            btnBlerje.Cursor = Cursors.Hand;
            btnBlerje.Click += BtnBlerje_Click;
            panelFiltra.Controls.Add(btnBlerje);

            btnFitim = new Button();
            btnFitim.Text = "Raport fitimi";
            btnFitim.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnFitim.BackColor = Color.FromArgb(40, 167, 69);
            btnFitim.ForeColor = Color.White;
            btnFitim.FlatStyle = FlatStyle.Flat;
            btnFitim.FlatAppearance.BorderSize = 0;
            btnFitim.Left = 820;
            btnFitim.Top = 55;
            btnFitim.Width = 130;
            btnFitim.Height = 38;
            btnFitim.Cursor = Cursors.Hand;
            btnFitim.Click += BtnFitim_Click;
            panelFiltra.Controls.Add(btnFitim);

            btnStokUlet = new Button();
            btnStokUlet.Text = "Stok i ulët";
            btnStokUlet.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnStokUlet.BackColor = Color.FromArgb(220, 53, 69);
            btnStokUlet.ForeColor = Color.White;
            btnStokUlet.FlatStyle = FlatStyle.Flat;
            btnStokUlet.FlatAppearance.BorderSize = 0;
            btnStokUlet.Left = 965;
            btnStokUlet.Top = 55;
            btnStokUlet.Width = 130;
            btnStokUlet.Height = 38;
            btnStokUlet.Cursor = Cursors.Hand;
            btnStokUlet.Click += BtnStokUlet_Click;
            panelFiltra.Controls.Add(btnStokUlet);

            if (Sesioni.PerdoruesiAktual != null &&
                Sesioni.PerdoruesiAktual.Roli == RoliPerdoruesit.Operator)
            {
                btnShitje.Text = "Shitjet e mia";
                btnBlerje.Visible = false;
                btnFitim.Visible = false;
                btnStokUlet.Visible = false;
            }

            Panel panelPermbledhje = new Panel();
            panelPermbledhje.Left = 30;
            panelPermbledhje.Top = 170;
            panelPermbledhje.Width = 1150;
            panelPermbledhje.Height = 100;
            panelPermbledhje.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelPermbledhje.BackColor = Color.White;
            panelPermbledhje.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelPermbledhje);

            lblTitulliRaportit = new Label();
            lblTitulliRaportit.Text = "Raport shitjesh";
            lblTitulliRaportit.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lblTitulliRaportit.ForeColor = Color.FromArgb(35, 47, 62);
            lblTitulliRaportit.Left = 20;
            lblTitulliRaportit.Top = 15;
            lblTitulliRaportit.AutoSize = true;
            panelPermbledhje.Controls.Add(lblTitulliRaportit);

            lblTotali1 = new Label();
            lblTotali1.Text = "Totali: 0.00 Lekë";
            lblTotali1.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblTotali1.ForeColor = Color.FromArgb(35, 47, 62);
            lblTotali1.Left = 20;
            lblTotali1.Top = 55;
            lblTotali1.Width = 300;
            panelPermbledhje.Controls.Add(lblTotali1);

            lblTotali2 = new Label();
            lblTotali2.Text = "Numri i faturave: 0";
            lblTotali2.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblTotali2.ForeColor = Color.FromArgb(35, 47, 62);
            lblTotali2.Left = 350;
            lblTotali2.Top = 55;
            lblTotali2.Width = 300;
            panelPermbledhje.Controls.Add(lblTotali2);

            lblTotali3 = new Label();
            lblTotali3.Text = "";
            lblTotali3.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblTotali3.ForeColor = Color.FromArgb(35, 47, 62);
            lblTotali3.Left = 680;
            lblTotali3.Top = 55;
            lblTotali3.Width = 400;
            panelPermbledhje.Controls.Add(lblTotali3);

            Panel panelTabela = new Panel();
            panelTabela.Left = 30;
            panelTabela.Top = 290;
            panelTabela.Width = 1150;
            panelTabela.Height = this.Height - 330;
            panelTabela.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelTabela.BackColor = Color.White;
            panelTabela.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelTabela);

            tabelaRaporteve = new DataGridView();
            tabelaRaporteve.Left = 20;
            tabelaRaporteve.Top = 20;
            tabelaRaporteve.Width = panelTabela.Width - 40;
            tabelaRaporteve.Height = panelTabela.Height - 40;
            tabelaRaporteve.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabelaRaporteve.BackgroundColor = Color.White;
            tabelaRaporteve.BorderStyle = BorderStyle.None;
            tabelaRaporteve.AllowUserToAddRows = false;
            tabelaRaporteve.AllowUserToDeleteRows = false;
            tabelaRaporteve.ReadOnly = true;
            tabelaRaporteve.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelaRaporteve.MultiSelect = false;
            tabelaRaporteve.AutoGenerateColumns = true;
            tabelaRaporteve.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            tabelaRaporteve.ScrollBars = ScrollBars.Both;
            tabelaRaporteve.RowHeadersVisible = false;
            Dizajni.RregulloTabelen(tabelaRaporteve);
            panelTabela.Controls.Add(tabelaRaporteve);
        }

        private DateTime DataNga()
        {
            return dtpNga.Value.Date;
        }

        private DateTime DataDeri()
        {
            return dtpDeri.Value.Date.AddDays(1);
        }

        private void BtnShitje_Click(object sender, EventArgs e)
        {
            NgarkoRaportShitjesh();
        }

        private void BtnBlerje_Click(object sender, EventArgs e)
        {
            NgarkoRaportBlerjesh();
        }

        private void BtnFitim_Click(object sender, EventArgs e)
        {
            NgarkoRaportFitimi();
        }

        private void BtnStokUlet_Click(object sender, EventArgs e)
        {
            NgarkoProdukteMeStokTeUlet();
        }

        private void NgarkoRaportShitjesh()
        {
            DateTime nga = DataNga();
            DateTime deri = DataDeri();

            using (var db = new MarketDbContext())
            {
                var query = db.FaturatShitjes
                    .Where(f => f.DataShitjes >= nga && f.DataShitjes < deri);

                if (Sesioni.PerdoruesiAktual != null &&
                    Sesioni.PerdoruesiAktual.Roli == RoliPerdoruesit.Operator)
                {
                    int operatorId = Sesioni.PerdoruesiAktual.Id;
                    query = query.Where(f => f.OperatorId == operatorId);
                }

                var faturat = query
                    .OrderByDescending(f => f.DataShitjes)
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

                        Nentotali = f.Nentotali,
                        Zbritja = f.Zbritja,
                        Totali = f.Totali,
                        Pagesa = f.MenyraPageses
                    })
                    .ToList();

                tabelaRaporteve.DataSource = null;
                tabelaRaporteve.DataSource = lista;

                decimal totali = lista.Sum(x => x.Totali);

                lblTitulliRaportit.Text = Sesioni.PerdoruesiAktual != null &&
                                          Sesioni.PerdoruesiAktual.Roli == RoliPerdoruesit.Operator
                    ? "Raporti i shitjeve të mia"
                    : "Raport shitjesh";

                lblTotali1.Text = "Totali i shitjeve: " + totali.ToString("0.00") + " Lekë";
                lblTotali2.Text = "Numri i faturave: " + lista.Count;
                lblTotali3.Text = "Periudha: " + nga.ToString("dd/MM/yyyy") + " - " + dtpDeri.Value.Date.ToString("dd/MM/yyyy");

                RregulloKolonat();
            }
        }

        private void NgarkoRaportBlerjesh()
        {
            DateTime nga = DataNga();
            DateTime deri = DataDeri();

            using (var db = new MarketDbContext())
            {
                var faturat = db.FaturatBlerjes
                    .Where(f => f.DataBlerjes >= nga && f.DataBlerjes < deri)
                    .OrderByDescending(f => f.DataBlerjes)
                    .ToList();

                var furnitoret = db.Furnitoret
                    .ToList()
                    .ToDictionary(f => f.Id, f => f.Emri);

                var perdoruesit = db.Perdoruesit
                    .ToList()
                    .ToDictionary(p => p.Id, p => p.EmriPlote);

                var lista = faturat
                    .Select(f => new
                    {
                        Fatura = f.NumriFatures,
                        Data = f.DataBlerjes.ToString("dd/MM/yyyy HH:mm"),

                        Furnitori = furnitoret.ContainsKey(f.FurnitorId)
                            ? furnitoret[f.FurnitorId]
                            : "Furnitor i panjohur",

                        Perdoruesi = perdoruesit.ContainsKey(f.PerdoruesId)
                            ? perdoruesit[f.PerdoruesId]
                            : "Përdorues i panjohur",

                        Totali = f.Totali
                    })
                    .ToList();

                tabelaRaporteve.DataSource = null;
                tabelaRaporteve.DataSource = lista;

                decimal totali = lista.Sum(x => x.Totali);

                lblTitulliRaportit.Text = "Raport blerjesh";
                lblTotali1.Text = "Totali i blerjeve: " + totali.ToString("0.00") + " Lekë";
                lblTotali2.Text = "Numri i faturave: " + lista.Count;
                lblTotali3.Text = "Periudha: " + nga.ToString("dd/MM/yyyy") + " - " + dtpDeri.Value.Date.ToString("dd/MM/yyyy");

                RregulloKolonat();
            }
        }

        private void NgarkoRaportFitimi()
        {
            DateTime nga = DataNga();
            DateTime deri = DataDeri();

            using (var db = new MarketDbContext())
            {
                decimal shitjet = db.FaturatShitjes
                    .Where(f => f.DataShitjes >= nga && f.DataShitjes < deri)
                    .Select(f => (decimal?)f.Totali)
                    .Sum() ?? 0;

                decimal blerjet = db.FaturatBlerjes
                    .Where(f => f.DataBlerjes >= nga && f.DataBlerjes < deri)
                    .Select(f => (decimal?)f.Totali)
                    .Sum() ?? 0;

                decimal fitimi = shitjet - blerjet;

                var lista = new[]
                {
            new
            {
                Lloji = "Totali i shitjeve",
                Vlera = shitjet
            },
            new
            {
                Lloji = "Totali i blerjeve",
                Vlera = blerjet
            },
            new
            {
                Lloji = "Fitimi",
                Vlera = fitimi
            }
        }.ToList();

                tabelaRaporteve.DataSource = null;
                tabelaRaporteve.DataSource = lista;

                lblTitulliRaportit.Text = "Raport fitimi";
                lblTotali1.Text = "Shitje: " + shitjet.ToString("0.00") + " Lekë";
                lblTotali2.Text = "Blerje: " + blerjet.ToString("0.00") + " Lekë";
                lblTotali3.Text = "Fitimi: " + fitimi.ToString("0.00") + " Lekë";

                RregulloKolonat();
            }
        }

        private void NgarkoProdukteMeStokTeUlet()
        {
            using (var db = new MarketDbContext())
            {
                var produktet = db.Produktet
                    .Where(p => p.Aktiv == true && p.SasiaNeStok <= p.SasiaMinimale)
                    .OrderBy(p => p.SasiaNeStok)
                    .ToList()
                    .Select(p => new
                    {
                        Produkti = p.Emri,
                        Kategoria = p.Kategoria.Emri,
                        StokuAktual = p.SasiaNeStok,
                        SasiaMinimale = p.SasiaMinimale,
                        CmimiBlerjes = p.CmimiBlerjes,
                        CmimiShitjes = p.CmimiShitjes
                    })
                    .ToList();

                tabelaRaporteve.DataSource = null;
                tabelaRaporteve.DataSource = produktet;

                lblTitulliRaportit.Text = "Produkte me stok të ulët";
                lblTotali1.Text = "Produkte në rrezik: " + produktet.Count;
                lblTotali2.Text = "";
                lblTotali3.Text = "";

                RregulloKolonat();
            }
        }

        private void RregulloKolonat()
        {
            if (tabelaRaporteve.Columns.Count == 0)
                return;

            tabelaRaporteve.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            tabelaRaporteve.ScrollBars = ScrollBars.Both;

            foreach (DataGridViewColumn col in tabelaRaporteve.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.Automatic;
                col.DefaultCellStyle.Font = new Font("Segoe UI", 9);
                col.HeaderCell.Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }

            if (tabelaRaporteve.Columns.Contains("Fatura"))
            {
                tabelaRaporteve.Columns["Fatura"].HeaderText = "Fatura";
                tabelaRaporteve.Columns["Fatura"].Width = 160;
            }

            if (tabelaRaporteve.Columns.Contains("Data"))
            {
                tabelaRaporteve.Columns["Data"].HeaderText = "Data";
                tabelaRaporteve.Columns["Data"].Width = 140;
            }

            if (tabelaRaporteve.Columns.Contains("Klienti"))
            {
                tabelaRaporteve.Columns["Klienti"].HeaderText = "Klienti";
                tabelaRaporteve.Columns["Klienti"].Width = 200;
            }

            if (tabelaRaporteve.Columns.Contains("Operatori"))
            {
                tabelaRaporteve.Columns["Operatori"].HeaderText = "Operatori";
                tabelaRaporteve.Columns["Operatori"].Width = 180;
            }

            if (tabelaRaporteve.Columns.Contains("Furnitori"))
            {
                tabelaRaporteve.Columns["Furnitori"].HeaderText = "Furnitori";
                tabelaRaporteve.Columns["Furnitori"].Width = 220;
            }

            if (tabelaRaporteve.Columns.Contains("Perdoruesi"))
            {
                tabelaRaporteve.Columns["Perdoruesi"].HeaderText = "Përdoruesi";
                tabelaRaporteve.Columns["Perdoruesi"].Width = 180;
            }

            if (tabelaRaporteve.Columns.Contains("Nentotali"))
            {
                tabelaRaporteve.Columns["Nentotali"].HeaderText = "Nëntotali";
                tabelaRaporteve.Columns["Nentotali"].Width = 120;
                tabelaRaporteve.Columns["Nentotali"].DefaultCellStyle.Format = "0.00";
                tabelaRaporteve.Columns["Nentotali"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (tabelaRaporteve.Columns.Contains("Zbritja"))
            {
                tabelaRaporteve.Columns["Zbritja"].HeaderText = "Zbritja";
                tabelaRaporteve.Columns["Zbritja"].Width = 100;
                tabelaRaporteve.Columns["Zbritja"].DefaultCellStyle.Format = "0.00";
                tabelaRaporteve.Columns["Zbritja"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (tabelaRaporteve.Columns.Contains("Totali"))
            {
                tabelaRaporteve.Columns["Totali"].HeaderText = "Totali";
                tabelaRaporteve.Columns["Totali"].Width = 130;
                tabelaRaporteve.Columns["Totali"].DefaultCellStyle.Format = "0.00";
                tabelaRaporteve.Columns["Totali"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (tabelaRaporteve.Columns.Contains("Pagesa"))
            {
                tabelaRaporteve.Columns["Pagesa"].HeaderText = "Mënyra e pagesës";
                tabelaRaporteve.Columns["Pagesa"].Width = 170;
            }

            if (tabelaRaporteve.Columns.Contains("Lloji"))
            {
                tabelaRaporteve.Columns["Lloji"].HeaderText = "Lloji";
                tabelaRaporteve.Columns["Lloji"].Width = 220;
            }

            if (tabelaRaporteve.Columns.Contains("Vlera"))
            {
                tabelaRaporteve.Columns["Vlera"].HeaderText = "Vlera";
                tabelaRaporteve.Columns["Vlera"].Width = 180;
                tabelaRaporteve.Columns["Vlera"].DefaultCellStyle.Format = "0.00";
                tabelaRaporteve.Columns["Vlera"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (tabelaRaporteve.Columns.Contains("Produkti"))
            {
                tabelaRaporteve.Columns["Produkti"].HeaderText = "Produkti";
                tabelaRaporteve.Columns["Produkti"].Width = 220;
            }

            if (tabelaRaporteve.Columns.Contains("Kategoria"))
            {
                tabelaRaporteve.Columns["Kategoria"].HeaderText = "Kategoria";
                tabelaRaporteve.Columns["Kategoria"].Width = 160;
            }

            if (tabelaRaporteve.Columns.Contains("StokuAktual"))
            {
                tabelaRaporteve.Columns["StokuAktual"].HeaderText = "Stoku aktual";
                tabelaRaporteve.Columns["StokuAktual"].Width = 120;
                tabelaRaporteve.Columns["StokuAktual"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (tabelaRaporteve.Columns.Contains("SasiaMinimale"))
            {
                tabelaRaporteve.Columns["SasiaMinimale"].HeaderText = "Sasia minimale";
                tabelaRaporteve.Columns["SasiaMinimale"].Width = 140;
                tabelaRaporteve.Columns["SasiaMinimale"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (tabelaRaporteve.Columns.Contains("CmimiBlerjes"))
            {
                tabelaRaporteve.Columns["CmimiBlerjes"].HeaderText = "Çmimi i blerjes";
                tabelaRaporteve.Columns["CmimiBlerjes"].Width = 140;
                tabelaRaporteve.Columns["CmimiBlerjes"].DefaultCellStyle.Format = "0.00";
                tabelaRaporteve.Columns["CmimiBlerjes"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (tabelaRaporteve.Columns.Contains("CmimiShitjes"))
            {
                tabelaRaporteve.Columns["CmimiShitjes"].HeaderText = "Çmimi i shitjes";
                tabelaRaporteve.Columns["CmimiShitjes"].Width = 140;
                tabelaRaporteve.Columns["CmimiShitjes"].DefaultCellStyle.Format = "0.00";
                tabelaRaporteve.Columns["CmimiShitjes"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }
    }
}