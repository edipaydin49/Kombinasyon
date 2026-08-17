using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kombinasyon1X2
{
    public partial class frmFiltre : UserControl
    {
        private DataTable dtFiltre; // Gelen veriyi tutacak DataTable
        public frmFiltre(DataTable gelenVeri)
        {
            InitializeComponent();
            dtFiltre = gelenVeri.Copy(); // Gelen DataTable'ı kopyala
            InitializeGridControl(); // Grid'i hazırla
        }
 
        private void frmFiltre_Load(object sender, EventArgs e)
        {
                 foreach (DataRow row in dtFiltre.Rows)
            {
                Console.WriteLine($"Maç: {row["Match"]} | 1: {row["Check1"]} | X: {row["CheckX"]} | 2: {row["Check2"]}");
            }
        }
        private void InitializeGridControl()
        {
            dgvFiltre.DataSource = dtFiltre; // Gelen veriyi dgvFiltre'ye bağla
            dgvFiltre.Refresh();
        }
    }
}
