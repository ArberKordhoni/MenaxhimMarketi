using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MenaxhimMarketi.Modelet;
using MenaxhimMarketi.TeDhenat;
using MenaxhimMarketi.Sherbimet;

namespace MenaxhimMarketi.Format
{
    public class FormaKlienteve : UserControl
    {
        private TextBox txtEmriPlote;
        private TextBox txtTelefoni;
        private TextBox txtEmail;
        private TextBox txtAdresa;
        private TextBox txtKerko;

        private Button btnRuaj;
        private Button btnFshi;
        private Button btnPastro;

        private DataGridView tabelaKlienteve;

        private int klientIdAktual = 0;

        public FormaKlienteve()
        {
            NdertoFormen();
            NgarkoKlientet();
        }

        private void NdertoFormen()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 247, 250);

            Panel panelForma = new Panel();
            panelForma.Left = 30;
            panelForma.Top = 30;
            panelForma.Width = 380;
            panelForma.Height = 560;
            panelForma.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            panelForma.BackColor = Color.White;
            panelForma.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelForma);

            Label lblTitulli = new Label();
            lblTitulli.Text = "Të dhënat e klientit";
            lblTitulli.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulli.ForeColor = Color.FromArgb(35, 47, 62);
            lblTitulli.AutoSize = true;
            lblTitulli.Left = 20;
            lblTitulli.Top = 20;
            panelForma.Controls.Add(lblTitulli);

            Label lblEmri = new Label();
            lblEmri.Text = "Emri i plotë";
            lblEmri.Font = new Font("Segoe UI", 10);
            lblEmri.Left = 20;
            lblEmri.Top = 80;
            lblEmri.AutoSize = true;
            panelForma.Controls.Add(lblEmri);

            txtEmriPlote = new TextBox();
            txtEmriPlote.Font = new Font("Segoe UI", 10);
            txtEmriPlote.Left = 20;
            txtEmriPlote.Top = 105;
            txtEmriPlote.Width = 330;
            panelForma.Controls.Add(txtEmriPlote);

            Label lblTelefoni = new Label();
            lblTelefoni.Text = "Telefoni";
            lblTelefoni.Font = new Font("Segoe UI", 10);
            lblTelefoni.Left = 20;
            lblTelefoni.Top = 145;
            lblTelefoni.AutoSize = true;
            panelForma.Controls.Add(lblTelefoni);

            txtTelefoni = new TextBox();
            txtTelefoni.Font = new Font("Segoe UI", 10);
            txtTelefoni.Left = 20;
            txtTelefoni.Top = 170;
            txtTelefoni.Width = 330;
            panelForma.Controls.Add(txtTelefoni);

            Label lblEmail = new Label();
            lblEmail.Text = "Email";
            lblEmail.Font = new Font("Segoe UI", 10);
            lblEmail.Left = 20;
            lblEmail.Top = 210;
            lblEmail.AutoSize = true;
            panelForma.Controls.Add(lblEmail);

            txtEmail = new TextBox();
            txtEmail.Font = new Font("Segoe UI", 10);
            txtEmail.Left = 20;
            txtEmail.Top = 235;
            txtEmail.Width = 330;
            panelForma.Controls.Add(txtEmail);

            Label lblAdresa = new Label();
            lblAdresa.Text = "Adresa";
            lblAdresa.Font = new Font("Segoe UI", 10);
            lblAdresa.Left = 20;
            lblAdresa.Top = 275;
            lblAdresa.AutoSize = true;
            panelForma.Controls.Add(lblAdresa);

            txtAdresa = new TextBox();
            txtAdresa.Font = new Font("Segoe UI", 10);
            txtAdresa.Left = 20;
            txtAdresa.Top = 300;
            txtAdresa.Width = 330;
            txtAdresa.Height = 80;
            txtAdresa.Multiline = true;
            panelForma.Controls.Add(txtAdresa);

            btnRuaj = new Button();
            btnRuaj.Text = "Ruaj";
            btnRuaj.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnRuaj.BackColor = Color.FromArgb(0, 120, 215);
            btnRuaj.ForeColor = Color.White;
            btnRuaj.FlatStyle = FlatStyle.Flat;
            btnRuaj.FlatAppearance.BorderSize = 0;
            btnRuaj.Left = 20;
            btnRuaj.Top = 410;
            btnRuaj.Width = 100;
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
            btnFshi.Left = 135;
            btnFshi.Top = 410;
            btnFshi.Width = 100;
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
            btnPastro.Left = 250;
            btnPastro.Top = 410;
            btnPastro.Width = 100;
            btnPastro.Height = 40;
            btnPastro.Cursor = Cursors.Hand;
            btnPastro.Click += BtnPastro_Click;
            panelForma.Controls.Add(btnPastro);

            Label lblInfo = new Label();
            lblInfo.Text = "Zgjidh një klient nga tabela për ta modifikuar ose fshirë.";
            lblInfo.Font = new Font("Segoe UI", 9, FontStyle.Italic);
            lblInfo.ForeColor = Color.Gray;
            lblInfo.Left = 20;
            lblInfo.Top = 475;
            lblInfo.Width = 330;
            lblInfo.Height = 50;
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
            lblLista.Text = "Lista e klientëve";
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

            tabelaKlienteve = new DataGridView();
            tabelaKlienteve.Left = 20;
            tabelaKlienteve.Top = 145;
            tabelaKlienteve.Width = panelTabela.Width - 40;
            tabelaKlienteve.Height = panelTabela.Height - 175;
            tabelaKlienteve.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabelaKlienteve.BackgroundColor = Color.White;
            tabelaKlienteve.BorderStyle = BorderStyle.None;
            tabelaKlienteve.AllowUserToAddRows = false;
            tabelaKlienteve.AllowUserToDeleteRows = false;
            tabelaKlienteve.ReadOnly = true;
            tabelaKlienteve.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelaKlienteve.MultiSelect = false;
            tabelaKlienteve.AutoGenerateColumns = true;
            tabelaKlienteve.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelaKlienteve.RowHeadersVisible = false;
            tabelaKlienteve.CellClick += TabelaKlienteve_CellClick;
            Dizajni.RregulloTabelen(tabelaKlienteve);
            panelTabela.Controls.Add(tabelaKlienteve);
        }

        private void NgarkoKlientet()
        {
            using (var db = new MarketDbContext())
            {
                var klientet = db.Klientet
                    .Where(k => k.Aktiv == true)
                    .OrderBy(k => k.EmriPlote)
                    .Select(k => new
                    {
                        k.Id,
                        EmriPlote = k.EmriPlote,
                        Telefoni = k.Telefoni,
                        Email = k.Email,
                        Adresa = k.Adresa
                    })
                    .ToList();

                tabelaKlienteve.DataSource = null;
                tabelaKlienteve.DataSource = klientet;

                RregulloKolonat();
            }
        }

        private void KerkoKlientet()
        {
            string kerkimi = txtKerko.Text.Trim().ToLower();

            using (var db = new MarketDbContext())
            {
                var klientet = db.Klientet
                    .Where(k => k.Aktiv == true)
                    .OrderBy(k => k.EmriPlote)
                    .ToList()
                    .Where(k =>
                        k.EmriPlote.ToLower().Contains(kerkimi) ||
                        ((k.Telefoni ?? "").ToLower().Contains(kerkimi)) ||
                        ((k.Email ?? "").ToLower().Contains(kerkimi)) ||
                        ((k.Adresa ?? "").ToLower().Contains(kerkimi)))
                    .Select(k => new
                    {
                        k.Id,
                        EmriPlote = k.EmriPlote,
                        Telefoni = k.Telefoni,
                        Email = k.Email,
                        Adresa = k.Adresa
                    })
                    .ToList();

                tabelaKlienteve.DataSource = null;
                tabelaKlienteve.DataSource = klientet;

                RregulloKolonat();
            }
        }

        private void RregulloKolonat()
        {
            if (tabelaKlienteve.Columns.Count == 0)
                return;

            if (tabelaKlienteve.Columns.Contains("Id"))
                tabelaKlienteve.Columns["Id"].HeaderText = "ID";

            if (tabelaKlienteve.Columns.Contains("EmriPlote"))
                tabelaKlienteve.Columns["EmriPlote"].HeaderText = "Emri i plotë";

            if (tabelaKlienteve.Columns.Contains("Telefoni"))
                tabelaKlienteve.Columns["Telefoni"].HeaderText = "Telefoni";

            if (tabelaKlienteve.Columns.Contains("Email"))
                tabelaKlienteve.Columns["Email"].HeaderText = "Email";

            if (tabelaKlienteve.Columns.Contains("Adresa"))
                tabelaKlienteve.Columns["Adresa"].HeaderText = "Adresa";
        }

        private void BtnRuaj_Click(object sender, EventArgs e)
        {
            string emriPlote = txtEmriPlote.Text.Trim();
            string telefoni = txtTelefoni.Text.Trim();
            string email = txtEmail.Text.Trim();
            string adresa = txtAdresa.Text.Trim();

            if (emriPlote == "")
            {
                MessageBox.Show("Ju lutem shkruani emrin e klientit.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new MarketDbContext())
            {
                if (klientIdAktual == 0)
                {
                    Klient klient = new Klient
                    {
                        EmriPlote = emriPlote,
                        Telefoni = telefoni,
                        Email = email,
                        Adresa = adresa,
                        Aktiv = true
                    };

                    db.Klientet.Add(klient);
                    db.SaveChanges();

                    MessageBox.Show("Klienti u shtua me sukses.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var klient = db.Klientet.Find(klientIdAktual);

                    if (klient == null)
                    {
                        MessageBox.Show("Klienti nuk u gjet.", "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    klient.EmriPlote = emriPlote;
                    klient.Telefoni = telefoni;
                    klient.Email = email;
                    klient.Adresa = adresa;

                    db.SaveChanges();

                    MessageBox.Show("Klienti u modifikua me sukses.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            PastroFormen();
            NgarkoKlientet();
        }

        private void BtnFshi_Click(object sender, EventArgs e)
        {
            if (klientIdAktual == 0)
            {
                MessageBox.Show("Ju lutem zgjidhni një klient nga tabela.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Jeni i sigurt që doni ta fshini këtë klient?",
                "Konfirmim",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            using (var db = new MarketDbContext())
            {
                var klient = db.Klientet.Find(klientIdAktual);

                if (klient == null)
                {
                    MessageBox.Show("Klienti nuk u gjet.", "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                klient.Aktiv = false;
                db.SaveChanges();

                MessageBox.Show("Klienti u fshi me sukses.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            PastroFormen();
            NgarkoKlientet();
        }

        private void BtnPastro_Click(object sender, EventArgs e)
        {
            PastroFormen();
        }

        private void TxtKerko_TextChanged(object sender, EventArgs e)
        {
            KerkoKlientet();
        }

        private void TabelaKlienteve_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow rreshti = tabelaKlienteve.Rows[e.RowIndex];

            klientIdAktual = Convert.ToInt32(rreshti.Cells["Id"].Value);
            txtEmriPlote.Text = rreshti.Cells["EmriPlote"].Value == null ? "" : rreshti.Cells["EmriPlote"].Value.ToString();
            txtTelefoni.Text = rreshti.Cells["Telefoni"].Value == null ? "" : rreshti.Cells["Telefoni"].Value.ToString();
            txtEmail.Text = rreshti.Cells["Email"].Value == null ? "" : rreshti.Cells["Email"].Value.ToString();
            txtAdresa.Text = rreshti.Cells["Adresa"].Value == null ? "" : rreshti.Cells["Adresa"].Value.ToString();
        }

        private void PastroFormen()
        {
            klientIdAktual = 0;
            txtEmriPlote.Clear();
            txtTelefoni.Clear();
            txtEmail.Clear();
            txtAdresa.Clear();
            txtKerko.Clear();
            txtEmriPlote.Focus();
        }
    }
}