using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MenaxhimMarketi.Modelet;
using MenaxhimMarketi.TeDhenat;
using MenaxhimMarketi.Sherbimet;

namespace MenaxhimMarketi.Format
{
    public class FormaProdukteve : UserControl
    {
        private TextBox txtEmri;
        private TextBox txtBarkodi;
        private ComboBox cmbKategoria;
        private NumericUpDown numCmimiBlerjes;
        private NumericUpDown numCmimiShitjes;
        private NumericUpDown numSasiaNeStok;
        private NumericUpDown numSasiaMinimale;
        private TextBox txtKerko;

        private Button btnRuaj;
        private Button btnFshi;
        private Button btnPastro;

        private DataGridView tabelaProdukteve;

        private int produktIdAktual = 0;

        public FormaProdukteve()
        {
            NdertoFormen();
            NgarkoKategorite();
            NgarkoProduktet();
        }

        private void NdertoFormen()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 247, 250);

            Panel panelForma = new Panel();
            panelForma.Left = 30;
            panelForma.Top = 30;
            panelForma.Width = 380;
            panelForma.Height = 610;
            panelForma.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            panelForma.BackColor = Color.White;
            panelForma.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelForma);

            Label lblTitulli = new Label();
            lblTitulli.Text = "Të dhënat e produktit";
            lblTitulli.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulli.ForeColor = Color.FromArgb(35, 47, 62);
            lblTitulli.AutoSize = true;
            lblTitulli.Left = 20;
            lblTitulli.Top = 20;
            panelForma.Controls.Add(lblTitulli);

            Label lblEmri = new Label();
            lblEmri.Text = "Emri i produktit";
            lblEmri.Font = new Font("Segoe UI", 10);
            lblEmri.Left = 20;
            lblEmri.Top = 75;
            lblEmri.AutoSize = true;
            panelForma.Controls.Add(lblEmri);

            txtEmri = new TextBox();
            txtEmri.Font = new Font("Segoe UI", 10);
            txtEmri.Left = 20;
            txtEmri.Top = 100;
            txtEmri.Width = 330;
            panelForma.Controls.Add(txtEmri);

            Label lblBarkodi = new Label();
            lblBarkodi.Text = "Barkodi";
            lblBarkodi.Font = new Font("Segoe UI", 10);
            lblBarkodi.Left = 20;
            lblBarkodi.Top = 135;
            lblBarkodi.AutoSize = true;
            panelForma.Controls.Add(lblBarkodi);

            txtBarkodi = new TextBox();
            txtBarkodi.Font = new Font("Segoe UI", 10);
            txtBarkodi.Left = 20;
            txtBarkodi.Top = 160;
            txtBarkodi.Width = 330;
            panelForma.Controls.Add(txtBarkodi);

            Label lblKategoria = new Label();
            lblKategoria.Text = "Kategoria";
            lblKategoria.Font = new Font("Segoe UI", 10);
            lblKategoria.Left = 20;
            lblKategoria.Top = 195;
            lblKategoria.AutoSize = true;
            panelForma.Controls.Add(lblKategoria);

            cmbKategoria = new ComboBox();
            cmbKategoria.Font = new Font("Segoe UI", 10);
            cmbKategoria.Left = 20;
            cmbKategoria.Top = 220;
            cmbKategoria.Width = 330;
            cmbKategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            panelForma.Controls.Add(cmbKategoria);

            Label lblCmimiBlerjes = new Label();
            lblCmimiBlerjes.Text = "Çmimi i blerjes";
            lblCmimiBlerjes.Font = new Font("Segoe UI", 10);
            lblCmimiBlerjes.Left = 20;
            lblCmimiBlerjes.Top = 255;
            lblCmimiBlerjes.AutoSize = true;
            panelForma.Controls.Add(lblCmimiBlerjes);

            numCmimiBlerjes = new NumericUpDown();
            numCmimiBlerjes.Font = new Font("Segoe UI", 10);
            numCmimiBlerjes.Left = 20;
            numCmimiBlerjes.Top = 280;
            numCmimiBlerjes.Width = 150;
            numCmimiBlerjes.DecimalPlaces = 2;
            numCmimiBlerjes.Maximum = 10000000;
            panelForma.Controls.Add(numCmimiBlerjes);

            Label lblCmimiShitjes = new Label();
            lblCmimiShitjes.Text = "Çmimi i shitjes";
            lblCmimiShitjes.Font = new Font("Segoe UI", 10);
            lblCmimiShitjes.Left = 200;
            lblCmimiShitjes.Top = 255;
            lblCmimiShitjes.AutoSize = true;
            panelForma.Controls.Add(lblCmimiShitjes);

            numCmimiShitjes = new NumericUpDown();
            numCmimiShitjes.Font = new Font("Segoe UI", 10);
            numCmimiShitjes.Left = 200;
            numCmimiShitjes.Top = 280;
            numCmimiShitjes.Width = 150;
            numCmimiShitjes.DecimalPlaces = 2;
            numCmimiShitjes.Maximum = 10000000;
            panelForma.Controls.Add(numCmimiShitjes);

            Label lblSasia = new Label();
            lblSasia.Text = "Sasia në stok";
            lblSasia.Font = new Font("Segoe UI", 10);
            lblSasia.Left = 20;
            lblSasia.Top = 320;
            lblSasia.AutoSize = true;
            panelForma.Controls.Add(lblSasia);

            numSasiaNeStok = new NumericUpDown();
            numSasiaNeStok.Font = new Font("Segoe UI", 10);
            numSasiaNeStok.Left = 20;
            numSasiaNeStok.Top = 345;
            numSasiaNeStok.Width = 150;
            numSasiaNeStok.Maximum = 1000000;
            panelForma.Controls.Add(numSasiaNeStok);

            Label lblSasiaMinimale = new Label();
            lblSasiaMinimale.Text = "Sasia minimale";
            lblSasiaMinimale.Font = new Font("Segoe UI", 10);
            lblSasiaMinimale.Left = 200;
            lblSasiaMinimale.Top = 320;
            lblSasiaMinimale.AutoSize = true;
            panelForma.Controls.Add(lblSasiaMinimale);

            numSasiaMinimale = new NumericUpDown();
            numSasiaMinimale.Font = new Font("Segoe UI", 10);
            numSasiaMinimale.Left = 200;
            numSasiaMinimale.Top = 345;
            numSasiaMinimale.Width = 150;
            numSasiaMinimale.Maximum = 1000000;
            numSasiaMinimale.Value = 5;
            panelForma.Controls.Add(numSasiaMinimale);

            btnRuaj = new Button();
            btnRuaj.Text = "Ruaj";
            btnRuaj.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnRuaj.BackColor = Color.FromArgb(0, 120, 215);
            btnRuaj.ForeColor = Color.White;
            btnRuaj.FlatStyle = FlatStyle.Flat;
            btnRuaj.FlatAppearance.BorderSize = 0;
            btnRuaj.Left = 20;
            btnRuaj.Top = 420;
            btnRuaj.Width = 100;
            btnRuaj.Height = 40;
            btnRuaj.Click += BtnRuaj_Click;
            panelForma.Controls.Add(btnRuaj);

            btnFshi = new Button();
            btnFshi.Text = "Fshi";
            btnFshi.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnFshi.BackColor = Color.FromArgb(220, 53, 69);
            btnFshi.ForeColor = Color.White;
            btnFshi.FlatStyle = FlatStyle.Flat;
            btnFshi.FlatAppearance.BorderSize = 0;
            btnFshi.Left = 135;
            btnFshi.Top = 420;
            btnFshi.Width = 100;
            btnFshi.Height = 40;
            btnFshi.Click += BtnFshi_Click;
            panelForma.Controls.Add(btnFshi);

            btnPastro = new Button();
            btnPastro.Text = "Pastro";
            btnPastro.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnPastro.BackColor = Color.FromArgb(108, 117, 125);
            btnPastro.ForeColor = Color.White;
            btnPastro.FlatStyle = FlatStyle.Flat;
            btnPastro.FlatAppearance.BorderSize = 0;
            btnPastro.Left = 250;
            btnPastro.Top = 420;
            btnPastro.Width = 100;
            btnPastro.Height = 40;
            btnPastro.Click += BtnPastro_Click;
            panelForma.Controls.Add(btnPastro);

            Label lblInfo = new Label();
            lblInfo.Text = "Zgjidh një produkt nga tabela për ta modifikuar ose fshirë.";
            lblInfo.Font = new Font("Segoe UI", 9, FontStyle.Italic);
            lblInfo.ForeColor = Color.Gray;
            lblInfo.Left = 20;
            lblInfo.Top = 485;
            lblInfo.Width = 330;
            lblInfo.Height = 60;
            panelForma.Controls.Add(lblInfo);

            Panel panelTabela = new Panel();
            panelTabela.Left = 440;
            panelTabela.Top = 30;
            panelTabela.Width = this.Width - 490;
            panelTabela.Height = this.Height - 80;
            panelTabela.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelTabela.BackColor = Color.White;
            panelTabela.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelTabela);

            Label lblLista = new Label();
            lblLista.Text = "Lista e produkteve";
            lblLista.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblLista.ForeColor = Color.FromArgb(35, 47, 62);
            lblLista.Left = 20;
            lblLista.Top = 20;
            lblLista.AutoSize = true;
            panelTabela.Controls.Add(lblLista);

            Label lblKerko = new Label();
            lblKerko.Text = "Kërko";
            lblKerko.Font = new Font("Segoe UI", 10);
            lblKerko.Left = 20;
            lblKerko.Top = 70;
            lblKerko.AutoSize = true;
            panelTabela.Controls.Add(lblKerko);

            txtKerko = new TextBox();
            txtKerko.Font = new Font("Segoe UI", 10);
            txtKerko.Left = 20;
            txtKerko.Top = 95;
            txtKerko.Width = 360;
            txtKerko.TextChanged += TxtKerko_TextChanged;
            panelTabela.Controls.Add(txtKerko);

            tabelaProdukteve = new DataGridView();
            tabelaProdukteve.Left = 20;
            tabelaProdukteve.Top = 145;
            tabelaProdukteve.Width = panelTabela.Width - 40;
            tabelaProdukteve.Height = panelTabela.Height - 175;
            tabelaProdukteve.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabelaProdukteve.BackgroundColor = Color.White;
            tabelaProdukteve.BorderStyle = BorderStyle.None;
            tabelaProdukteve.AllowUserToAddRows = false;
            tabelaProdukteve.AllowUserToDeleteRows = false;
            tabelaProdukteve.ReadOnly = true;
            tabelaProdukteve.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelaProdukteve.MultiSelect = false;
            tabelaProdukteve.AutoGenerateColumns = true;
            tabelaProdukteve.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelaProdukteve.RowHeadersVisible = false;
            tabelaProdukteve.CellClick += TabelaProdukteve_CellClick;
            Dizajni.RregulloTabelen(tabelaProdukteve);
            panelTabela.Controls.Add(tabelaProdukteve);
        }

        private void NgarkoKategorite()
        {
            using (var db = new MarketDbContext())
            {
                var kategorite = db.Kategorite
                    .Where(k => k.Aktiv == true)
                    .OrderBy(k => k.Emri)
                    .ToList();

                cmbKategoria.DataSource = kategorite;
                cmbKategoria.DisplayMember = "Emri";
                cmbKategoria.ValueMember = "Id";
            }
        }

        private void NgarkoProduktet()
        {
            using (var db = new MarketDbContext())
            {
                var produktet = db.Produktet
                    .Where(p => p.Aktiv == true)
                    .OrderBy(p => p.Emri)
                    .Select(p => new
                    {
                        p.Id,
                        Emri = p.Emri,
                        Barkodi = p.Barkodi,
                        Kategoria = p.Kategoria.Emri,
                        CmimiBlerjes = p.CmimiBlerjes,
                        CmimiShitjes = p.CmimiShitjes,
                        SasiaNeStok = p.SasiaNeStok,
                        SasiaMinimale = p.SasiaMinimale
                    })
                    .ToList();

                tabelaProdukteve.DataSource = null;
                tabelaProdukteve.DataSource = produktet;

                RregulloKolonat();
            }
        }

        private void KerkoProduktet()
        {
            string kerkimi = txtKerko.Text.Trim().ToLower();

            using (var db = new MarketDbContext())
            {
                var produktet = db.Produktet
                    .Where(p => p.Aktiv == true)
                    .OrderBy(p => p.Emri)
                    .Select(p => new
                    {
                        p.Id,
                        Emri = p.Emri,
                        Barkodi = p.Barkodi,
                        Kategoria = p.Kategoria.Emri,
                        CmimiBlerjes = p.CmimiBlerjes,
                        CmimiShitjes = p.CmimiShitjes,
                        SasiaNeStok = p.SasiaNeStok,
                        SasiaMinimale = p.SasiaMinimale
                    })
                    .ToList()
                    .Where(p =>
                        p.Emri.ToLower().Contains(kerkimi) ||
                        ((p.Barkodi ?? "").ToLower().Contains(kerkimi)) ||
                        ((p.Kategoria ?? "").ToLower().Contains(kerkimi)))
                    .ToList();

                tabelaProdukteve.DataSource = null;
                tabelaProdukteve.DataSource = produktet;

                RregulloKolonat();
            }
        }

        private void RregulloKolonat()
        {
            if (tabelaProdukteve.Columns.Count == 0)
                return;

            if (tabelaProdukteve.Columns.Contains("Id"))
                tabelaProdukteve.Columns["Id"].HeaderText = "ID";

            if (tabelaProdukteve.Columns.Contains("Emri"))
                tabelaProdukteve.Columns["Emri"].HeaderText = "Emri i produktit";

            if (tabelaProdukteve.Columns.Contains("Barkodi"))
                tabelaProdukteve.Columns["Barkodi"].HeaderText = "Barkodi";

            if (tabelaProdukteve.Columns.Contains("Kategoria"))
                tabelaProdukteve.Columns["Kategoria"].HeaderText = "Kategoria";

            if (tabelaProdukteve.Columns.Contains("CmimiBlerjes"))
                tabelaProdukteve.Columns["CmimiBlerjes"].HeaderText = "Çmimi i blerjes";

            if (tabelaProdukteve.Columns.Contains("CmimiShitjes"))
                tabelaProdukteve.Columns["CmimiShitjes"].HeaderText = "Çmimi i shitjes";

            if (tabelaProdukteve.Columns.Contains("SasiaNeStok"))
                tabelaProdukteve.Columns["SasiaNeStok"].HeaderText = "Sasia në stok";

            if (tabelaProdukteve.Columns.Contains("SasiaMinimale"))
                tabelaProdukteve.Columns["SasiaMinimale"].HeaderText = "Sasia minimale";
        }

        private void BtnRuaj_Click(object sender, EventArgs e)
        {
            string emri = txtEmri.Text.Trim();
            string barkodi = txtBarkodi.Text.Trim();

            if (emri == "")
            {
                MessageBox.Show("Ju lutem shkruani emrin e produktit.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbKategoria.SelectedValue == null)
            {
                MessageBox.Show("Ju lutem zgjidhni kategorinë e produktit.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numCmimiShitjes.Value < numCmimiBlerjes.Value)
            {
                DialogResult result = MessageBox.Show(
                    "Çmimi i shitjes është më i ulët se çmimi i blerjes. Doni ta ruani gjithsesi?",
                    "Kujdes",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                    return;
            }

            int kategoriId = Convert.ToInt32(cmbKategoria.SelectedValue);

            using (var db = new MarketDbContext())
            {
                bool ekziston = db.Produktet.Any(p =>
                    p.Emri == emri &&
                    p.Aktiv == true &&
                    p.Id != produktIdAktual);

                if (ekziston)
                {
                    MessageBox.Show("Ky produkt ekziston tashmë.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (produktIdAktual == 0)
                {
                    Produkt produkt = new Produkt
                    {
                        Emri = emri,
                        Barkodi = barkodi,
                        KategoriId = kategoriId,
                        CmimiBlerjes = numCmimiBlerjes.Value,
                        CmimiShitjes = numCmimiShitjes.Value,
                        SasiaNeStok = Convert.ToInt32(numSasiaNeStok.Value),
                        SasiaMinimale = Convert.ToInt32(numSasiaMinimale.Value),
                        Aktiv = true,
                        DataKrijimit = DateTime.Now
                    };

                    db.Produktet.Add(produkt);
                    db.SaveChanges();

                    MessageBox.Show("Produkti u shtua me sukses.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var produkt = db.Produktet.Find(produktIdAktual);

                    if (produkt == null)
                    {
                        MessageBox.Show("Produkti nuk u gjet.", "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    produkt.Emri = emri;
                    produkt.Barkodi = barkodi;
                    produkt.KategoriId = kategoriId;
                    produkt.CmimiBlerjes = numCmimiBlerjes.Value;
                    produkt.CmimiShitjes = numCmimiShitjes.Value;
                    produkt.SasiaNeStok = Convert.ToInt32(numSasiaNeStok.Value);
                    produkt.SasiaMinimale = Convert.ToInt32(numSasiaMinimale.Value);

                    db.SaveChanges();

                    MessageBox.Show("Produkti u modifikua me sukses.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            PastroFormen();
            NgarkoProduktet();
        }

        private void BtnFshi_Click(object sender, EventArgs e)
        {
            if (produktIdAktual == 0)
            {
                MessageBox.Show("Ju lutem zgjidhni një produkt nga tabela.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Jeni i sigurt që doni ta fshini këtë produkt?",
                "Konfirmim",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            using (var db = new MarketDbContext())
            {
                var produkt = db.Produktet.Find(produktIdAktual);

                if (produkt == null)
                {
                    MessageBox.Show("Produkti nuk u gjet.", "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                produkt.Aktiv = false;
                db.SaveChanges();

                MessageBox.Show("Produkti u fshi me sukses.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            PastroFormen();
            NgarkoProduktet();
        }

        private void BtnPastro_Click(object sender, EventArgs e)
        {
            PastroFormen();
        }

        private void TxtKerko_TextChanged(object sender, EventArgs e)
        {
            KerkoProduktet();
        }

        private void TabelaProdukteve_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow rreshti = tabelaProdukteve.Rows[e.RowIndex];

            produktIdAktual = Convert.ToInt32(rreshti.Cells["Id"].Value);
            txtEmri.Text = rreshti.Cells["Emri"].Value.ToString();
            txtBarkodi.Text = rreshti.Cells["Barkodi"].Value == null ? "" : rreshti.Cells["Barkodi"].Value.ToString();

            numCmimiBlerjes.Value = Convert.ToDecimal(rreshti.Cells["CmimiBlerjes"].Value);
            numCmimiShitjes.Value = Convert.ToDecimal(rreshti.Cells["CmimiShitjes"].Value);
            numSasiaNeStok.Value = Convert.ToDecimal(rreshti.Cells["SasiaNeStok"].Value);
            numSasiaMinimale.Value = Convert.ToDecimal(rreshti.Cells["SasiaMinimale"].Value);

            string emriKategorise = rreshti.Cells["Kategoria"].Value.ToString();

            for (int i = 0; i < cmbKategoria.Items.Count; i++)
            {
                Kategori kategori = cmbKategoria.Items[i] as Kategori;

                if (kategori != null && kategori.Emri == emriKategorise)
                {
                    cmbKategoria.SelectedIndex = i;
                    break;
                }
            }
        }

        private void PastroFormen()
        {
            produktIdAktual = 0;
            txtEmri.Clear();
            txtBarkodi.Clear();

            if (cmbKategoria.Items.Count > 0)
                cmbKategoria.SelectedIndex = 0;

            numCmimiBlerjes.Value = 0;
            numCmimiShitjes.Value = 0;
            numSasiaNeStok.Value = 0;
            numSasiaMinimale.Value = 5;

            txtKerko.Clear();
            txtEmri.Focus();
        }
    }
}