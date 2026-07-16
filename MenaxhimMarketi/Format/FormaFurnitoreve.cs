using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MenaxhimMarketi.Modelet;
using MenaxhimMarketi.TeDhenat;
using MenaxhimMarketi.Sherbimet;

namespace MenaxhimMarketi.Format
{
    public class FormaFurnitoreve : UserControl
    {
        private TextBox txtEmri;
        private TextBox txtTelefoni;
        private TextBox txtEmail;
        private TextBox txtNipt;
        private TextBox txtAdresa;
        private TextBox txtKerko;

        private Button btnRuaj;
        private Button btnFshi;
        private Button btnPastro;

        private DataGridView tabelaFurnitoreve;

        private int furnitorIdAktual = 0;

        public FormaFurnitoreve()
        {
            NdertoFormen();
            NgarkoFurnitoret();
        }

        private void NdertoFormen()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 247, 250);

            Panel panelForma = new Panel();
            panelForma.Left = 30;
            panelForma.Top = 30;
            panelForma.Width = 380;
            panelForma.Height = 620;
            panelForma.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            panelForma.BackColor = Color.White;
            panelForma.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelForma);

            Label lblTitulli = new Label();
            lblTitulli.Text = "Të dhënat e furnitorit";
            lblTitulli.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulli.ForeColor = Color.FromArgb(35, 47, 62);
            lblTitulli.AutoSize = true;
            lblTitulli.Left = 20;
            lblTitulli.Top = 20;
            panelForma.Controls.Add(lblTitulli);

            Label lblEmri = new Label();
            lblEmri.Text = "Emri i furnitorit";
            lblEmri.Font = new Font("Segoe UI", 10);
            lblEmri.Left = 20;
            lblEmri.Top = 80;
            lblEmri.AutoSize = true;
            panelForma.Controls.Add(lblEmri);

            txtEmri = new TextBox();
            txtEmri.Font = new Font("Segoe UI", 10);
            txtEmri.Left = 20;
            txtEmri.Top = 105;
            txtEmri.Width = 330;
            panelForma.Controls.Add(txtEmri);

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

            Label lblNipt = new Label();
            lblNipt.Text = "NIPT";
            lblNipt.Font = new Font("Segoe UI", 10);
            lblNipt.Left = 20;
            lblNipt.Top = 275;
            lblNipt.AutoSize = true;
            panelForma.Controls.Add(lblNipt);

            txtNipt = new TextBox();
            txtNipt.Font = new Font("Segoe UI", 10);
            txtNipt.Left = 20;
            txtNipt.Top = 300;
            txtNipt.Width = 330;
            panelForma.Controls.Add(txtNipt);

            Label lblAdresa = new Label();
            lblAdresa.Text = "Adresa";
            lblAdresa.Font = new Font("Segoe UI", 10);
            lblAdresa.Left = 20;
            lblAdresa.Top = 340;
            lblAdresa.AutoSize = true;
            panelForma.Controls.Add(lblAdresa);

            txtAdresa = new TextBox();
            txtAdresa.Font = new Font("Segoe UI", 10);
            txtAdresa.Left = 20;
            txtAdresa.Top = 365;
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
            btnRuaj.Top = 475;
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
            btnFshi.Top = 475;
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
            btnPastro.Top = 475;
            btnPastro.Width = 100;
            btnPastro.Height = 40;
            btnPastro.Cursor = Cursors.Hand;
            btnPastro.Click += BtnPastro_Click;
            panelForma.Controls.Add(btnPastro);

            Label lblInfo = new Label();
            lblInfo.Text = "Zgjidh një furnitor nga tabela për ta modifikuar ose fshirë.";
            lblInfo.Font = new Font("Segoe UI", 9, FontStyle.Italic);
            lblInfo.ForeColor = Color.Gray;
            lblInfo.Left = 20;
            lblInfo.Top = 540;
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
            lblLista.Text = "Lista e furnitorëve";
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

            tabelaFurnitoreve = new DataGridView();
            tabelaFurnitoreve.Left = 20;
            tabelaFurnitoreve.Top = 145;
            tabelaFurnitoreve.Width = panelTabela.Width - 40;
            tabelaFurnitoreve.Height = panelTabela.Height - 175;
            tabelaFurnitoreve.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabelaFurnitoreve.BackgroundColor = Color.White;
            tabelaFurnitoreve.BorderStyle = BorderStyle.None;
            tabelaFurnitoreve.AllowUserToAddRows = false;
            tabelaFurnitoreve.AllowUserToDeleteRows = false;
            tabelaFurnitoreve.ReadOnly = true;
            tabelaFurnitoreve.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelaFurnitoreve.MultiSelect = false;
            tabelaFurnitoreve.AutoGenerateColumns = true;
            tabelaFurnitoreve.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelaFurnitoreve.RowHeadersVisible = false;
            tabelaFurnitoreve.CellClick += TabelaFurnitoreve_CellClick;
            Dizajni.RregulloTabelen(tabelaFurnitoreve);
            panelTabela.Controls.Add(tabelaFurnitoreve);
        }

        private void NgarkoFurnitoret()
        {
            using (var db = new MarketDbContext())
            {
                var furnitoret = db.Furnitoret
                    .Where(f => f.Aktiv == true)
                    .OrderBy(f => f.Emri)
                    .Select(f => new
                    {
                        f.Id,
                        Emri = f.Emri,
                        Telefoni = f.Telefoni,
                        Email = f.Email,
                        Nipt = f.Nipt,
                        Adresa = f.Adresa
                    })
                    .ToList();

                tabelaFurnitoreve.DataSource = null;
                tabelaFurnitoreve.DataSource = furnitoret;

                RregulloKolonat();
            }
        }

        private void KerkoFurnitoret()
        {
            string kerkimi = txtKerko.Text.Trim().ToLower();

            using (var db = new MarketDbContext())
            {
                var furnitoret = db.Furnitoret
                    .Where(f => f.Aktiv == true)
                    .OrderBy(f => f.Emri)
                    .ToList()
                    .Where(f =>
                        f.Emri.ToLower().Contains(kerkimi) ||
                        ((f.Telefoni ?? "").ToLower().Contains(kerkimi)) ||
                        ((f.Email ?? "").ToLower().Contains(kerkimi)) ||
                        ((f.Nipt ?? "").ToLower().Contains(kerkimi)) ||
                        ((f.Adresa ?? "").ToLower().Contains(kerkimi)))
                    .Select(f => new
                    {
                        f.Id,
                        Emri = f.Emri,
                        Telefoni = f.Telefoni,
                        Email = f.Email,
                        Nipt = f.Nipt,
                        Adresa = f.Adresa
                    })
                    .ToList();

                tabelaFurnitoreve.DataSource = null;
                tabelaFurnitoreve.DataSource = furnitoret;

                RregulloKolonat();
            }
        }

        private void RregulloKolonat()
        {
            if (tabelaFurnitoreve.Columns.Count == 0)
                return;

            if (tabelaFurnitoreve.Columns.Contains("Id"))
                tabelaFurnitoreve.Columns["Id"].HeaderText = "ID";

            if (tabelaFurnitoreve.Columns.Contains("Emri"))
                tabelaFurnitoreve.Columns["Emri"].HeaderText = "Emri i furnitorit";

            if (tabelaFurnitoreve.Columns.Contains("Telefoni"))
                tabelaFurnitoreve.Columns["Telefoni"].HeaderText = "Telefoni";

            if (tabelaFurnitoreve.Columns.Contains("Email"))
                tabelaFurnitoreve.Columns["Email"].HeaderText = "Email";

            if (tabelaFurnitoreve.Columns.Contains("Nipt"))
                tabelaFurnitoreve.Columns["Nipt"].HeaderText = "NIPT";

            if (tabelaFurnitoreve.Columns.Contains("Adresa"))
                tabelaFurnitoreve.Columns["Adresa"].HeaderText = "Adresa";
        }

        private void BtnRuaj_Click(object sender, EventArgs e)
        {
            string emri = txtEmri.Text.Trim();
            string telefoni = txtTelefoni.Text.Trim();
            string email = txtEmail.Text.Trim();
            string nipt = txtNipt.Text.Trim();
            string adresa = txtAdresa.Text.Trim();

            if (emri == "")
            {
                MessageBox.Show("Ju lutem shkruani emrin e furnitorit.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new MarketDbContext())
            {
                bool ekziston = db.Furnitoret.Any(f =>
                    f.Emri == emri &&
                    f.Aktiv == true &&
                    f.Id != furnitorIdAktual);

                if (ekziston)
                {
                    MessageBox.Show("Ky furnitor ekziston tashmë.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (furnitorIdAktual == 0)
                {
                    Furnitor furnitor = new Furnitor
                    {
                        Emri = emri,
                        Telefoni = telefoni,
                        Email = email,
                        Nipt = nipt,
                        Adresa = adresa,
                        Aktiv = true
                    };

                    db.Furnitoret.Add(furnitor);
                    db.SaveChanges();

                    MessageBox.Show("Furnitori u shtua me sukses.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var furnitor = db.Furnitoret.Find(furnitorIdAktual);

                    if (furnitor == null)
                    {
                        MessageBox.Show("Furnitori nuk u gjet.", "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    furnitor.Emri = emri;
                    furnitor.Telefoni = telefoni;
                    furnitor.Email = email;
                    furnitor.Nipt = nipt;
                    furnitor.Adresa = adresa;

                    db.SaveChanges();

                    MessageBox.Show("Furnitori u modifikua me sukses.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            PastroFormen();
            NgarkoFurnitoret();
        }

        private void BtnFshi_Click(object sender, EventArgs e)
        {
            if (furnitorIdAktual == 0)
            {
                MessageBox.Show("Ju lutem zgjidhni një furnitor nga tabela.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Jeni i sigurt që doni ta fshini këtë furnitor?",
                "Konfirmim",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            using (var db = new MarketDbContext())
            {
                var furnitor = db.Furnitoret.Find(furnitorIdAktual);

                if (furnitor == null)
                {
                    MessageBox.Show("Furnitori nuk u gjet.", "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                furnitor.Aktiv = false;
                db.SaveChanges();

                MessageBox.Show("Furnitori u fshi me sukses.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            PastroFormen();
            NgarkoFurnitoret();
        }

        private void BtnPastro_Click(object sender, EventArgs e)
        {
            PastroFormen();
        }

        private void TxtKerko_TextChanged(object sender, EventArgs e)
        {
            KerkoFurnitoret();
        }

        private void TabelaFurnitoreve_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow rreshti = tabelaFurnitoreve.Rows[e.RowIndex];

            furnitorIdAktual = Convert.ToInt32(rreshti.Cells["Id"].Value);

            txtEmri.Text = rreshti.Cells["Emri"].Value == null ? "" : rreshti.Cells["Emri"].Value.ToString();
            txtTelefoni.Text = rreshti.Cells["Telefoni"].Value == null ? "" : rreshti.Cells["Telefoni"].Value.ToString();
            txtEmail.Text = rreshti.Cells["Email"].Value == null ? "" : rreshti.Cells["Email"].Value.ToString();
            txtNipt.Text = rreshti.Cells["Nipt"].Value == null ? "" : rreshti.Cells["Nipt"].Value.ToString();
            txtAdresa.Text = rreshti.Cells["Adresa"].Value == null ? "" : rreshti.Cells["Adresa"].Value.ToString();
        }

        private void PastroFormen()
        {
            furnitorIdAktual = 0;

            txtEmri.Clear();
            txtTelefoni.Clear();
            txtEmail.Clear();
            txtNipt.Clear();
            txtAdresa.Clear();
            txtKerko.Clear();

            txtEmri.Focus();
        }
    }
}