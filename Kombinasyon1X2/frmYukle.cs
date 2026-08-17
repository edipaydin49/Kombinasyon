using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace Kombinasyon1X2
{
    public partial class frmYukle : Form
    {
        private static readonly HttpClient client = new HttpClient();
        private IWebDriver driver;
        public frmYukle()
        {
            InitializeComponent();
            dtListele.DataBindingComplete += dtListele_DataBindingComplete;
        }
        private void frmYukle_Load(object sender, EventArgs e)
        {
            // Tarayıcıyı başlat
            var options = new ChromeOptions();
            driver = new ChromeDriver(options); // headless mode kaldırıldı
        }

        #region Popup/Overlay & Tıklama Yardımcı Metotları

        // Popup/Overlay kapatma metodunu tanımlıyoruz.
        // Bu örnekte, çerez bildirimi veya modal popup için örnek seçiciler kullanılmıştır.
        // Kendi sitenize göre CSS seçicilerini düzenleyebilirsiniz.
        private void ClosePopupOverlays()
        {
            try
            {
                // Örnek: Çerez bildirimi kapatma
                var cookieAcceptButton = driver.FindElement(By.CssSelector(".cookie-accept-button"));
                if (cookieAcceptButton.Displayed)
                {
                    cookieAcceptButton.Click();
                    Task.Delay(1000).Wait();
                }
            }
            catch (NoSuchElementException) { }

            try
            {
                // Örnek: Modal popup kapatma
                var modalCloseButton = driver.FindElement(By.CssSelector(".modal-close"));
                if (modalCloseButton.Displayed)
                {
                    modalCloseButton.Click();
                    Task.Delay(1000).Wait();
                }
            }
            catch (NoSuchElementException) { }
        }

        // Bu metod, tıklama işlemini önce normal Click() ile deniyor.
        // Eğer "ElementClickInterceptedException" alınırsa, önce popup/overlay kapatılıp,
        // öğe görünür hale getirilip JavaScript click uygulanıyor.
        private async Task ClickElementWithJsFallback(IWebElement element)
        {
            try
            {
                // Normal tıklamayı dene
                element.Click();
                await Task.Delay(200);
            }
            catch (OpenQA.Selenium.ElementClickInterceptedException)
            {
                // Engelleyen popup/overlay varsa kapatmayı dene
                ClosePopupOverlays();

                // Öğeyi görünür al (sayfanın ortasına kaydır)
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
                await Task.Delay(300);

                // JavaScript ile tıklama
                js.ExecuteScript("arguments[0].click();", element);
                await Task.Delay(200);
            }
        }

        // Alternatif: Actions sınıfı kullanarak tıklama yapan metod (isteğe bağlı)
        private void ClickElementUsingActions(IWebElement element)
        {
            try
            {
                ClosePopupOverlays();
                Actions actions = new Actions(driver);
                actions.MoveToElement(element).Click().Perform();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Actions ile tıklama hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Veri Çekme & GridView Yükleme
        private async void btnVeriCek_Click(object sender, EventArgs e)
        {
            try
            {
                // Her iki veri çekme işlemini paralel başlatıyoruz
                var bilyonerTask = FetchBilyonerData();
                var nesineTask = FetchNesineData();
                await Task.WhenAll(bilyonerTask, nesineTask);

                LoadDataToGridView(bilyonerTask.Result, nesineTask.Result);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtListele_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dtListele.Columns["Oran 1"] != null)
                dtListele.Columns["Oran 1"].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#07bc0c");
            if (dtListele.Columns["Oran X"] != null)
                dtListele.Columns["Oran X"].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#07bc0c");
            if (dtListele.Columns["Oran 2"] != null)
                dtListele.Columns["Oran 2"].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#07bc0c");
        }

        private ChromeDriver InitializeChromeDriver()
        {
            var options = new ChromeOptions();
            options.AddArgument("--headless"); // Arayüzü kapat
            options.AddArgument("--disable-gpu"); // GPU kullanımını devre dışı bırak
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddUserProfilePreference("profile.default_content_setting_values.images", 2); // Resimleri yükleme
            options.AddUserProfilePreference("profile.managed_default_content_settings.stylesheets", 2); // CSS yükleme
            options.AddUserProfilePreference("profile.managed_default_content_settings.cookies", 2); // Çerezleri yükleme
            options.AddUserProfilePreference("profile.managed_default_content_settings.plugins", 2); // Eklentileri yükleme
            options.AddUserProfilePreference("profile.managed_default_content_settings.popups", 2); // Pop-up'ları engelle
            options.AddUserProfilePreference("profile.managed_default_content_settings.geolocation", 2); // Konum servislerini kapat

            return new ChromeDriver(options);
        }

        private async Task<List<MacBilgisi>> FetchBilyonerData()
        {
            InitializeChromeDriver();
            var maclar = new List<MacBilgisi>();

            // ChromeDriver ayarları
            var options = new ChromeOptions();
            options.AddArgument("--headless"); // Tarayıcıyı görünmez modda çalıştır
            options.AddArgument("--disable-gpu");

            using (var driver = new ChromeDriver(options))
            {
                // Sayfaya git
                driver.Navigate().GoToUrl("https://www.bilyoner.com/spor-toto");
                await Task.Delay(3000); // Sayfanın yüklenmesini bekle

                // Tüm maç satırlarını seç
                var macSatirlari = driver.FindElements(By.XPath("//div[contains(@class,'spor-toto-row__container')]"));

                foreach (var macSatiri in macSatirlari)
                {
                    try
                    {
                        // Takım isimlerini al
                        string takimlar = macSatiri.FindElement(By.CssSelector(".spor-toto-row__teams")).Text;

                        // Maç tarihini al
                        string tarih = macSatiri.FindElement(By.CssSelector(".spor-toto-row__date")).Text;

                        // Oynanma oranlarını al
                        var oranlar = macSatiri.FindElements(By.CssSelector(".spor-toto-row__percentage"));
                        string oran1 = oranlar[0].Text; // 1 oranı
                        string oranX = oranlar[1].Text; // X oranı
                        string oran2 = oranlar[2].Text; // 2 oranı

                        // MacBilgisi nesnesine ekle
                        var macBilgisi = new MacBilgisi
                        {
                            Takimlar = takimlar,
                            Tarih = tarih,
                            Oran1 = oran1,
                            OranX = oranX,
                            Oran2 = oran2
                        };

                        maclar.Add(macBilgisi);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Hata oluştu: {ex.Message}");
                    }
                }
            }

            return maclar;
        }
        private void LoadDataToGridView(List<MacBilgisi> maclar)
        {
            var table = new DataTable();
            table.Columns.Add("Tarih");
            table.Columns.Add("Takımlar");
            table.Columns.Add("Oran 1");
            table.Columns.Add("Oran 0");
            table.Columns.Add("Oran 2");

           
            foreach (var mac in maclar)
            {
                table.Rows.Add(mac.Tarih, mac.Takimlar, mac.Oran1, mac.OranX, mac.Oran2);
            }

            // DataGridView'e ata
            dtListele.AutoGenerateColumns = true;
            dtListele.DataSource = table;
            dtListele.Refresh();

            // Yazı tiplerini küçültmek için:
            dtListele.DefaultCellStyle.Font = new Font("Arial", 7);
            dtListele.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 7, FontStyle.Bold);

            // DataBinding tamamlandığında kolonlar oluşturulmuş olmalı.
            // Kolon isimlerine göre null kontrolü yaparak header arka plan rengini ayarla.
            if (dtListele.Columns["Oran 1"] != null)
                dtListele.Columns["Oran 1"].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#07bc0c");
            if (dtListele.Columns["Oran 0"] != null)
                dtListele.Columns["Oran 0"].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#07bc0c");
            if (dtListele.Columns["Oran 2"] != null)
                dtListele.Columns["Oran 2"].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#07bc0c");

            dtListele.EnableHeadersVisualStyles = false;
        }
        public class MacBilgisi
        {
            public string Tarih { get; set; }
            public string Takimlar { get; set; }
            public string Oran1 { get; set; }
            public string OranX { get; set; }
            public string Oran2 { get; set; }
        }
        private async Task<List<MacBilgisi>> FetchNesineData()
        {
            var maclar = new List<MacBilgisi>();
            var options = new ChromeOptions();
            options.AddArgument("--headless");
            options.AddArgument("--disable-gpu");

            using (var nesineDriver = new ChromeDriver(options))
            {
                nesineDriver.Navigate().GoToUrl("https://www.nesine.com/sportoto");
                await Task.Delay(3000); // Sayfanın yüklenmesini bekleyin

                // Örnek olarak, her maçın oranları ayrı <td> olarak verilmiş
                // Bu öğeleri CSS seçiciler ile topluyoruz:
                var odds1Elements = nesineDriver.FindElements(By.CssSelector("td[data-test-id='percentage1']"));
                var odds0Elements = nesineDriver.FindElements(By.CssSelector("td[data-test-id='percentage0']"));
                var odds2Elements = nesineDriver.FindElements(By.CssSelector("td[data-test-id='percentage2']"));

                // Eğer her maç için 3 oran varsa, bunları eşleştiriyoruz:
                int count = Math.Min(odds1Elements.Count, Math.Min(odds0Elements.Count, odds2Elements.Count));
                for (int i = 0; i < count; i++)
                {
                    // Eğer maçın takım ve tarih bilgileri de çekilebiliyorsa,
                    // ilgili seçicileri buralara eklemeniz gerekir. 
                    // Şimdilik bu alanlar örnek olarak "Bilinmiyor" olarak dolduruluyor.
                    maclar.Add(new MacBilgisi
                    {
                        Tarih = "Bilinmiyor",   // İlgili tarih bilgisini çekmek için uygun seçici ekleyin
                        Takimlar = "Bilinmiyor", // İlgili takım bilgisini çekmek için uygun seçici ekleyin
                        Oran1 = odds1Elements[i].Text,
                        OranX = odds0Elements[i].Text,
                        Oran2 = odds2Elements[i].Text
                    });
                }
            }
            return maclar;
        }

        // İki veri kaynağından (Bilyoner ve Nesine) gelen verileri yan yana ekleyen metot:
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

            // Maç sayısını minimuma çekiyoruz (uyumsuzluk varsa)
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
            dtListele.DataSource = table;

            // Font ayarları
            dtListele.DefaultCellStyle.Font = new Font("Arial", 8);
            dtListele.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 8, FontStyle.Bold);

            // Oran başlıklarının arka plan rengini #07bc0c olarak ayarla
            dtListele.Columns["Bilyoner 1"].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#07bc0c");
            dtListele.Columns["Bilyoner X"].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#07bc0c");
            dtListele.Columns["Bilyoner 2"].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#07bc0c");

            dtListele.Columns["Nesine 1"].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#ffd900");
            dtListele.Columns["Nesine X"].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#ffd900");
            dtListele.Columns["Nesine 2"].HeaderCell.Style.BackColor = ColorTranslator.FromHtml("#ffd900");

            dtListele.EnableHeadersVisualStyles = false;
        }
        #endregion

        #region Dosya İşlemleri
        private string secilenDosyaYolu = ""; // Global değişken
        private void btnFile_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Metin Dosyaları|*.txt",
                Title = "Tahmin Dosyasını Seç"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                secilenDosyaYolu = openFileDialog.FileName;
                btnFile.Text = secilenDosyaYolu; // Seçilen dosya yolunu buton üzerine yaz

                // Dosyayı oku ve listViewTahminler'e ekle
                DosyayiOku(secilenDosyaYolu);
            }

            //OpenFileDialog openFileDialog = new OpenFileDialog();
            //openFileDialog.Filter = "Metin Dosyaları|*.txt";
            //openFileDialog.Title = "Tahmin Dosyasını Seç";

            //if (openFileDialog.ShowDialog() == DialogResult.OK)
            //{
            //    string secilenDosyaYolu = openFileDialog.FileName;
            //    btnFile.Text = secilenDosyaYolu; // Dosya yolunu butonun üzerine yaz

            //    // ListView'e tahminleri yazdır
            //    listViewTahminler.Items.Clear(); // Önceki verileri temizle
            //    string[] satirlar = File.ReadAllLines(secilenDosyaYolu);

            //    foreach (string satir in satirlar)
            //    {
            //        ListViewItem item = new ListViewItem(satir);
            //        listViewTahminler.Items.Add(item);
            //    }

            //    MessageBox.Show("Dosya yüklendi ve tahminler listelendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}
        }
        private void DosyayiOku(string dosyaYolu)
        {
            try
            {
                // TXT dosyasını oku
                string[] satirlar = File.ReadAllLines(dosyaYolu);
                listViewTahminler.Items.Clear(); // Önceki verileri temizle
                listViewTahminler.Columns.Clear(); // Önceki sütunları temizle

                int satirSayisi = satirlar.Length; // Kaç satır varsa (kaç sütun olacağı)
                int sutunSayisi = satirlar[0].Length; // Her satırın uzunluğu (kaç maç olduğu)

                // Sütunları oluştur
                for (int i = 0; i < satirSayisi; i++)
                {
                    listViewTahminler.Columns.Add("Kupon " + (i + 1), 25);
                }

                // 15 satır için ListViewItem'ları oluştur
                for (int j = 0; j < sutunSayisi; j++)
                {
                    string[] dikeyVeriler = satirlar.Select(satir => satir[j].ToString()).ToArray();
                    ListViewItem item = new ListViewItem(dikeyVeriler);
                    listViewTahminler.Items.Add(item);
                }

                MessageBox.Show("Dosya Listelendi", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya okunurken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Kupon İşlemleri
        private async void btnKuponYap_Click(object sender, EventArgs e)
        {
            InitializeChromeDriver();
            await NavigateToKuponPage();
            try
            {
                if (string.IsNullOrEmpty(secilenDosyaYolu))
                {
                    MessageBox.Show("Lütfen önce bir dosya seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string kullaniciAdi = txtKullaniciAdi.Text.Trim();
                string parola = txtParola.Text.Trim();

                if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(parola))
                {
                    MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //await LoginToNesine(kullaniciAdi, parola);

                ListViewdenOkuVeKuponYap();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async Task NavigateToKuponPage()
        {
            driver.Navigate().GoToUrl("https://www.nesine.com/sportoto");
            await Task.Delay(5000); // Sayfanın yüklenmesini bekle
        }
        
        private async void ListViewdenOkuVeKuponYap()
        {
            try
            {
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                int rowCount = listViewTahminler.Items.Count;
                if (listViewTahminler.Columns.Count == 0 || rowCount == 0)
                {
                    MessageBox.Show("ListView'de tahmin bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int totalColumns = listViewTahminler.Columns.Count;
                int processedColumns = 0;
                txtResult.Text = $"Toplam {totalColumns} kolon, 0 işlendi";

                // ListView'de sütunlar bitene kadar döngüye gir
                while (listViewTahminler.Columns.Count > 0)
                {
                    int currentGroupCount = Math.Min(4, listViewTahminler.Columns.Count);

                    // Her gruptaki sütunlar için checkbox tıklamaları
                    for (int groupCol = 0; groupCol < currentGroupCount; groupCol++)
                    {
                        int dataGroup = groupCol;
                        for (int rowIndex = 0; rowIndex < rowCount; rowIndex++)
                        {
                            if (listViewTahminler.Items[rowIndex].SubItems.Count <= groupCol)
                                continue;

                            string tahmin = listViewTahminler.Items[rowIndex].SubItems[groupCol].Text;
                            string columnValue = "";
                            if (tahmin == "1")
                                columnValue = "0";
                            else if (tahmin.ToUpper() == "X")
                                columnValue = "1";
                            else if (tahmin == "2")
                                columnValue = "2";

                            if (!string.IsNullOrEmpty(columnValue))
                            {
                                try
                                {
                                    var checkbox = wait.Until(ExpectedConditions.ElementToBeClickable(
                                        By.CssSelector($"input[data-row='{rowIndex + 1}'][data-group='{dataGroup}'][data-column='{columnValue}']")));
                                    if (!checkbox.Selected)
                                    {
                                        await ClickElementWithJsFallback(checkbox);
                                        await Task.Delay(200);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(
                                        $"Checkbox seçim hatası (satır {rowIndex + 1}, grup {dataGroup}, data-column {columnValue}): {ex.Message}",
                                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                        processedColumns++;
                        txtResult.Text = $"Toplam {totalColumns} kolon, {processedColumns} işlendi";
                    }

                    // Eğer işlenen grup 4 sütun veya kalan sütun currentGroupCount kadar ise, butonlar tıklansın:
                    if (currentGroupCount == 4 || listViewTahminler.Columns.Count - currentGroupCount == 0)
                    {
                        // 1. Hemen Oyna butonuna tıklama
                        try
                        {
                            IWebElement hemenOynaButton = wait.Until(
                                ExpectedConditions.ElementToBeClickable(By.XPath("//button[contains(.,'Hemen Oyna')]")));
                            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                            js.ExecuteScript("arguments[0].click();", hemenOynaButton);
                            await Task.Delay(3000);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"'Hemen Oyna' butonu tıklanamadı: {ex.Message}",
                                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                        // 2. Onayla butonuna tıklama (title="Onayla")
                        try
                        {
                            IWebElement onaylaButton = wait.Until(
                                ExpectedConditions.ElementToBeClickable(By.XPath("//button[@title='Onayla']")));
                            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                            js.ExecuteScript("arguments[0].click();", onaylaButton);
                            await Task.Delay(3000);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"'Onayla' butonu tıklanamadı: {ex.Message}",
                                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                        // 3. Yeni Kupon Yap linkine tıklama
                        try
                        {
                            IWebElement yeniKuponLink = wait.Until(
                                ExpectedConditions.ElementToBeClickable(By.XPath("//a[contains(.,'Yeni Kupon Yap')]")));
                            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                            js.ExecuteScript("arguments[0].click();", yeniKuponLink);
                            await Task.Delay(3000);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"'Yeni Kupon Yap' linki tıklanamadı: {ex.Message}",
                                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                    // İşlenen sütunları ListView'den kaldır (soldan başlayarak)
                    for (int i = 0; i < currentGroupCount; i++)
                    {
                        foreach (ListViewItem item in listViewTahminler.Items)
                        {
                            if (item.SubItems.Count > 0)
                                item.SubItems.RemoveAt(0);
                        }
                        if (listViewTahminler.Columns.Count > 0)
                            listViewTahminler.Columns.RemoveAt(0);
                    }
                }

                MessageBox.Show("Tüm sütunlar başarıyla oynandı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kupon yapılırken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Giriş İşlemleri
        private async void btnGiris_Click(object sender, EventArgs e)
        {
            try
            {
                // Kullanıcıdan alınan giriş bilgileri
                string kullaniciAdi = txtKullaniciAdi.Text.Trim();
                string parola = txtParola.Text.Trim();

                if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(parola))
                {
                    MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await LoginToNesine(kullaniciAdi, parola);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async Task LoginToNesine(string kullaniciAdi, string parola)
        {
            driver.Navigate().GoToUrl("https://www.nesine.com/");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));

            try
            {
                // Doğru seçicileri kullanarak elementleri bulun
                var usernameField = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("input[data-test-id='header-username-input']")));
                var passwordField = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("input[data-test-id='header-password-input']")));
                var submitButton = wait.Until(ExpectedConditions.ElementToBeClickable(By.CssSelector("button[data-test-id='header-login-btn']")));

                usernameField.Clear();
                usernameField.SendKeys(kullaniciAdi);
                passwordField.Clear();
                passwordField.SendKeys(parola);

                // JavaScript ile butona tıklayın
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].click();", submitButton);

                await Task.Delay(7000); // Giriş işleminin tamamlanmasını bekle

                // Giriş başarılı mı kontrol et
                if (driver.Url.Contains("hesabim"))
                {
                    MessageBox.Show("Giriş başarılı!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var hataMesaji = driver.FindElements(By.CssSelector(".error-message"));
                    if (hataMesaji.Count > 0)
                    {
                        MessageBox.Show($"Giriş başarısız! Hata mesajı: {hataMesaji[0].Text}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("Giriş başarısız! Lütfen kullanıcı adı ve şifrenizi kontrol edin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (NoSuchElementException ex)
            {
                MessageBox.Show($"Element bulunamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (WebDriverTimeoutException ex)
            {
                MessageBox.Show($"Sayfa yüklenirken zaman aşımı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bilinmeyen hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion
    }
}