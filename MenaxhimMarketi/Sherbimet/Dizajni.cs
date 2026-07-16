using System.Drawing;
using System.Windows.Forms;

namespace MenaxhimMarketi.Sherbimet
{
    public static class Dizajni
    {
        public static void RregulloTabelen(DataGridView tabela)
        {
            tabela.BackgroundColor = Color.White;
            tabela.BorderStyle = BorderStyle.None;

            tabela.EnableHeadersVisualStyles = false;
            tabela.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(35, 47, 62);
            tabela.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tabela.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            tabela.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            tabela.ColumnHeadersHeight = 36;

            tabela.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            tabela.DefaultCellStyle.BackColor = Color.White;
            tabela.DefaultCellStyle.ForeColor = Color.FromArgb(35, 47, 62);
            tabela.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            tabela.DefaultCellStyle.SelectionForeColor = Color.White;

            tabela.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);

            tabela.RowTemplate.Height = 32;
            tabela.GridColor = Color.FromArgb(230, 230, 230);

            tabela.AllowUserToAddRows = false;
            tabela.AllowUserToDeleteRows = false;
            tabela.ReadOnly = true;
            tabela.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabela.MultiSelect = false;
            tabela.RowHeadersVisible = false;
        }
    }
}