using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Grid;
using System.IO;
using System.Text.Json;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace Kombinasyon1X2
{
    public partial class frmTeamName : Form
    {
        private string jsonFilePath = "kupon_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".json";
        private DataTable dt;

        public frmTeamName()
        {
            InitializeComponent();
            InitializeDataTable();
        }

        private void frmTeamName_Load(object sender, EventArgs e)
        {
            txtBaslik.Text = $"Kupon - {DateTime.Now:dd/MM/yyyy HH:mm}";
            LoadGrid();
        }
        private void InitializeDataTable()
        {
            dt = new DataTable();
            dt.Columns.Add("Match", typeof(string));
            dt.Columns.Add("%1", typeof(int));
            dt.Columns.Add("%X", typeof(int));
            dt.Columns.Add("%2", typeof(int));

            for (int i = 1; i <= 15; i++)
            {
                dt.Rows.Add("", 33, 33, 33);
            }
        }



        private void LoadGrid()
        {
            dt.Clear();

            if (File.Exists(jsonFilePath))
            {
                try
                {
                    string jsonData = File.ReadAllText(jsonFilePath);
                    var listData = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(jsonData);

                    foreach (var row in listData)
                    {
                        string match = row.ContainsKey("Match") ? row["Match"].GetString() : "Unknown Match";
                        int oran1 = row.ContainsKey("%1") ? row["%1"].GetInt32() : 33;
                        int oranX = row.ContainsKey("%X") ? row["%X"].GetInt32() : 33;
                        int oran2 = row.ContainsKey("%2") ? row["%2"].GetInt32() : 33;

                        dt.Rows.Add(match, oran1, oranX, oran2);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Dosya yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                for (int i = 1; i <= 15; i++)
                {
                    dt.Rows.Add($"Game {i}", 33, 33, 33);
                }
            }

            gridTeamName.DataSource = dt;
            GridView view = gridTeamName.MainView as GridView;
            view.OptionsBehavior.Editable = true;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Kayıt edilecek veri bulunmuyor!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Güncellemek mi istiyorsunuz yoksa yeni bir JSON olarak mı kaydedelim?",
                "Kaydetme Seçeneği",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (result == DialogResult.Cancel) return;

            string saveFilePath = jsonFilePath;
            if (result == DialogResult.No)
            {
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
                    saveFileDialog.Filter = "JSON Dosyaları (*.json)|*.json|Tüm Dosyalar (*.*)|*.*";
                    saveFileDialog.FileName = "yeni_kupon_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".json";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        saveFilePath = saveFileDialog.FileName;
                    }
                    else
                    {
                        return;
                    }
                }
            }

            try
            {
                List<Dictionary<string, object>> listData = new List<Dictionary<string, object>>();

                foreach (DataRow row in dt.Rows)
                {
                    var dict = new Dictionary<string, object>
                    {
                        { "Match", row["Match"] },
                        { "%1", row["%1"] },
                        { "%X", row["%X"] },
                        { "%2", row["%2"] }
                    };
                    listData.Add(dict);
                }

                string jsonData = JsonSerializer.Serialize(listData, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(saveFilePath, jsonData);

                MessageBox.Show($"Veriler başarıyla kaydedildi! \n\nDosya: {saveFilePath}", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya kaydedilirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task<List<MacBilgisi>> FetchSportotoData()
        {
            var maclar = new List<MacBilgisi>();

            var options = new ChromeOptions();
            // ❌ Headless mod KAPALI! -> Chrome açık kalsın ve aşamaları görelim
            options.AddArgument("--disable-gpu");
            options.AddArgument("--window-size=1920,1080");

            using (var driver = new ChromeDriver(options))
            {
                try
                {
                    Console.WriteLine("🔵 Sportoto sayfasına gidiliyor...");
                    driver.Navigate().GoToUrl("https://www.sportoto.gov.tr/spor-toto-listeler");

                    // ✅ Sayfanın tamamen yüklenmesini bekle
                    WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
                    wait.Until(drv => ((IJavaScriptExecutor)drv).ExecuteScript("return document.readyState").Equals("complete"));

                    Console.WriteLine("✅ Sayfa tamamen yüklendi.");

                    // ✅ Tablonun yüklenmesini bekle
                    Console.WriteLine("🔵 Tablo aranıyor...");
                    var table = wait.Until(ExpectedConditions.ElementExists(By.CssSelector("table.Listeler_table__2gL3A")));

                    Console.WriteLine("✅ Tablo bulundu!");

                    // ✅ Satırları çek
                    var rows = table.FindElements(By.TagName("tr"));
                    Console.WriteLine($"🟢 {rows.Count} satır bulundu!");

                    foreach (var row in rows)
                    {
                        try
                        {
                            Console.WriteLine("🔵 Satır işleniyor...");

                            // ✅ Takım isimlerini içeren hücreleri bul
                            var teamCell = row.FindElement(By.CssSelector("div.Listeler_tdDivInner__2_BoI"));

                            if (teamCell != null)
                            {
                                string takimlar = teamCell.Text.Trim();
                                Console.WriteLine($"✅ Takım bulundu: {takimlar}");

                                if (!string.IsNullOrEmpty(takimlar))
                                {
                                    maclar.Add(new MacBilgisi
                                    {
                                        Takimlar = takimlar
                                    });
                                }
                            }
                            else
                            {
                                Console.WriteLine("⚠️ Takım ismi bulunamadı!");
                            }
                        }
                        catch (NoSuchElementException)
                        {
                            Console.WriteLine("⚠️ Satırda takım bilgisi bulunamadı, atlanıyor.");
                            continue;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"❌ Hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Console.WriteLine("🔴 Chrome kapatılıyor...");
                    driver.Quit();
                }
            }

            return maclar;
        }



        private async void btnSporToto_Click(object sender, EventArgs e)
        {
            var macListesi = await FetchSportotoData();

            if (macListesi.Count > 0)
            {
                int index = 0;
                foreach (var mac in macListesi)
                {
                    if (index < dt.Rows.Count)
                    {
                        dt.Rows[index]["Match"] = mac.Takimlar;
                        index++;
                    }
                    else
                    {
                        break;
                    }
                }

                gridTeamName.Invoke(new Action(() =>
                {
                    gridTeamName.DataSource = null;
                    gridTeamName.DataSource = dt;
                }));

                MessageBox.Show("✅ Takım isimleri başarıyla yüklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("❌ Maç bilgileri çekilemedi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public class MacBilgisi
        {
            public string Takimlar { get; set; }
        }

        private void txtBaslik_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
                openFileDialog.Filter = "JSON Dosyaları (*.json)|*.json|Tüm Dosyalar (*.*)|*.*";
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    jsonFilePath = openFileDialog.FileName;
                    txtBaslik.Text = $"Seçilen Dosya: {Path.GetFileName(jsonFilePath)}";

                    try
                    {
                        LoadGrid();
                        MessageBox.Show("Veriler başarıyla yüklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Dosya yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
