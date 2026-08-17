using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.IO;
using System.Text.Json;

namespace Kombinasyon1X2
{
    public partial class frmAna : DevExpress.XtraBars.Ribbon.RibbonForm
    {

        private string directoryPath = @"C:\Users\MuShLeE\Documents\Visual Studio 2017\Projects\Kombinasyon1X2\Kombinasyon1X2\bin\Debug";
        private string selectedJsonPath = "";
        public frmAna()
        {
            InitializeComponent();
        }

        private void XtraForm1_Load(object sender, EventArgs e)
        {
            LoadKuponBasliklari();
            listMach.Font = new Font("Arial", 12, FontStyle.Regular);

        }
        private void LoadKuponBasliklari()
        {
            if (!Directory.Exists(directoryPath))
            {
                MessageBox.Show("Belirtilen dizin bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // JSON dosyalarını listele
            string[] jsonFiles = Directory.GetFiles(directoryPath, "*.json");

            listKuponBaslik.Items.Clear();

            if (jsonFiles.Length > 0)
            {
                foreach (string file in jsonFiles)
                {
                    listKuponBaslik.Items.Add(Path.GetFileNameWithoutExtension(file)); // Uzantısız başlık ekler
                }

                // İlk JSON dosyasını otomatik seç ve yükle
                listKuponBaslik.SelectedIndex = 0;
                selectedJsonPath = jsonFiles[0];
                LoadJsonData(selectedJsonPath);
            }
            else
            {
                // Hiç JSON dosyası yoksa varsayılan başlık ve maçlar ekle
                listKuponBaslik.Items.Add("Kupon Başlık 1");
                listKuponBaslik.SelectedIndex = 0;

                listMach.Items.Clear();
                for (int i = 1; i <= 15; i++)
                {
                    listMach.Items.Add($"Game {i}");
                }
            }
        }
        private void listKuponBaslik_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listKuponBaslik.SelectedIndex >= 0)
            {
                string selectedFile = listKuponBaslik.SelectedItem.ToString();
                selectedJsonPath = Path.Combine(directoryPath, selectedFile + ".json");

                if (File.Exists(selectedJsonPath))
                {
                    LoadJsonData(selectedJsonPath);
                }
            }
        }

        private void LoadJsonData(string jsonFilePath)
        {

            try
            {
                string jsonData = File.ReadAllText(jsonFilePath);
                List<Dictionary<string, object>> jsonList = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(jsonData);

                listMach.Items.Clear();

                foreach (var row in jsonList)
                {
                    if (row.ContainsKey("Match"))
                    {
                        listMach.Items.Add(row["Match"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnYeniListe_Click(object sender, EventArgs e)
        {
            frmTeamName yeniForm = new frmTeamName();
            yeniForm.ShowDialog();
        }

        //private void btnYeniKuponYap_Click(object sender, EventArgs e)
        //{

        //    if (listKuponBaslik.SelectedItem == null)
        //    {
        //        MessageBox.Show("Lütfen bir kupon seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        return;
        //    }

        //    string secilenBaslik = listKuponBaslik.SelectedItem.ToString();
        //    string jsonFilePath = Path.Combine(directoryPath, secilenBaslik + ".json");
        //    // tableLayoutPanel1 temizle ve yeni UserControl ekle
        //    tableLayoutPanel1.Controls.Clear();

        //    frmYeniKupon yeniKupon = new frmYeniKupon(this, secilenBaslik, jsonFilePath);

        //    yeniKupon.Dock = DockStyle.Fill;
        //    tableLayoutPanel1.Controls.Add(yeniKupon);


        //}

        private void btnYeniKuponYap_Click(object sender, EventArgs e)
        {
            if (listKuponBaslik.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir kupon seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string secilenBaslik = listKuponBaslik.SelectedItem.ToString();
            string jsonFilePath = Path.Combine(directoryPath, secilenBaslik + ".json");

            // Sadece içerik panelini temizle (Ribbon etkilenmez)
            pnlAnaSayfa.Controls.Clear();

            // Yeni frmYeniKupon UserControl'ünü oluştur ve ekle
            frmYeniKupon yeniKupon = new frmYeniKupon(this, secilenBaslik, jsonFilePath);
            yeniKupon.Dock = DockStyle.Fill; // Paneli tamamen kaplasın

            pnlAnaSayfa.Controls.Add(yeniKupon);
        }

    }
}