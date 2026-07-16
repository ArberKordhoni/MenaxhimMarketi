using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MenaxhimMarketi.Modelet;
using MenaxhimMarketi.Sherbimet;
using MenaxhimMarketi.TeDhenat;
using MenaxhimMarketi.Sherbimet;

namespace MenaxhimMarketi.Format
{
    public class FormaBlerjeve : UserControl
    {
        private ComboBox cmbFurnitori;
        private ComboBox cmbProdukti;
        private NumericUpDown numSasia;
        private NumericUpDown numCmimiBlerjes;

        private Button btnShtoProdukt;
        private Button btnHiqProdukt;
        private Button btnRuajFaturen;
        private Button btnPastro;

        private DataGridView tabelaArtikujve;
        private Label lblTotali;

        private List<RreshtBlerje> artikujt = new List<RreshtBlerje>();

        private class RreshtBlerje
        {
            public int ProduktId { get; set; }

            public string Produkti { get; set; }

            public int Sasia { get; set; }

            public decimal CmimiBlerjes { get; set; }

            public decimal Totali { get; set; }
        }

        public FormaBlerjeve()
        {
            NdertoFormen();
            NgarkoFurnitoret();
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
            panelForma.Width = 390;
            panelForma.Height = 560;
            panelForma.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            panelForma.BackColor = Color.White;
            panelForma.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelForma);

            Label lblTitulli = new Label();
            lblTitulli.Text = "Faturë blerje";
            lblTitulli.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulli.ForeColor = Color.FromArgb(35, 47, 62);
            lblTitulli.Left = 20;
            lblTitulli.Top = 20;
            lblTitulli.AutoSize = true;
            panelForma.Controls.Add(lblTitulli);

            Label lblFurnitori = new Label();
            lblFurnitori.Text = "Furnitori";
            lblFurnitori.Font = new Font("Segoe UI", 10);
            lblFurnitori.Left = 20;
            lblFurnitori.Top = 80;
            lblFurnitori.AutoSize = true;
            panelForma.Controls.Add(lblFurnitori);

            cmbFurnitori = new ComboBox();
            cmbFurnitori.Font = new Font("Segoe UI", 10);
            cmbFurnitori.Left = 20;
            cmbFurnitori.Top = 105;
            cmbFurnitori.Width = 340;
            cmbFurnitori.DropDownStyle = ComboBoxStyle.DropDownList;
            panelForma.Controls.Add(cmbFurnitori);

            Label lblProdukti = new Label();
            lblProdukti.Text = "Produkti";
            lblProdukti.Font = new Font("Segoe UI", 10);
            lblProdukti.Left = 20;
            lblProdukti.Top = 150;
            lblProdukti.AutoSize = true;
            panelForma.Controls.Add(lblProdukti);

            cmbProdukti = new ComboBox();
            cmbProdukti.Font = new Font("Segoe UI", 10);
            cmbProdukti.Left = 20;
            cmbProdukti.Top = 175;
            cmbProdukti.Width = 340;
            cmbProdukti.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProdukti.SelectedIndexChanged += CmbProdukti_SelectedIndexChanged;
            panelForma.Controls.Add(cmbProdukti);

            Label lblSasia = new Label();
            lblSasia.Text = "Sasia";
            lblSasia.Font = new Font("Segoe UI", 10);
            lblSasia.Left = 20;
            lblSasia.Top = 220;
            lblSasia.AutoSize = true;
            panelForma.Controls.Add(lblSasia);

            numSasia = new NumericUpDown();
            numSasia.Font = new Font("Segoe UI", 10);
            numSasia.Left = 20;
            numSasia.Top = 245;
            numSasia.Width = 150;
            numSasia.Minimum = 1;
            numSasia.Maximum = 1000000;
            numSasia.Value = 1;
            panelForma.Controls.Add(numSasia);

            Label lblCmimi = new Label();
            lblCmimi.Text = "Çmimi i blerjes";
            lblCmimi.Font = new Font("Segoe UI", 10);
            lblCmimi.Left = 200;
            lblCmimi.Top = 220;
            lblCmimi.AutoSize = true;
            panelForma.Controls.Add(lblCmimi);

            numCmimiBlerjes = new NumericUpDown();
            numCmimiBlerjes.Font = new Font("Segoe UI", 10);
            numCmimiBlerjes.Left = 200;
            numCmimiBlerjes.Top = 245;
            numCmimiBlerjes.Width = 160;
            numCmimiBlerjes.DecimalPlaces = 2;
            numCmimiBlerjes.Maximum = 10000000;
            panelForma.Controls.Add(numCmimiBlerjes);

            btnShtoProdukt = new Button();
            btnShtoProdukt.Text = "Shto në faturë";
            btnShtoProdukt.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnShtoProdukt.BackColor = Color.FromArgb(0, 120, 215);
            btnShtoProdukt.ForeColor = Color.White;
            btnShtoProdukt.FlatStyle = FlatStyle.Flat;
            btnShtoProdukt.FlatAppearance.BorderSize = 0;
            btnShtoProdukt.Left = 20;
            btnShtoProdukt.Top = 305;
            btnShtoProdukt.Width = 160;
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
            btnHiqProdukt.Left = 200;
            btnHiqProdukt.Top = 305;
            btnHiqProdukt.Width = 160;
            btnHiqProdukt.Height = 42;
            btnHiqProdukt.Cursor = Cursors.Hand;
            btnHiqProdukt.Click += BtnHiqProdukt_Click;
            panelForma.Controls.Add(btnHiqProdukt);

            lblTotali = new Label();
            lblTotali.Text = "Totali: 0.00 Lekë";
            lblTotali.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTotali.ForeColor = Color.FromArgb(35, 47, 62);
            lblTotali.Left = 20;
            lblTotali.Top = 385;
            lblTotali.Width = 340;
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
            btnRuajFaturen.Top = 455;
            btnRuajFaturen.Width = 160;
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
            btnPastro.Left = 200;
            btnPastro.Top = 455;
            btnPastro.Width = 160;
            btnPastro.Height = 42;
            btnPastro.Cursor = Cursors.Hand;
            btnPastro.Click += BtnPastro_Click;
            panelForma.Controls.Add(btnPastro);

            Panel panelTabela = new Panel();
            panelTabela.Left = 450;
            panelTabela.Top = 30;
            panelTabela.Width = this.Width - 500;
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

        private void NgarkoFurnitoret()
        {
            using (var db = new MarketDbContext())
            {
                var furnitoret = db.Furnitoret
                    .Where(f => f.Aktiv == true)
                    .OrderBy(f => f.Emri)
                    .ToList();

                cmbFurnitori.DataSource = furnitoret;
                cmbFurnitori.DisplayMember = "Emri";
                cmbFurnitori.ValueMember = "Id";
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
                numCmimiBlerjes.Value = produkt.CmimiBlerjes;
            }
        }

        private void BtnShtoProdukt_Click(object sender, EventArgs e)
        {
            if (cmbProdukti.SelectedItem == null)
            {
                MessageBox.Show("Ju lutem zgjidhni produktin.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numCmimiBlerjes.Value <= 0)
            {
                MessageBox.Show("Çmimi i blerjes duhet të jetë më i madh se zero.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Produkt produkt = cmbProdukti.SelectedItem as Produkt;

            if (produkt == null)
                return;

            int sasia = Convert.ToInt32(numSasia.Value);
            decimal cmimi = numCmimiBlerjes.Value;
            decimal totali = sasia * cmimi;

            var ekzistues = artikujt.FirstOrDefault(a => a.ProduktId == produkt.Id);

            if (ekzistues != null)
            {
                ekzistues.Sasia += sasia;
                ekzistues.CmimiBlerjes = cmimi;
                ekzistues.Totali = ekzistues.Sasia * ekzistues.CmimiBlerjes;
            }
            else
            {
                artikujt.Add(new RreshtBlerje
                {
                    ProduktId = produkt.Id,
                    Produkti = produkt.Emri,
                    Sasia = sasia,
                    CmimiBlerjes = cmimi,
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
            if (cmbFurnitori.SelectedValue == null)
            {
                MessageBox.Show("Ju lutem zgjidhni furnitorin.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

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

            int furnitorId = Convert.ToInt32(cmbFurnitori.SelectedValue);
            decimal totaliFatures = artikujt.Sum(a => a.Totali);

            using (var db = new MarketDbContext())
            {
                using (var transaksioni = db.Database.BeginTransaction())
                {
                    try
                    {
                        FatureBlerje fatura = new FatureBlerje
                        {
                            NumriFatures = "FB-" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                            DataBlerjes = DateTime.Now,
                            FurnitorId = furnitorId,
                            PerdoruesId = Sesioni.PerdoruesiAktual.Id,
                            Totali = totaliFatures
                        };

                        db.FaturatBlerjes.Add(fatura);
                        db.SaveChanges();

                        foreach (var item in artikujt)
                        {
                            ArtikullFatureBlerje artikull = new ArtikullFatureBlerje
                            {
                                FatureBlerjeId = fatura.Id,
                                ProduktId = item.ProduktId,
                                Sasia = item.Sasia,
                                CmimiBlerjesNjesi = item.CmimiBlerjes,
                                Totali = item.Totali
                            };

                            db.ArtikujtFaturaveTeBlerjes.Add(artikull);

                            var produkt = db.Produktet.Find(item.ProduktId);

                            if (produkt == null)
                                throw new Exception("Produkti nuk u gjet.");

                            produkt.SasiaNeStok += item.Sasia;
                            produkt.CmimiBlerjes = item.CmimiBlerjes;
                        }

                        db.SaveChanges();
                        transaksioni.Commit();

                        MessageBox.Show("Fatura e blerjes u ruajt me sukses dhe stoku u përditësua.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

        private void RifreskoTabelen()
        {
            tabelaArtikujve.DataSource = null;
            tabelaArtikujve.DataSource = artikujt
                .Select(a => new
                {
                    a.ProduktId,
                    Produkti = a.Produkti,
                    Sasia = a.Sasia,
                    CmimiBlerjes = a.CmimiBlerjes,
                    Totali = a.Totali
                })
                .ToList();

            if (tabelaArtikujve.Columns.Contains("ProduktId"))
                tabelaArtikujve.Columns["ProduktId"].HeaderText = "ID Produkti";

            if (tabelaArtikujve.Columns.Contains("Produkti"))
                tabelaArtikujve.Columns["Produkti"].HeaderText = "Produkti";

            if (tabelaArtikujve.Columns.Contains("Sasia"))
                tabelaArtikujve.Columns["Sasia"].HeaderText = "Sasia";

            if (tabelaArtikujve.Columns.Contains("CmimiBlerjes"))
                tabelaArtikujve.Columns["CmimiBlerjes"].HeaderText = "Çmimi i blerjes";

            if (tabelaArtikujve.Columns.Contains("Totali"))
                tabelaArtikujve.Columns["Totali"].HeaderText = "Totali";

            decimal totali = artikujt.Sum(a => a.Totali);
            lblTotali.Text = "Totali: " + totali.ToString("0.00") + " Lekë";
        }

        private void PastroFormen()
        {
            artikujt.Clear();

            if (cmbFurnitori.Items.Count > 0)
                cmbFurnitori.SelectedIndex = 0;

            if (cmbProdukti.Items.Count > 0)
                cmbProdukti.SelectedIndex = 0;

            numSasia.Value = 1;
            numCmimiBlerjes.Value = 0;

            RifreskoTabelen();
            NgarkoProduktet();
        }
    }
}