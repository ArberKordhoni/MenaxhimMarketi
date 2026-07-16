using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MenaxhimMarketi.Modelet;
using MenaxhimMarketi.Sherbimet;
using MenaxhimMarketi.TeDhenat;

namespace MenaxhimMarketi.Format
{
    public class FormaShitjeve : UserControl
    {
        private ComboBox cmbKlienti;
        private ComboBox cmbProdukti;
        private ComboBox cmbMenyraPageses;
        private NumericUpDown numSasia;
        private NumericUpDown numCmimiShitjes;
        private NumericUpDown numZbritja;

        private Button btnShtoProdukt;
        private Button btnHiqProdukt;
        private Button btnRuajFaturen;
        private Button btnPastro;

        private DataGridView tabelaArtikujve;

        private Label lblStoku;
        private Label lblNentotali;
        private Label lblTotali;

        private List<RreshtShitje> artikujt = new List<RreshtShitje>();

        private string tekstiFaturesPerPrintim = "";

        private class RreshtShitje
        {
            public int ProduktId { get; set; }

            public string Produkti { get; set; }

            public int Sasia { get; set; }

            public decimal CmimiShitjes { get; set; }

            public decimal Totali { get; set; }
        }

        private class KlientCombo
        {
            public int Id { get; set; }

            public string Emri { get; set; }
        }

        public FormaShitjeve()
        {
            NdertoFormen();
            NgarkoKlientet();
            NgarkoProduktet();
            RifreskoTabelen();
        }

        private void NdertoFormen()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 247, 250);

            Panel panelForma = new Panel();
            panelForma.Left = 30;
            panelForma.Top = 30;
            panelForma.Width = 410;
            panelForma.Height = 650;
            panelForma.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            panelForma.BackColor = Color.White;
            panelForma.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelForma);

            Label lblTitulli = new Label();
            lblTitulli.Text = "Faturë shitje";
            lblTitulli.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulli.ForeColor = Color.FromArgb(35, 47, 62);
            lblTitulli.Left = 20;
            lblTitulli.Top = 20;
            lblTitulli.AutoSize = true;
            panelForma.Controls.Add(lblTitulli);

            Label lblKlienti = new Label();
            lblKlienti.Text = "Klienti";
            lblKlienti.Font = new Font("Segoe UI", 10);
            lblKlienti.Left = 20;
            lblKlienti.Top = 75;
            lblKlienti.AutoSize = true;
            panelForma.Controls.Add(lblKlienti);

            cmbKlienti = new ComboBox();
            cmbKlienti.Font = new Font("Segoe UI", 10);
            cmbKlienti.Left = 20;
            cmbKlienti.Top = 100;
            cmbKlienti.Width = 360;
            cmbKlienti.DropDownStyle = ComboBoxStyle.DropDownList;
            panelForma.Controls.Add(cmbKlienti);

            Label lblProdukti = new Label();
            lblProdukti.Text = "Produkti";
            lblProdukti.Font = new Font("Segoe UI", 10);
            lblProdukti.Left = 20;
            lblProdukti.Top = 145;
            lblProdukti.AutoSize = true;
            panelForma.Controls.Add(lblProdukti);

            cmbProdukti = new ComboBox();
            cmbProdukti.Font = new Font("Segoe UI", 10);
            cmbProdukti.Left = 20;
            cmbProdukti.Top = 170;
            cmbProdukti.Width = 360;
            cmbProdukti.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProdukti.SelectedIndexChanged += CmbProdukti_SelectedIndexChanged;
            panelForma.Controls.Add(cmbProdukti);

            lblStoku = new Label();
            lblStoku.Text = "Stoku: 0";
            lblStoku.Font = new Font("Segoe UI", 9, FontStyle.Italic);
            lblStoku.ForeColor = Color.Gray;
            lblStoku.Left = 20;
            lblStoku.Top = 205;
            lblStoku.Width = 360;
            lblStoku.Height = 22;
            panelForma.Controls.Add(lblStoku);

            Label lblSasia = new Label();
            lblSasia.Text = "Sasia";
            lblSasia.Font = new Font("Segoe UI", 10);
            lblSasia.Left = 20;
            lblSasia.Top = 235;
            lblSasia.AutoSize = true;
            panelForma.Controls.Add(lblSasia);

            numSasia = new NumericUpDown();
            numSasia.Font = new Font("Segoe UI", 10);
            numSasia.Left = 20;
            numSasia.Top = 260;
            numSasia.Width = 160;
            numSasia.Minimum = 1;
            numSasia.Maximum = 1000000;
            numSasia.Value = 1;
            panelForma.Controls.Add(numSasia);

            Label lblCmimi = new Label();
            lblCmimi.Text = "Çmimi i shitjes";
            lblCmimi.Font = new Font("Segoe UI", 10);
            lblCmimi.Left = 220;
            lblCmimi.Top = 235;
            lblCmimi.AutoSize = true;
            panelForma.Controls.Add(lblCmimi);

            numCmimiShitjes = new NumericUpDown();
            numCmimiShitjes.Font = new Font("Segoe UI", 10);
            numCmimiShitjes.Left = 220;
            numCmimiShitjes.Top = 260;
            numCmimiShitjes.Width = 160;
            numCmimiShitjes.DecimalPlaces = 2;
            numCmimiShitjes.Maximum = 10000000;
            panelForma.Controls.Add(numCmimiShitjes);

            btnShtoProdukt = new Button();
            btnShtoProdukt.Text = "Shto në faturë";
            btnShtoProdukt.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnShtoProdukt.BackColor = Color.FromArgb(0, 120, 215);
            btnShtoProdukt.ForeColor = Color.White;
            btnShtoProdukt.FlatStyle = FlatStyle.Flat;
            btnShtoProdukt.FlatAppearance.BorderSize = 0;
            btnShtoProdukt.Left = 20;
            btnShtoProdukt.Top = 320;
            btnShtoProdukt.Width = 170;
            btnShtoProdukt.Height = 42;
            btnShtoProdukt.Cursor = Cursors.Hand;
            btnShtoProdukt.Click += BtnShtoProdukt_Click;
            panelForma.Controls.Add(btnShtoProdukt);

            btnHiqProdukt = new Button();
            btnHiqProdukt.Text = "Hiq produkt";
            btnHiqProdukt.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnHiqProdukt.BackColor = Color.FromArgb(220, 53, 69);
            btnHiqProdukt.ForeColor = Color.White;
            btnHiqProdukt.FlatStyle = FlatStyle.Flat;
            btnHiqProdukt.FlatAppearance.BorderSize = 0;
            btnHiqProdukt.Left = 210;
            btnHiqProdukt.Top = 320;
            btnHiqProdukt.Width = 170;
            btnHiqProdukt.Height = 42;
            btnHiqProdukt.Cursor = Cursors.Hand;
            btnHiqProdukt.Click += BtnHiqProdukt_Click;
            panelForma.Controls.Add(btnHiqProdukt);

            Label lblPagesa = new Label();
            lblPagesa.Text = "Mënyra e pagesës";
            lblPagesa.Font = new Font("Segoe UI", 10);
            lblPagesa.Left = 20;
            lblPagesa.Top = 385;
            lblPagesa.AutoSize = true;
            panelForma.Controls.Add(lblPagesa);

            cmbMenyraPageses = new ComboBox();
            cmbMenyraPageses.Font = new Font("Segoe UI", 10);
            cmbMenyraPageses.Left = 20;
            cmbMenyraPageses.Top = 410;
            cmbMenyraPageses.Width = 170;
            cmbMenyraPageses.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMenyraPageses.Items.Add("Cash");
            cmbMenyraPageses.Items.Add("Kartë");
            cmbMenyraPageses.Items.Add("Transfer bankare");
            cmbMenyraPageses.SelectedIndex = 0;
            panelForma.Controls.Add(cmbMenyraPageses);

            Label lblZbritja = new Label();
            lblZbritja.Text = "Zbritja";
            lblZbritja.Font = new Font("Segoe UI", 10);
            lblZbritja.Left = 220;
            lblZbritja.Top = 385;
            lblZbritja.AutoSize = true;
            panelForma.Controls.Add(lblZbritja);

            numZbritja = new NumericUpDown();
            numZbritja.Font = new Font("Segoe UI", 10);
            numZbritja.Left = 220;
            numZbritja.Top = 410;
            numZbritja.Width = 160;
            numZbritja.DecimalPlaces = 2;
            numZbritja.Maximum = 10000000;
            numZbritja.ValueChanged += NumZbritja_ValueChanged;
            panelForma.Controls.Add(numZbritja);

            lblNentotali = new Label();
            lblNentotali.Text = "Nëntotali: 0.00 Lekë";
            lblNentotali.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblNentotali.ForeColor = Color.FromArgb(80, 80, 80);
            lblNentotali.Left = 20;
            lblNentotali.Top = 470;
            lblNentotali.Width = 360;
            lblNentotali.Height = 28;
            panelForma.Controls.Add(lblNentotali);

            lblTotali = new Label();
            lblTotali.Text = "Totali: 0.00 Lekë";
            lblTotali.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTotali.ForeColor = Color.FromArgb(35, 47, 62);
            lblTotali.Left = 20;
            lblTotali.Top = 505;
            lblTotali.Width = 360;
            lblTotali.Height = 40;
            panelForma.Controls.Add(lblTotali);

            btnRuajFaturen = new Button();
            btnRuajFaturen.Text = "Ruaj faturën";
            btnRuajFaturen.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnRuajFaturen.BackColor = Color.FromArgb(40, 167, 69);
            btnRuajFaturen.ForeColor = Color.White;
            btnRuajFaturen.FlatStyle = FlatStyle.Flat;
            btnRuajFaturen.FlatAppearance.BorderSize = 0;
            btnRuajFaturen.Left = 20;
            btnRuajFaturen.Top = 570;
            btnRuajFaturen.Width = 170;
            btnRuajFaturen.Height = 42;
            btnRuajFaturen.Cursor = Cursors.Hand;
            btnRuajFaturen.Click += BtnRuajFaturen_Click;
            panelForma.Controls.Add(btnRuajFaturen);

            btnPastro = new Button();
            btnPastro.Text = "Pastro";
            btnPastro.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnPastro.BackColor = Color.FromArgb(108, 117, 125);
            btnPastro.ForeColor = Color.White;
            btnPastro.FlatStyle = FlatStyle.Flat;
            btnPastro.FlatAppearance.BorderSize = 0;
            btnPastro.Left = 210;
            btnPastro.Top = 570;
            btnPastro.Width = 170;
            btnPastro.Height = 42;
            btnPastro.Cursor = Cursors.Hand;
            btnPastro.Click += BtnPastro_Click;
            panelForma.Controls.Add(btnPastro);

            Panel panelTabela = new Panel();
            panelTabela.Left = 470;
            panelTabela.Top = 30;
            panelTabela.Width = this.Width - 520;
            panelTabela.Height = this.Height - 80;
            panelTabela.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelTabela.BackColor = Color.White;
            panelTabela.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelTabela);

            Label lblLista = new Label();
            lblLista.Text = "Produktet në faturë";
            lblLista.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblLista.ForeColor = Color.FromArgb(35, 47, 62);
            lblLista.Left = 20;
            lblLista.Top = 20;
            lblLista.AutoSize = true;
            panelTabela.Controls.Add(lblLista);

            tabelaArtikujve = new DataGridView();
            tabelaArtikujve.Left = 20;
            tabelaArtikujve.Top = 75;
            tabelaArtikujve.Width = panelTabela.Width - 40;
            tabelaArtikujve.Height = panelTabela.Height - 110;
            tabelaArtikujve.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabelaArtikujve.BackgroundColor = Color.White;
            tabelaArtikujve.BorderStyle = BorderStyle.None;
            tabelaArtikujve.AllowUserToAddRows = false;
            tabelaArtikujve.AllowUserToDeleteRows = false;
            tabelaArtikujve.ReadOnly = true;
            tabelaArtikujve.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelaArtikujve.MultiSelect = false;
            tabelaArtikujve.AutoGenerateColumns = true;
            tabelaArtikujve.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelaArtikujve.RowHeadersVisible = false;
            Dizajni.RregulloTabelen(tabelaArtikujve);
            panelTabela.Controls.Add(tabelaArtikujve);
        }

        private void NgarkoKlientet()
        {
            using (var db = new MarketDbContext())
            {
                List<KlientCombo> klientet = new List<KlientCombo>();

                klientet.Add(new KlientCombo
                {
                    Id = 0,
                    Emri = "Klient i përgjithshëm"
                });

                var lista = db.Klientet
                    .Where(k => k.Aktiv == true)
                    .OrderBy(k => k.EmriPlote)
                    .Select(k => new KlientCombo
                    {
                        Id = k.Id,
                        Emri = k.EmriPlote
                    })
                    .ToList();

                klientet.AddRange(lista);

                cmbKlienti.DataSource = klientet;
                cmbKlienti.DisplayMember = "Emri";
                cmbKlienti.ValueMember = "Id";
            }
        }

        private void NgarkoProduktet()
        {
            using (var db = new MarketDbContext())
            {
                var produktet = db.Produktet
                    .Where(p => p.Aktiv == true)
                    .OrderBy(p => p.Emri)
                    .ToList();

                cmbProdukti.DataSource = produktet;
                cmbProdukti.DisplayMember = "Emri";
                cmbProdukti.ValueMember = "Id";
            }
        }

        private void CmbProdukti_SelectedIndexChanged(object sender, EventArgs e)
        {
            Produkt produkt = cmbProdukti.SelectedItem as Produkt;

            if (produkt != null)
            {
                numCmimiShitjes.Value = produkt.CmimiShitjes;
                lblStoku.Text = "Stoku: " + produkt.SasiaNeStok.ToString();

                if (produkt.SasiaNeStok <= produkt.SasiaMinimale)
                    lblStoku.ForeColor = Color.Red;
                else
                    lblStoku.ForeColor = Color.Gray;
            }
        }

        private void BtnShtoProdukt_Click(object sender, EventArgs e)
        {
            if (cmbProdukti.SelectedItem == null)
            {
                MessageBox.Show("Ju lutem zgjidhni produktin.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Produkt produkt = cmbProdukti.SelectedItem as Produkt;

            if (produkt == null)
                return;

            int sasia = Convert.ToInt32(numSasia.Value);
            decimal cmimi = numCmimiShitjes.Value;

            if (cmimi <= 0)
            {
                MessageBox.Show("Çmimi i shitjes duhet të jetë më i madh se zero.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int sasiaEkzistueseNeFature = artikujt
                .Where(a => a.ProduktId == produkt.Id)
                .Sum(a => a.Sasia);

            if (sasiaEkzistueseNeFature + sasia > produkt.SasiaNeStok)
            {
                MessageBox.Show("Nuk ka stok të mjaftueshëm për këtë produkt.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal totali = sasia * cmimi;

            var ekzistues = artikujt.FirstOrDefault(a => a.ProduktId == produkt.Id);

            if (ekzistues != null)
            {
                ekzistues.Sasia += sasia;
                ekzistues.CmimiShitjes = cmimi;
                ekzistues.Totali = ekzistues.Sasia * ekzistues.CmimiShitjes;
            }
            else
            {
                artikujt.Add(new RreshtShitje
                {
                    ProduktId = produkt.Id,
                    Produkti = produkt.Emri,
                    Sasia = sasia,
                    CmimiShitjes = cmimi,
                    Totali = totali
                });
            }

            RifreskoTabelen();
        }

        private void BtnHiqProdukt_Click(object sender, EventArgs e)
        {
            if (tabelaArtikujve.CurrentRow == null)
            {
                MessageBox.Show("Ju lutem zgjidhni një produkt nga fatura.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int produktId = Convert.ToInt32(tabelaArtikujve.CurrentRow.Cells["ProduktId"].Value);

            var rreshti = artikujt.FirstOrDefault(a => a.ProduktId == produktId);

            if (rreshti != null)
            {
                artikujt.Remove(rreshti);
                RifreskoTabelen();
            }
        }

        private void BtnRuajFaturen_Click(object sender, EventArgs e)
        {
            if (artikujt.Count == 0)
            {
                MessageBox.Show("Fatura nuk ka asnjë produkt.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Sesioni.PerdoruesiAktual == null)
            {
                MessageBox.Show("Sesioni nuk është aktiv. Ju lutem hyni përsëri në sistem.", "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal nentotali = artikujt.Sum(a => a.Totali);
            decimal zbritja = numZbritja.Value;

            if (zbritja > nentotali)
            {
                MessageBox.Show("Zbritja nuk mund të jetë më e madhe se nëntotali.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int klientId = Convert.ToInt32(cmbKlienti.SelectedValue);
            int? klientIdFinal = klientId == 0 ? (int?)null : klientId;

            using (var db = new MarketDbContext())
            {
                using (var transaksioni = db.Database.BeginTransaction())
                {
                    try
                    {
                        foreach (var item in artikujt)
                        {
                            var produkt = db.Produktet.Find(item.ProduktId);

                            if (produkt == null)
                                throw new Exception("Produkti nuk u gjet.");

                            if (produkt.SasiaNeStok < item.Sasia)
                                throw new Exception("Nuk ka stok të mjaftueshëm për produktin: " + produkt.Emri);
                        }

                        FatureShitje fatura = new FatureShitje
                        {
                            NumriFatures = "FS-" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                            DataShitjes = DateTime.Now,
                            OperatorId = Sesioni.PerdoruesiAktual.Id,
                            KlientId = klientIdFinal,
                            Nentotali = nentotali,
                            Zbritja = zbritja,
                            Totali = nentotali - zbritja,
                            MenyraPageses = cmbMenyraPageses.Text
                        };

                        db.FaturatShitjes.Add(fatura);
                        db.SaveChanges();

                        foreach (var item in artikujt)
                        {
                            var produkt = db.Produktet.Find(item.ProduktId);

                            if (produkt == null)
                                throw new Exception("Produkti nuk u gjet.");

                            ArtikullFatureShitje artikull = new ArtikullFatureShitje
                            {
                                FatureShitjeId = fatura.Id,
                                ProduktId = item.ProduktId,
                                Sasia = item.Sasia,
                                CmimiNjesi = item.CmimiShitjes,
                                CmimiBlerjesNeMomentinEShitjes = produkt.CmimiBlerjes,
                                Totali = item.Totali
                            };

                            db.ArtikujtFaturaveTeShitjes.Add(artikull);

                            produkt.SasiaNeStok -= item.Sasia;
                        }

                        db.SaveChanges();
                        transaksioni.Commit();

                        var artikujPerPrintim = artikujt
                            .Select(a => new RreshtShitje
                            {
                                ProduktId = a.ProduktId,
                                Produkti = a.Produkti,
                                Sasia = a.Sasia,
                                CmimiShitjes = a.CmimiShitjes,
                                Totali = a.Totali
                            })
                            .ToList();

                        string klienti = cmbKlienti.Text;
                        string operatori = Sesioni.PerdoruesiAktual.EmriPlote;
                        string menyraPageses = cmbMenyraPageses.Text;

                        tekstiFaturesPerPrintim = KrijoTekstinFatures(
                            fatura.NumriFatures,
                            fatura.DataShitjes,
                            klienti,
                            operatori,
                            menyraPageses,
                            nentotali,
                            zbritja,
                            fatura.Totali,
                            artikujPerPrintim);

                        DialogResult result = MessageBox.Show(
                            "Fatura e shitjes u ruajt me sukses dhe stoku u përditësua.\n\nDoni ta shikoni ose printoni faturën?",
                            "Sukses",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Information);

                        if (result == DialogResult.Yes)
                        {
                            ShfaqParapamjenEPrintimit();
                        }

                        PastroFormen();
                    }
                    catch (Exception ex)
                    {
                        transaksioni.Rollback();

                        MessageBox.Show("Gabim gjatë ruajtjes së faturës: " + ex.Message, "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnPastro_Click(object sender, EventArgs e)
        {
            PastroFormen();
        }

        private void NumZbritja_ValueChanged(object sender, EventArgs e)
        {
            RifreskoTabelen();
        }

        private void RifreskoTabelen()
        {
            tabelaArtikujve.DataSource = null;
            tabelaArtikujve.DataSource = artikujt
                .Select(a => new
                {
                    a.ProduktId,
                    Produkti = a.Produkti,
                    Sasia = a.Sasia,
                    CmimiShitjes = a.CmimiShitjes,
                    Totali = a.Totali
                })
                .ToList();

            if (tabelaArtikujve.Columns.Contains("ProduktId"))
                tabelaArtikujve.Columns["ProduktId"].HeaderText = "ID Produkti";

            if (tabelaArtikujve.Columns.Contains("Produkti"))
                tabelaArtikujve.Columns["Produkti"].HeaderText = "Produkti";

            if (tabelaArtikujve.Columns.Contains("Sasia"))
                tabelaArtikujve.Columns["Sasia"].HeaderText = "Sasia";

            if (tabelaArtikujve.Columns.Contains("CmimiShitjes"))
                tabelaArtikujve.Columns["CmimiShitjes"].HeaderText = "Çmimi i shitjes";

            if (tabelaArtikujve.Columns.Contains("Totali"))
                tabelaArtikujve.Columns["Totali"].HeaderText = "Totali";

            decimal nentotali = artikujt.Sum(a => a.Totali);
            decimal zbritja = numZbritja == null ? 0 : numZbritja.Value;

            if (zbritja > nentotali)
                zbritja = nentotali;

            decimal totali = nentotali - zbritja;

            lblNentotali.Text = "Nëntotali: " + nentotali.ToString("0.00") + " Lekë";
            lblTotali.Text = "Totali: " + totali.ToString("0.00") + " Lekë";
        }

        private void PastroFormen()
        {
            artikujt.Clear();

            if (cmbKlienti.Items.Count > 0)
                cmbKlienti.SelectedIndex = 0;

            if (cmbProdukti.Items.Count > 0)
                cmbProdukti.SelectedIndex = 0;

            if (cmbMenyraPageses.Items.Count > 0)
                cmbMenyraPageses.SelectedIndex = 0;

            numSasia.Value = 1;
            numCmimiShitjes.Value = 0;
            numZbritja.Value = 0;

            RifreskoTabelen();
            NgarkoProduktet();
        }

        private string KrijoTekstinFatures(
    string numriFatures,
    DateTime dataFatures,
    string klienti,
    string operatori,
    string menyraPageses,
    decimal nentotali,
    decimal zbritja,
    decimal totali,
    List<RreshtShitje> artikujtPerPrintim)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("              MARKET");
            sb.AppendLine("      Aplikacion për Menaxhimin e Marketit");
            sb.AppendLine("------------------------------------------------");
            sb.AppendLine("               FATURË SHITJE");
            sb.AppendLine("------------------------------------------------");
            sb.AppendLine("Nr. Fature : " + numriFatures);
            sb.AppendLine("Data       : " + dataFatures.ToString("dd/MM/yyyy HH:mm"));
            sb.AppendLine("Operatori  : " + operatori);
            sb.AppendLine("Klienti    : " + klienti);
            sb.AppendLine("Pagesa     : " + menyraPageses);
            sb.AppendLine("------------------------------------------------");
            sb.AppendLine("Produkti              Sasia    Çmimi     Totali");
            sb.AppendLine("------------------------------------------------");

            foreach (var item in artikujtPerPrintim)
            {
                string emriProduktit = ShkurtoTekstin(item.Produkti, 20).PadRight(20);
                string sasia = item.Sasia.ToString().PadLeft(5);
                string cmimi = item.CmimiShitjes.ToString("0.00").PadLeft(9);
                string total = item.Totali.ToString("0.00").PadLeft(10);

                sb.AppendLine(emriProduktit + sasia + cmimi + total);
            }

            sb.AppendLine("------------------------------------------------");
            sb.AppendLine("Nëntotali : " + nentotali.ToString("0.00") + " Lekë");
            sb.AppendLine("Zbritja   : " + zbritja.ToString("0.00") + " Lekë");
            sb.AppendLine("Totali    : " + totali.ToString("0.00") + " Lekë");
            sb.AppendLine("------------------------------------------------");
            sb.AppendLine("Faleminderit për blerjen!");
            sb.AppendLine("Ndërtuar nga: Arber Kordhoni");

            return sb.ToString();
        }

        private string ShkurtoTekstin(string tekst, int gjatesia)
        {
            if (string.IsNullOrEmpty(tekst))
                return "";

            if (tekst.Length <= gjatesia)
                return tekst;

            return tekst.Substring(0, gjatesia - 3) + "...";
        }

        private void ShfaqParapamjenEPrintimit()
        {
            PrintDocument dokumenti = new PrintDocument();
            dokumenti.DocumentName = "Faturë Shitje";
            dokumenti.PrintPage += Dokumenti_PrintPage;

            PrintPreviewDialog parapamja = new PrintPreviewDialog();
            parapamja.Document = dokumenti;
            parapamja.Width = 900;
            parapamja.Height = 700;
            parapamja.StartPosition = FormStartPosition.CenterScreen;
            parapamja.ShowDialog();
        }

        private void Dokumenti_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font font = new Font("Consolas", 10);
            Brush brush = Brushes.Black;

            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            float lartesiaRreshtit = font.GetHeight(e.Graphics) + 3;

            string[] rreshtat = tekstiFaturesPerPrintim.Split('\n');

            foreach (string rresht in rreshtat)
            {
                e.Graphics.DrawString(rresht.TrimEnd('\r'), font, brush, x, y);
                y += lartesiaRreshtit;
            }
        }
    }
}