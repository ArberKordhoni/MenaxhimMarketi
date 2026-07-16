using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MenaxhimMarketi.Modelet;
using MenaxhimMarketi.TeDhenat;
using MenaxhimMarketi.Sherbimet;

namespace MenaxhimMarketi.Format
{
    public class FormaKategorive : UserControl
    {
        private TextBox txtEmri;
        private TextBox txtPershkrimi;
        private TextBox txtKerko;
        private Button btnRuaj;
        private Button btnFshi;
        private Button btnPastro;
        private DataGridView tabelaKategorive;

        private int kategoriIdAktual = 0;

        public FormaKategorive()
        {
            NdertoFormen();
            NgarkoKategorite();
        }

        private void NdertoFormen()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 247, 250);

            Panel panelForma = new Panel();
            panelForma.Left = 30;
            panelForma.Top = 30;
            panelForma.Width = 360;
            panelForma.Height = 430;
            panelForma.BackColor = Color.White;
            panelForma.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelForma);

            Label lblTitulli = new Label();
            lblTitulli.Text = "Të dhënat e kategorisë";
            lblTitulli.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulli.ForeColor = Color.FromArgb(35, 47, 62);
            lblTitulli.AutoSize = true;
            lblTitulli.Left = 20;
            lblTitulli.Top = 20;
            panelForma.Controls.Add(lblTitulli);

            Label lblEmri = new Label();
            lblEmri.Text = "Emri i kategorisë";
            lblEmri.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblEmri.ForeColor = Color.FromArgb(80, 80, 80);
            lblEmri.AutoSize = true;
            lblEmri.Left = 20;
            lblEmri.Top = 80;
            panelForma.Controls.Add(lblEmri);

            txtEmri = new TextBox();
            txtEmri.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            txtEmri.Left = 20;
            txtEmri.Top = 105;
            txtEmri.Width = 310;
            txtEmri.Height = 32;
            panelForma.Controls.Add(txtEmri);

            Label lblPershkrimi = new Label();
            lblPershkrimi.Text = "Përshkrimi";
            lblPershkrimi.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblPershkrimi.ForeColor = Color.FromArgb(80, 80, 80);
            lblPershkrimi.AutoSize = true;
            lblPershkrimi.Left = 20;
            lblPershkrimi.Top = 155;
            panelForma.Controls.Add(lblPershkrimi);

            txtPershkrimi = new TextBox();
            txtPershkrimi.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            txtPershkrimi.Left = 20;
            txtPershkrimi.Top = 180;
            txtPershkrimi.Width = 310;
            txtPershkrimi.Height = 90;
            txtPershkrimi.Multiline = true;
            panelForma.Controls.Add(txtPershkrimi);

            btnRuaj = new Button();
            btnRuaj.Text = "Ruaj";
            btnRuaj.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnRuaj.BackColor = Color.FromArgb(0, 120, 215);
            btnRuaj.ForeColor = Color.White;
            btnRuaj.FlatStyle = FlatStyle.Flat;
            btnRuaj.FlatAppearance.BorderSize = 0;
            btnRuaj.Left = 20;
            btnRuaj.Top = 300;
            btnRuaj.Width = 95;
            btnRuaj.Height = 40;
            btnRuaj.Cursor = Cursors.Hand;
            btnRuaj.Click += BtnRuaj_Click;
            panelForma.Controls.Add(btnRuaj);

            btnFshi = new Button();
            btnFshi.Text = "Fshi";
            btnFshi.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnFshi.BackColor = Color.FromArgb(220, 53, 69);
            btnFshi.ForeColor = Color.White;
            btnFshi.FlatStyle = FlatStyle.Flat;
            btnFshi.FlatAppearance.BorderSize = 0;
            btnFshi.Left = 125;
            btnFshi.Top = 300;
            btnFshi.Width = 95;
            btnFshi.Height = 40;
            btnFshi.Cursor = Cursors.Hand;
            btnFshi.Click += BtnFshi_Click;
            panelForma.Controls.Add(btnFshi);

            btnPastro = new Button();
            btnPastro.Text = "Pastro";
            btnPastro.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnPastro.BackColor = Color.FromArgb(108, 117, 125);
            btnPastro.ForeColor = Color.White;
            btnPastro.FlatStyle = FlatStyle.Flat;
            btnPastro.FlatAppearance.BorderSize = 0;
            btnPastro.Left = 230;
            btnPastro.Top = 300;
            btnPastro.Width = 100;
            btnPastro.Height = 40;
            btnPastro.Cursor = Cursors.Hand;
            btnPastro.Click += BtnPastro_Click;
            panelForma.Controls.Add(btnPastro);

            Label lblInfo = new Label();
            lblInfo.Text = "Zgjidh një kategori nga tabela për ta modifikuar ose fshirë.";
            lblInfo.Font = new Font("Segoe UI", 9, FontStyle.Italic);
            lblInfo.ForeColor = Color.Gray;
            lblInfo.AutoSize = false;
            lblInfo.Left = 20;
            lblInfo.Top = 360;
            lblInfo.Width = 310;
            lblInfo.Height = 45;
            panelForma.Controls.Add(lblInfo);

            Panel panelTabela = new Panel();
            panelTabela.Left = 420;
            panelTabela.Top = 30;
            panelTabela.Width = 780;
            panelTabela.Height = 540;
            panelTabela.BackColor = Color.White;
            panelTabela.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelTabela);

            Label lblLista = new Label();
            lblLista.Text = "Lista e kategorive";
            lblLista.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblLista.ForeColor = Color.FromArgb(35, 47, 62);
            lblLista.AutoSize = true;
            lblLista.Left = 20;
            lblLista.Top = 20;
            panelTabela.Controls.Add(lblLista);

            Label lblKerko = new Label();
            lblKerko.Text = "Kërko";
            lblKerko.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblKerko.ForeColor = Color.FromArgb(80, 80, 80);
            lblKerko.AutoSize = true;
            lblKerko.Left = 20;
            lblKerko.Top = 70;
            panelTabela.Controls.Add(lblKerko);

            txtKerko = new TextBox();
            txtKerko.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            txtKerko.Left = 20;
            txtKerko.Top = 95;
            txtKerko.Width = 350;
            txtKerko.Height = 32;
            txtKerko.TextChanged += TxtKerko_TextChanged;
            panelTabela.Controls.Add(txtKerko);

            tabelaKategorive = new DataGridView();
            tabelaKategorive.Left = 20;
            tabelaKategorive.Top = 145;
            tabelaKategorive.Width = 735;
            tabelaKategorive.Height = 365;
            tabelaKategorive.BackgroundColor = Color.White;
            tabelaKategorive.BorderStyle = BorderStyle.None;
            tabelaKategorive.AllowUserToAddRows = false;
            tabelaKategorive.AllowUserToDeleteRows = false;
            tabelaKategorive.ReadOnly = true;
            tabelaKategorive.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelaKategorive.MultiSelect = false;
            tabelaKategorive.AutoGenerateColumns = true;
            tabelaKategorive.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelaKategorive.RowHeadersVisible = false;
            tabelaKategorive.CellClick += TabelaKategorive_CellClick;
            Dizajni.RregulloTabelen(tabelaKategorive);
            panelTabela.Controls.Add(tabelaKategorive);
        }

        private void NgarkoKategorite()
        {
            using (var db = new MarketDbContext())
            {
                var kategorite = db.Kategorite
                    .Where(k => k.Aktiv == true)
                    .OrderBy(k => k.Emri)
                    .ToList()
                    .Select(k => new
                    {
                        Id = k.Id,
                        Emri = k.Emri,
                        Pershkrimi = k.Pershkrimi ?? ""
                    })
                    .ToList();

                tabelaKategorive.DataSource = null;
                tabelaKategorive.DataSource = kategorite;

                RregulloKolonat();
            }
        }
        private void RregulloKolonat()
        {
            if (tabelaKategorive.Columns.Count == 0)
                return;

            if (tabelaKategorive.Columns.Contains("Id"))
            {
                tabelaKategorive.Columns["Id"].HeaderText = "ID";
            }

            if (tabelaKategorive.Columns.Contains("Emri"))
            {
                tabelaKategorive.Columns["Emri"].HeaderText = "Emri i kategorisë";
            }

            if (tabelaKategorive.Columns.Contains("Pershkrimi"))
            {
                tabelaKategorive.Columns["Pershkrimi"].HeaderText = "Përshkrimi";
            }
        }

        private void KerkoKategorite()
        {
            string kerkimi = txtKerko.Text.Trim().ToLower();

            using (var db = new MarketDbContext())
            {
                var kategorite = db.Kategorite
                    .Where(k => k.Aktiv == true)
                    .OrderBy(k => k.Emri)
                    .ToList()
                    .Where(k =>
                        k.Emri.ToLower().Contains(kerkimi) ||
                        ((k.Pershkrimi ?? "").ToLower().Contains(kerkimi)))
                    .Select(k => new
                    {
                        Id = k.Id,
                        Emri = k.Emri,
                        Pershkrimi = k.Pershkrimi ?? ""
                    })
                    .ToList();

                tabelaKategorive.DataSource = null;
                tabelaKategorive.DataSource = kategorite;

                RregulloKolonat();
            }
        }

        private void BtnRuaj_Click(object sender, EventArgs e)
        {
            string emri = txtEmri.Text.Trim();
            string pershkrimi = txtPershkrimi.Text.Trim();

            if (emri == "")
            {
                MessageBox.Show("Ju lutem shkruani emrin e kategorisë.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new MarketDbContext())
            {
                bool ekziston = db.Kategorite.Any(k =>
                    k.Emri == emri &&
                    k.Aktiv == true &&
                    k.Id != kategoriIdAktual);

                if (ekziston)
                {
                    MessageBox.Show("Kjo kategori ekziston tashmë.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (kategoriIdAktual == 0)
                {
                    Kategori kategori = new Kategori
                    {
                        Emri = emri,
                        Pershkrimi = pershkrimi,
                        Aktiv = true
                    };

                    db.Kategorite.Add(kategori);
                    db.SaveChanges();

                    MessageBox.Show("Kategoria u shtua me sukses.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var kategori = db.Kategorite.Find(kategoriIdAktual);

                    if (kategori == null)
                    {
                        MessageBox.Show("Kategoria nuk u gjet.", "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    kategori.Emri = emri;
                    kategori.Pershkrimi = pershkrimi;

                    db.SaveChanges();

                    MessageBox.Show("Kategoria u modifikua me sukses.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            PastroFormen();
            NgarkoKategorite();
        }

        private void BtnFshi_Click(object sender, EventArgs e)
        {
            if (kategoriIdAktual == 0)
            {
                MessageBox.Show("Ju lutem zgjidhni një kategori nga tabela.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Jeni i sigurt që doni ta fshini këtë kategori?",
                "Konfirmim",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            using (var db = new MarketDbContext())
            {
                var kategori = db.Kategorite.Find(kategoriIdAktual);

                if (kategori == null)
                {
                    MessageBox.Show("Kategoria nuk u gjet.", "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                kategori.Aktiv = false;
                db.SaveChanges();

                MessageBox.Show("Kategoria u fshi me sukses.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            PastroFormen();
            NgarkoKategorite();
        }

        private void BtnPastro_Click(object sender, EventArgs e)
        {
            PastroFormen();
        }

        private void TxtKerko_TextChanged(object sender, EventArgs e)
        {
            KerkoKategorite();
        }

        private void TabelaKategorive_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow rreshti = tabelaKategorive.Rows[e.RowIndex];

            kategoriIdAktual = Convert.ToInt32(rreshti.Cells["Id"].Value);
            txtEmri.Text = rreshti.Cells["Emri"].Value.ToString();
            txtPershkrimi.Text = rreshti.Cells["Pershkrimi"].Value == null
                ? ""
                : rreshti.Cells["Pershkrimi"].Value.ToString();
        }

        private void PastroFormen()
        {
            kategoriIdAktual = 0;
            txtEmri.Clear();
            txtPershkrimi.Clear();
            txtKerko.Clear();
            txtEmri.Focus();
        }
    }
}