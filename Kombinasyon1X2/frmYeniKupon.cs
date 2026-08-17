using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Grid; // DevExpress GridView

namespace Kombinasyon1X2
{
    public partial class frmYeniKupon : UserControl
    {
        private frmAna anaForm;
        private string selectedJsonPath;
        private DataTable dt;

        public frmYeniKupon(frmAna _anaForm, string kuponBaslik, string jsonPath)
        {
            InitializeComponent();
            this.anaForm = _anaForm;
            lblBaslik.Text = kuponBaslik;
            this.selectedJsonPath = jsonPath;
            InitializeGridControl();
            LoadMatchesFromJson();
        }

        // ✅ GridView ve Checkbox Güncellemelerini Anlık Algıla
        private void InitializeGridControl()
        {
            GridView gridView = dgvMatches.MainView as GridView;
            gridView.Columns.Clear();

            gridView.OptionsView.ColumnAutoWidth = false;
            gridView.RowHeight = 20;
            gridView.OptionsView.ShowHorizontalLines = DevExpress.Utils.DefaultBoolean.True;
            gridView.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.True;

            // Maç Adı Sütunu
            gridView.Columns.Add(new DevExpress.XtraGrid.Columns.GridColumn
            {
                FieldName = "Match",
                Caption = "Maç",
                Visible = true,
                Width = 300
            });

            // Checkbox Sütunları (1, X, 2)
            gridView.Columns.Add(new DevExpress.XtraGrid.Columns.GridColumn
            {
                FieldName = "Check1",
                Caption = "1",
                Visible = true,
                Width = 30,
                ColumnEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
            });

            gridView.Columns.Add(new DevExpress.XtraGrid.Columns.GridColumn
            {
                FieldName = "CheckX",
                Caption = "X",
                Visible = true,
                Width = 30,
                ColumnEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
            });

            gridView.Columns.Add(new DevExpress.XtraGrid.Columns.GridColumn
            {
                FieldName = "Check2",
                Caption = "2",
                Visible = true,
                Width = 30,
                ColumnEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
            });

          
            dgvMatches.RefreshDataSource();
            gridView.BestFitColumns();
            gridView.RefreshData();

            // 🔹 DataTable oluştur ve GridControl'e bağla
            dt = new DataTable();
            dt.Columns.Add("Match", typeof(string));
            dt.Columns.Add("Check1", typeof(bool));
            dt.Columns.Add("CheckX", typeof(bool));
            dt.Columns.Add("Check2", typeof(bool));

            dgvMatches.DataSource = dt;

            // 🔹 **Anlık Güncelleme İçin CellValueChanging Kullan**
            gridView.CellValueChanging += gridView1_CellValueChanging;
        }

        // ✅ JSON'dan Maçları Yükleme
        private void LoadMatchesFromJson()
        {
            if (!File.Exists(selectedJsonPath))
            {
                MessageBox.Show("Seçilen JSON dosyası bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string jsonData = File.ReadAllText(selectedJsonPath);
                var listData = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(jsonData);

                dt.Rows.Clear();

                foreach (var row in listData)
                {
                    string matchName = row.ContainsKey("Match") ? row["Match"].ToString() : "Bilinmeyen Maç";
                    bool check1 = row.ContainsKey("Check1") ? Convert.ToBoolean(row["Check1"]) : false;
                    bool checkX = row.ContainsKey("CheckX") ? Convert.ToBoolean(row["CheckX"]) : false;
                    bool check2 = row.ContainsKey("Check2") ? Convert.ToBoolean(row["Check2"]) : false;

                    dt.Rows.Add(matchName, check1, checkX, check2);
                }

                dgvMatches.RefreshDataSource();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"JSON dosyası yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✅ **Checkbox Seçildiğinde Anında Güncelleme**
        private void gridView1_CellValueChanging(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.FieldName == "Check1" || e.Column.FieldName == "CheckX" || e.Column.FieldName == "Check2")
            {
                dgvMatches.MainView.PostEditor(); // **Anlık olarak veri kaydet**
                UpdateSelectionCounts(); // Kupon hesapla
            }
        }

        // ✅ **Sportoto Kurallarına Uygun Kupon Hesaplama**
        private void UpdateSelectionCounts()
        {
            int tekli = 0, ciftli = 0, uclu = 0;
            int toplamKolon = 1;
            bool enAzBirSecimVar = false;

            foreach (DataRow row in dt.Rows)
            {
                int checkedCount = 0;

                if (Convert.ToBoolean(row["Check1"])) checkedCount++;
                if (Convert.ToBoolean(row["CheckX"])) checkedCount++;
                if (Convert.ToBoolean(row["Check2"])) checkedCount++;

                if (checkedCount > 0)
                {
                    enAzBirSecimVar = true;
                    toplamKolon *= checkedCount;
                }

                if (checkedCount == 1) tekli++;
                else if (checkedCount == 2) ciftli++;
                else if (checkedCount == 3) uclu++;
            }

            // En az bir maç seçili değilse kupon sayısını 0 yap
            lblKolonSayisi.Text = enAzBirSecimVar ? toplamKolon.ToString() : "0";
            lblTekliSecimSayisi.Text = tekli.ToString();
            lblCiftliSecimSayisi.Text = ciftli.ToString();
            lblUcluSecimSayisi.Text = uclu.ToString();
        }

        private void btnIleri1_Click(object sender, EventArgs e)
        {
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Önce en az bir maç seçmelisiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            frmFiltre filtreEkrani = new frmFiltre(dt); // DataTable'ı frmFiltre'ye gönder
            filtreEkrani.Show();
            this.Hide(); // Mevcut formu gizle
        }

        private void btnGeri1_Click(object sender, EventArgs e)
        {

        }
    }
}
