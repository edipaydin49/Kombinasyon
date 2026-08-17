using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace Kombinasyon1X2
{
    public partial class frmYukle : Form
    {
        private IWebDriver driver;

        public frmYukle()
        {
            InitializeComponent();
            dtListele.DataBindingComplete += dtListele_DataBindingComplete;
        }

        private void frmYukle_Load(object sender, EventArgs e)
        {
            driver = InitializeChromeDriver();
        }

        private ChromeDriver InitializeChromeDriver()
        {
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            options.AddArgument("--disable-gpu");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddUserProfilePreference("profile.default_content_setting_values.images", 2);
            options.AddUserProfilePreference("profile.managed_default_content_settings.stylesheets", 2);
            return new ChromeDriver(options);
        }

        private void frmYukle_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }

        private async void btnVeriCek_Click(object sender, EventArgs e)
        {
            try
            {
                var bilyonerTask = FetchBilyonerData();
                var nesineTask = FetchNesineData();
                await Task.WhenAll(bilyonerTask, nesineTask);
                LoadDataToGridView(bilyonerTask.Result, nesineTask.Result);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task<List<MacBilgisi>> FetchBilyonerData()
        {
            var maclar = new List<MacBilgisi>();
            driver.Navigate().GoToUrl("https://www.bilyoner.com/spor-toto");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            var macSatirlari = wait.Until(drv => drv.FindElements(By.XPath("//div[contains(@class,'spor-toto-row__container')]")));

            foreach (var macSatiri in macSatirlari)
            {
                try
                {
                    string takimlar = macSatiri.FindElement(By.CssSelector(".spor-toto-row__teams")).Text;
                    string tarih = macSatiri.FindElement(By.CssSelector(".spor-toto-row__date")).Text;
                    var oranlar = macSatiri.FindElements(By.CssSelector(".spor-toto-row__percentage"));

                    maclar.Add(new MacBilgisi
                    {
                        Takimlar = takimlar,
                        Tarih = tarih,
                        Oran1 = oranlar[0].Text,
                        OranX = oranlar[1].Text,
                        Oran2 = oranlar[2].Text
                    });
                }
                catch { }
            }

            return maclar;
        }

        private async Task<List<MacBilgisi>> FetchNesineData()
        {
            var maclar = new List<MacBilgisi>();
            driver.Navigate().GoToUrl("https://www.nesine.com/sportoto");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            var odds1Elements = wait.Until(drv => drv.FindElements(By.CssSelector("td[data-test-id='percentage1']")));
            var odds0Elements = driver.FindElements(By.CssSelector("td[data-test-id='percentage0']"));
            var odds2Elements = driver.FindElements(By.CssSelector("td[data-test-id='percentage2']"));

            int count = Math.Min(odds1Elements.Count, Math.Min(odds0Elements.Count, odds2Elements.Count));
            for (int i = 0; i < count; i++)
            {
                maclar.Add(new MacBilgisi
                {
                    Tarih = "Bilinmiyor",
                    Takimlar = "Bilinmiyor",
                    Oran1 = odds1Elements[i].Text,
                    OranX = odds0Elements[i].Text,
                    Oran2 = odds2Elements[i].Text
                });
            }
            return maclar;
        }

        private void LoadDataToGridView(List<MacBilgisi> bilyonerData, List<MacBilgisi> nesineData)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Tarih");
            table.Columns.Add("Takımlar");
            table.Columns.Add("Bilyoner 1");
            table.Columns.Add("Bilyoner X");
            table.Columns.Add("Bilyoner 2");
            table.Columns.Add("Nesine 1");
            table.Columns.Add("Nesine X");
            table.Columns.Add("Nesine 2");

            int count = Math.Min(bilyonerData.Count, nesineData.Count);
            for (int i = 0; i < count; i++)
            {
                table.Rows.Add(
                    bilyonerData[i].Tarih,
                    bilyonerData[i].Takimlar,
                    bilyonerData[i].Oran1,
                    bilyonerData[i].OranX,
                    bilyonerData[i].Oran2,
                    nesineData[i].Oran1,
                    nesineData[i].OranX,
                    nesineData[i].Oran2);
            }

            dtListele.BeginUpdate();
            dtListele.DataSource = table;
            dtListele.EndUpdate();
        }

        private async void ListViewdenOkuVeKuponYap()
        {
            try
            {
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                List<string> clickScripts = new List<string>();

                for (int rowIndex = 0; rowIndex < listViewTahminler.Items.Count; rowIndex++)
                {
                    for (int colIndex = 0; colIndex < listViewTahminler.Columns.Count; colIndex++)
                    {
                        string tahmin = listViewTahminler.Items[rowIndex].SubItems[colIndex].Text;
                        string columnValue = tahmin switch
                        {
                            "1" => "0",
                            "X" => "1",
                            "2" => "2",
                            _ => ""
                        };

                    if (!string.IsNullOrEmpty(columnValue))
                    {
                        clickScripts.Add($"document.querySelector(\"input[data-row='{rowIndex + 1}'][data-column='{columnValue}']\").click();");
                    }
                }
            }

                if (clickScripts.Count > 0)
            {
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript(string.Join(" ", clickScripts));
                await Task.Delay(500);
            }

            MessageBox.Show("Tüm seçimler tamamlandı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
            catch (Exception ex)
            {
                MessageBox.Show($"Kupon yapılırken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
}

public class MacBilgisi
{
    public string Tarih { get; set; }
    public string Takimlar { get; set; }
    public string Oran1 { get; set; }
    public string OranX { get; set; }
    public string Oran2 { get; set; }
}
    }
}
