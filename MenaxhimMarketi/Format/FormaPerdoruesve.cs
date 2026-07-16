using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MenaxhimMarketi.Modelet;
using MenaxhimMarketi.Sherbimet;
using MenaxhimMarketi.TeDhenat;

namespace MenaxhimMarketi.Format
{
    public class FormaPerdoruesve : UserControl
    {
        private TextBox txtEmriPlote;
        private TextBox txtEmerPerdoruesi;
        private TextBox txtFjalekalimi;
        private ComboBox cmbRoli;
        private TextBox txtKerko;

        private Button btnRuaj;
        private Button btnFshi;
        private Button btnPastro;

        private DataGridView tabelaPerdoruesve;

        private int perdoruesIdAktual = 0;

        public FormaPerdoruesve()
        {
            NdertoFormen();
            NgarkoRolet();
            NgarkoPerdoruesit();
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
            lblTitulli.Text = "Të dhënat e përdoruesit";
            lblTitulli.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulli.ForeColor = Color.FromArgb(35, 47, 62);
            lblTitulli.Left = 20;
            lblTitulli.Top = 20;
            lblTitulli.AutoSize = true;
            panelForma.Controls.Add(lblTitulli);

            Label lblEmriPlote = new Label();
            lblEmriPlote.Text = "Emri i plotë";
            lblEmriPlote.Font = new Font("Segoe UI", 10);
            lblEmriPlote.Left = 20;
            lblEmriPlote.Top = 80;
            lblEmriPlote.AutoSize = true;
            panelForma.Controls.Add(lblEmriPlote);

            txtEmriPlote = new TextBox();
            txtEmriPlote.Font = new Font("Segoe UI", 10);
            txtEmriPlote.Left = 20;
            txtEmriPlote.Top = 105;
            txtEmriPlote.Width = 340;
            panelForma.Controls.Add(txtEmriPlote);

            Label lblEmerPerdoruesi = new Label();
            lblEmerPerdoruesi.Text = "Emër përdoruesi";
            lblEmerPerdoruesi.Font = new Font("Segoe UI", 10);
            lblEmerPerdoruesi.Left = 20;
            lblEmerPerdoruesi.Top = 145;
            lblEmerPerdoruesi.AutoSize = true;
            panelForma.Controls.Add(lblEmerPerdoruesi);

            txtEmerPerdoruesi = new TextBox();
            txtEmerPerdoruesi.Font = new Font("Segoe UI", 10);
            txtEmerPerdoruesi.Left = 20;
            txtEmerPerdoruesi.Top = 170;
            txtEmerPerdoruesi.Width = 340;
            panelForma.Controls.Add(txtEmerPerdoruesi);

            Label lblFjalekalimi = new Label();
            lblFjalekalimi.Text = "Fjalëkalimi";
            lblFjalekalimi.Font = new Font("Segoe UI", 10);
            lblFjalekalimi.Left = 20;
            lblFjalekalimi.Top = 210;
            lblFjalekalimi.AutoSize = true;
            panelForma.Controls.Add(lblFjalekalimi);

            txtFjalekalimi = new TextBox();
            txtFjalekalimi.Font = new Font("Segoe UI", 10);
            txtFjalekalimi.Left = 20;
            txtFjalekalimi.Top = 235;
            txtFjalekalimi.Width = 340;
            txtFjalekalimi.UseSystemPasswordChar = true;
            panelForma.Controls.Add(txtFjalekalimi);

            Label lblInfoFjalekalimi = new Label();
            lblInfoFjalekalimi.Text = "Nëse po modifikoni përdoruesin, lëreni bosh për të mos ndryshuar fjalëkalimin.";
            lblInfoFjalekalimi.Font = new Font("Segoe UI", 8, FontStyle.Italic);
            lblInfoFjalekalimi.ForeColor = Color.Gray;
            lblInfoFjalekalimi.Left = 20;
            lblInfoFjalekalimi.Top = 263;
            lblInfoFjalekalimi.Width = 340;
            lblInfoFjalekalimi.Height = 35;
            panelForma.Controls.Add(lblInfoFjalekalimi);

            Label lblRoli = new Label();
            lblRoli.Text = "Roli";
            lblRoli.Font = new Font("Segoe UI", 10);
            lblRoli.Left = 20;
            lblRoli.Top = 310;
            lblRoli.AutoSize = true;
            panelForma.Controls.Add(lblRoli);

            cmbRoli = new ComboBox();
            cmbRoli.Font = new Font("Segoe UI", 10);
            cmbRoli.Left = 20;
            cmbRoli.Top = 335;
            cmbRoli.Width = 340;
            cmbRoli.DropDownStyle = ComboBoxStyle.DropDownList;
            panelForma.Controls.Add(cmbRoli);

            btnRuaj = new Button();
            btnRuaj.Text = "Ruaj";
            btnRuaj.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnRuaj.BackColor = Color.FromArgb(0, 120, 215);
            btnRuaj.ForeColor = Color.White;
            btnRuaj.FlatStyle = FlatStyle.Flat;
            btnRuaj.FlatAppearance.BorderSize = 0;
            btnRuaj.Left = 20;
            btnRuaj.Top = 400;
            btnRuaj.Width = 105;
            btnRuaj.Height = 42;
            btnRuaj.Cursor = Cursors.Hand;
            btnRuaj.Click += BtnRuaj_Click;
            panelForma.Controls.Add(btnRuaj);

            btnFshi = new Button();
            btnFshi.Text = "Çaktivizo";
            btnFshi.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnFshi.BackColor = Color.FromArgb(220, 53, 69);
            btnFshi.ForeColor = Color.White;
            btnFshi.FlatStyle = FlatStyle.Flat;
            btnFshi.FlatAppearance.BorderSize = 0;
            btnFshi.Left = 135;
            btnFshi.Top = 400;
            btnFshi.Width = 105;
            btnFshi.Height = 42;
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
            btnPastro.Top = 400;
            btnPastro.Width = 110;
            btnPastro.Height = 42;
            btnPastro.Cursor = Cursors.Hand;
            btnPastro.Click += BtnPastro_Click;
            panelForma.Controls.Add(btnPastro);

            Label lblInfo = new Label();
            lblInfo.Text = "Zgjidh një përdorues nga tabela për ta modifikuar ose çaktivizuar.";
            lblInfo.Font = new Font("Segoe UI", 9, FontStyle.Italic);
            lblInfo.ForeColor = Color.Gray;
            lblInfo.Left = 20;
            lblInfo.Top = 470;
            lblInfo.Width = 340;
            lblInfo.Height = 50;
            panelForma.Controls.Add(lblInfo);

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
            lblLista.Text = "Lista e përdoruesve";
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

            tabelaPerdoruesve = new DataGridView();
            tabelaPerdoruesve.Left = 20;
            tabelaPerdoruesve.Top = 145;
            tabelaPerdoruesve.Width = panelTabela.Width - 40;
            tabelaPerdoruesve.Height = panelTabela.Height - 175;
            tabelaPerdoruesve.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabelaPerdoruesve.BackgroundColor = Color.White;
            tabelaPerdoruesve.BorderStyle = BorderStyle.None;
            tabelaPerdoruesve.AllowUserToAddRows = false;
            tabelaPerdoruesve.AllowUserToDeleteRows = false;
            tabelaPerdoruesve.ReadOnly = true;
            tabelaPerdoruesve.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabelaPerdoruesve.MultiSelect = false;
            tabelaPerdoruesve.AutoGenerateColumns = true;
            tabelaPerdoruesve.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabelaPerdoruesve.RowHeadersVisible = false;
            tabelaPerdoruesve.CellClick += TabelaPerdoruesve_CellClick;
            Dizajni.RregulloTabelen(tabelaPerdoruesve);
            panelTabela.Controls.Add(tabelaPerdoruesve);
        }

        private void NgarkoRolet()
        {
            cmbRoli.DataSource = Enum.GetValues(typeof(RoliPerdoruesit));
        }

        private void NgarkoPerdoruesit()
        {
            using (var db = new MarketDbContext())
            {
                var perdoruesit = db.Perdoruesit
                    .OrderByDescending(p => p.Aktiv)
                    .ThenBy(p => p.EmriPlote)
                    .Select(p => new
                    {
                        p.Id,
                        EmriPlote = p.EmriPlote,
                        EmerPerdoruesi = p.EmerPerdoruesi,
                        Roli = p.Roli.ToString(),
                        Gjendja = p.Aktiv ? "Aktiv" : "Jo aktiv",
                        DataKrijimit = p.DataKrijimit
                    })
                    .ToList();

                tabelaPerdoruesve.DataSource = null;
                tabelaPerdoruesve.DataSource = perdoruesit;

                RregulloKolonat();
            }
        }

        private void KerkoPerdoruesit()
        {
            string kerkimi = txtKerko.Text.Trim().ToLower();

            using (var db = new MarketDbContext())
            {
                var perdoruesit = db.Perdoruesit
                    .OrderByDescending(p => p.Aktiv)
                    .ThenBy(p => p.EmriPlote)
                    .ToList()
                    .Where(p =>
                        p.EmriPlote.ToLower().Contains(kerkimi) ||
                        p.EmerPerdoruesi.ToLower().Contains(kerkimi) ||
                        p.Roli.ToString().ToLower().Contains(kerkimi))
                    .Select(p => new
                    {
                        p.Id,
                        EmriPlote = p.EmriPlote,
                        EmerPerdoruesi = p.EmerPerdoruesi,
                        Roli = p.Roli.ToString(),
                        Gjendja = p.Aktiv ? "Aktiv" : "Jo aktiv",
                        DataKrijimit = p.DataKrijimit
                    })
                    .ToList();

                tabelaPerdoruesve.DataSource = null;
                tabelaPerdoruesve.DataSource = perdoruesit;

                RregulloKolonat();
            }
        }

        private void RregulloKolonat()
        {
            if (tabelaPerdoruesve.Columns.Count == 0)
                return;

            if (tabelaPerdoruesve.Columns.Contains("Id"))
                tabelaPerdoruesve.Columns["Id"].HeaderText = "ID";

            if (tabelaPerdoruesve.Columns.Contains("EmriPlote"))
                tabelaPerdoruesve.Columns["EmriPlote"].HeaderText = "Emri i plotë";

            if (tabelaPerdoruesve.Columns.Contains("EmerPerdoruesi"))
                tabelaPerdoruesve.Columns["EmerPerdoruesi"].HeaderText = "Emër përdoruesi";

            if (tabelaPerdoruesve.Columns.Contains("Roli"))
                tabelaPerdoruesve.Columns["Roli"].HeaderText = "Roli";

            if (tabelaPerdoruesve.Columns.Contains("Gjendja"))
                tabelaPerdoruesve.Columns["Gjendja"].HeaderText = "Gjendja";

            if (tabelaPerdoruesve.Columns.Contains("DataKrijimit"))
                tabelaPerdoruesve.Columns["DataKrijimit"].HeaderText = "Data e krijimit";
        }

        private void BtnRuaj_Click(object sender, EventArgs e)
        {
            string emriPlote = txtEmriPlote.Text.Trim();
            string emerPerdoruesi = txtEmerPerdoruesi.Text.Trim();
            string fjalekalimi = txtFjalekalimi.Text.Trim();

            if (emriPlote == "")
            {
                MessageBox.Show("Ju lutem shkruani emrin e plotë.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (emerPerdoruesi == "")
            {
                MessageBox.Show("Ju lutem shkruani emrin e përdoruesit.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (perdoruesIdAktual == 0 && fjalekalimi == "")
            {
                MessageBox.Show("Ju lutem shkruani fjalëkalimin.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RoliPerdoruesit roli = (RoliPerdoruesit)cmbRoli.SelectedItem;

            using (var db = new MarketDbContext())
            {
                bool ekziston = db.Perdoruesit.Any(p =>
                    p.EmerPerdoruesi == emerPerdoruesi &&
                    p.Id != perdoruesIdAktual);

                if (ekziston)
                {
                    MessageBox.Show("Ky emër përdoruesi ekziston tashmë.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (perdoruesIdAktual == 0)
                {
                    Perdorues perdorues = new Perdorues
                    {
                        EmriPlote = emriPlote,
                        EmerPerdoruesi = emerPerdoruesi,
                        Fjalekalimi = fjalekalimi,
                        Roli = roli,
                        Aktiv = true,
                        DataKrijimit = DateTime.Now
                    };

                    db.Perdoruesit.Add(perdorues);
                    db.SaveChanges();

                    MessageBox.Show("Përdoruesi u shtua me sukses.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var perdorues = db.Perdoruesit.Find(perdoruesIdAktual);

                    if (perdorues == null)
                    {
                        MessageBox.Show("Përdoruesi nuk u gjet.", "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    perdorues.EmriPlote = emriPlote;
                    perdorues.EmerPerdoruesi = emerPerdoruesi;
                    perdorues.Roli = roli;
                    perdorues.Aktiv = true;

                    if (fjalekalimi != "")
                        perdorues.Fjalekalimi = fjalekalimi;

                    db.SaveChanges();

                    MessageBox.Show("Përdoruesi u modifikua me sukses.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            PastroFormen();
            NgarkoPerdoruesit();
        }

        private void BtnFshi_Click(object sender, EventArgs e)
        {
            if (perdoruesIdAktual == 0)
            {
                MessageBox.Show("Ju lutem zgjidhni një përdorues nga tabela.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Sesioni.PerdoruesiAktual != null && Sesioni.PerdoruesiAktual.Id == perdoruesIdAktual)
            {
                MessageBox.Show("Nuk mund të çaktivizoni përdoruesin me të cilin jeni futur në sistem.", "Kujdes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Jeni i sigurt që doni ta çaktivizoni këtë përdorues?",
                "Konfirmim",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            using (var db = new MarketDbContext())
            {
                var perdorues = db.Perdoruesit.Find(perdoruesIdAktual);

                if (perdorues == null)
                {
                    MessageBox.Show("Përdoruesi nuk u gjet.", "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                perdorues.Aktiv = false;
                db.SaveChanges();

                MessageBox.Show("Përdoruesi u çaktivizua me sukses.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            PastroFormen();
            NgarkoPerdoruesit();
        }

        private void BtnPastro_Click(object sender, EventArgs e)
        {
            PastroFormen();
        }

        private void TxtKerko_TextChanged(object sender, EventArgs e)
        {
            KerkoPerdoruesit();
        }

        private void TabelaPerdoruesve_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow rreshti = tabelaPerdoruesve.Rows[e.RowIndex];

            perdoruesIdAktual = Convert.ToInt32(rreshti.Cells["Id"].Value);

            txtEmriPlote.Text = rreshti.Cells["EmriPlote"].Value == null ? "" : rreshti.Cells["EmriPlote"].Value.ToString();
            txtEmerPerdoruesi.Text = rreshti.Cells["EmerPerdoruesi"].Value == null ? "" : rreshti.Cells["EmerPerdoruesi"].Value.ToString();
            txtFjalekalimi.Clear();

            string roli = rreshti.Cells["Roli"].Value.ToString();

            if (roli == RoliPerdoruesit.Administrator.ToString())
                cmbRoli.SelectedItem = RoliPerdoruesit.Administrator;
            else
                cmbRoli.SelectedItem = RoliPerdoruesit.Operator;
        }

        private void PastroFormen()
        {
            perdoruesIdAktual = 0;

            txtEmriPlote.Clear();
            txtEmerPerdoruesi.Clear();
            txtFjalekalimi.Clear();
            txtKerko.Clear();

            if (cmbRoli.Items.Count > 0)
                cmbRoli.SelectedIndex = 0;

            txtEmriPlote.Focus();
        }
    }
}