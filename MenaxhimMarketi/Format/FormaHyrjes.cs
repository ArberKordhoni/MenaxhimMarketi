using System;
using System.Drawing;
using System.Windows.Forms;
using MenaxhimMarketi.Sherbimet;

namespace MenaxhimMarketi.Format
{
    public class FormaHyrjes : Form
    {
        private TextBox txtEmerPerdoruesi;
        private TextBox txtFjalekalimi;
        private Button btnHyr;
        private Label lblMesazh;

        public FormaHyrjes()
        {
            NdertoFormen();
        }

        private void NdertoFormen()
        {
            this.Text = "Hyrje në sistem";
            this.Size = new Size(900, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            Panel panelMajtas = new Panel();
            panelMajtas.Dock = DockStyle.Left;
            panelMajtas.Width = 360;
            panelMajtas.BackColor = Color.FromArgb(35, 47, 62);
            this.Controls.Add(panelMajtas);

            Label lblLogo = new Label();
            lblLogo.Text = "MARKETI YT";
            lblLogo.ForeColor = Color.White;
            lblLogo.Font = new Font("Segoe UI", 30, FontStyle.Bold);
            lblLogo.AutoSize = false;
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Height = 160;
            panelMajtas.Controls.Add(lblLogo);

            Label lblPershkrim = new Label();
            lblPershkrim.Text = "Aplikacioni që e bën menaxhimin e biznesit tënd më të thjeshtë dhe komod.";
            lblPershkrim.ForeColor = Color.WhiteSmoke;
            lblPershkrim.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            lblPershkrim.AutoSize = false;
            lblPershkrim.TextAlign = ContentAlignment.TopCenter;
            lblPershkrim.Width = 300;
            lblPershkrim.Height = 160;
            lblPershkrim.Left = 30;
            lblPershkrim.Top = 180;
            panelMajtas.Controls.Add(lblPershkrim);

            Label lblAutori = new Label();
            lblAutori.Text = "Ndërtuar nga:\nArbër Kordhoni";
            lblAutori.ForeColor = Color.WhiteSmoke;
            lblAutori.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblAutori.AutoSize = false;
            lblAutori.TextAlign = ContentAlignment.MiddleCenter;
            lblAutori.Width = 300;
            lblAutori.Height = 70;
            lblAutori.Left = 30;
            lblAutori.Top = 350;
            panelMajtas.Controls.Add(lblAutori);

            Label lblTitulli = new Label();
            lblTitulli.Text = "Hyrje në sistem";
            lblTitulli.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblTitulli.ForeColor = Color.FromArgb(35, 47, 62);
            lblTitulli.AutoSize = true;
            lblTitulli.Left = 440;
            lblTitulli.Top = 80;
            this.Controls.Add(lblTitulli);

            Label lblUser = new Label();
            lblUser.Text = "Emër përdoruesi";
            lblUser.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            lblUser.ForeColor = Color.FromArgb(60, 60, 60);
            lblUser.AutoSize = true;
            lblUser.Left = 445;
            lblUser.Top = 160;
            this.Controls.Add(lblUser);

            txtEmerPerdoruesi = new TextBox();
            txtEmerPerdoruesi.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            txtEmerPerdoruesi.Left = 445;
            txtEmerPerdoruesi.Top = 190;
            txtEmerPerdoruesi.Width = 330;
            txtEmerPerdoruesi.Height = 35;
            this.Controls.Add(txtEmerPerdoruesi);

            Label lblPass = new Label();
            lblPass.Text = "Fjalëkalimi";
            lblPass.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            lblPass.ForeColor = Color.FromArgb(60, 60, 60);
            lblPass.AutoSize = true;
            lblPass.Left = 445;
            lblPass.Top = 245;
            this.Controls.Add(lblPass);

            txtFjalekalimi = new TextBox();
            txtFjalekalimi.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            txtFjalekalimi.Left = 445;
            txtFjalekalimi.Top = 275;
            txtFjalekalimi.Width = 330;
            txtFjalekalimi.Height = 35;
            txtFjalekalimi.UseSystemPasswordChar = true;
            this.Controls.Add(txtFjalekalimi);

            btnHyr = new Button();
            btnHyr.Text = "Hyr";
            btnHyr.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnHyr.BackColor = Color.FromArgb(0, 120, 215);
            btnHyr.ForeColor = Color.White;
            btnHyr.FlatStyle = FlatStyle.Flat;
            btnHyr.FlatAppearance.BorderSize = 0;
            btnHyr.Left = 445;
            btnHyr.Top = 340;
            btnHyr.Width = 330;
            btnHyr.Height = 45;
            btnHyr.Cursor = Cursors.Hand;
            btnHyr.Click += BtnHyr_Click;
            this.Controls.Add(btnHyr);

            lblMesazh = new Label();
            lblMesazh.Text = "";
            lblMesazh.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblMesazh.ForeColor = Color.Red;
            lblMesazh.AutoSize = false;
            lblMesazh.Left = 445;
            lblMesazh.Top = 400;
            lblMesazh.Width = 330;
            lblMesazh.Height = 40;
            this.Controls.Add(lblMesazh);

            this.AcceptButton = btnHyr;
        }

        private void BtnHyr_Click(object sender, EventArgs e)
        {
            string emerPerdoruesi = txtEmerPerdoruesi.Text.Trim();
            string fjalekalimi = txtFjalekalimi.Text.Trim();

            if (emerPerdoruesi == "" || fjalekalimi == "")
            {
                lblMesazh.Text = "Ju lutem plotësoni emrin e përdoruesit dhe fjalëkalimin.";
                return;
            }

            var sherbimi = new SherbimiHyrjes();
            var perdoruesi = sherbimi.HyrNeSistem(emerPerdoruesi, fjalekalimi);

            if (perdoruesi == null)
            {
                lblMesazh.Text = "Emri i përdoruesit ose fjalëkalimi është i pasaktë.";
                return;
            }

            Sesioni.PerdoruesiAktual = perdoruesi;

            FormaKryesore formaKryesore = new FormaKryesore();
            formaKryesore.Show();

            this.Hide();
        }
    }
}