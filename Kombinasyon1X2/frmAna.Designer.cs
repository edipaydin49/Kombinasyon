namespace Kombinasyon1X2
{
    partial class frmAna
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.btnStartNew = new DevExpress.XtraBars.BarButtonItem();
            this.btnSave = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonStatusBar1 = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.ribbonPage2 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.listKuponBaslik = new System.Windows.Forms.ListBox();
            this.listMach = new System.Windows.Forms.ListBox();
            this.btnYeniListe = new DevExpress.XtraEditors.SimpleButton();
            this.btnSecilmisKupon = new DevExpress.XtraEditors.SimpleButton();
            this.btnKuponDuzenle = new DevExpress.XtraEditors.SimpleButton();
            this.btnYeniKuponYap = new DevExpress.XtraEditors.SimpleButton();
            this.pnlAnaSayfa = new DevExpress.XtraEditors.PanelControl();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAnaSayfa)).BeginInit();
            this.pnlAnaSayfa.SuspendLayout();
            this.SuspendLayout();
            // 
            // ribbonControl1
            // 
            this.ribbonControl1.ExpandCollapseItem.Id = 0;
            this.ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbonControl1.ExpandCollapseItem,
            this.ribbonControl1.SearchEditItem,
            this.btnStartNew,
            this.btnSave});
            this.ribbonControl1.Location = new System.Drawing.Point(0, 0);
            this.ribbonControl1.MaxItemId = 3;
            this.ribbonControl1.Name = "ribbonControl1";
            this.ribbonControl1.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.ribbonPage1});
            this.ribbonControl1.Size = new System.Drawing.Size(1260, 158);
            this.ribbonControl1.StatusBar = this.ribbonStatusBar1;
            // 
            // btnStartNew
            // 
            this.btnStartNew.Caption = "Start New";
            this.btnStartNew.Id = 1;
            this.btnStartNew.ImageOptions.Image = global::Kombinasyon1X2.Properties.Resources.reset_16x16;
            this.btnStartNew.ImageOptions.LargeImage = global::Kombinasyon1X2.Properties.Resources.reset_32x32;
            this.btnStartNew.Name = "btnStartNew";
            // 
            // btnSave
            // 
            this.btnSave.Caption = "Save";
            this.btnSave.Id = 2;
            this.btnSave.ImageOptions.Image = global::Kombinasyon1X2.Properties.Resources.save_16x16;
            this.btnSave.ImageOptions.LargeImage = global::Kombinasyon1X2.Properties.Resources.save_32x32;
            this.btnSave.Name = "btnSave";
            // 
            // ribbonPage1
            // 
            this.ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.ribbonPageGroup1});
            this.ribbonPage1.Name = "ribbonPage1";
            this.ribbonPage1.Text = "ribbonPage1";
            // 
            // ribbonPageGroup1
            // 
            this.ribbonPageGroup1.ItemLinks.Add(this.btnStartNew);
            this.ribbonPageGroup1.ItemLinks.Add(this.btnSave);
            this.ribbonPageGroup1.Name = "ribbonPageGroup1";
            this.ribbonPageGroup1.Text = "ribbonPageGroup1";
            // 
            // ribbonStatusBar1
            // 
            this.ribbonStatusBar1.Location = new System.Drawing.Point(0, 526);
            this.ribbonStatusBar1.Name = "ribbonStatusBar1";
            this.ribbonStatusBar1.Ribbon = this.ribbonControl1;
            this.ribbonStatusBar1.Size = new System.Drawing.Size(1260, 24);
            // 
            // ribbonPage2
            // 
            this.ribbonPage2.Name = "ribbonPage2";
            this.ribbonPage2.Text = "ribbonPage2";
            // 
            // listKuponBaslik
            // 
            this.listKuponBaslik.FormattingEnabled = true;
            this.listKuponBaslik.Location = new System.Drawing.Point(46, 21);
            this.listKuponBaslik.Name = "listKuponBaslik";
            this.listKuponBaslik.Size = new System.Drawing.Size(212, 290);
            this.listKuponBaslik.TabIndex = 0;
            this.listKuponBaslik.SelectedIndexChanged += new System.EventHandler(this.listKuponBaslik_SelectedIndexChanged);
            // 
            // listMach
            // 
            this.listMach.FormattingEnabled = true;
            this.listMach.Location = new System.Drawing.Point(292, 21);
            this.listMach.Name = "listMach";
            this.listMach.Size = new System.Drawing.Size(394, 290);
            this.listMach.TabIndex = 1;
            // 
            // btnYeniListe
            // 
            this.btnYeniListe.ImageOptions.Image = global::Kombinasyon1X2.Properties.Resources.pageorientationportrait_32x32;
            this.btnYeniListe.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter;
            this.btnYeniListe.Location = new System.Drawing.Point(779, 247);
            this.btnYeniListe.Name = "btnYeniListe";
            this.btnYeniListe.Size = new System.Drawing.Size(64, 64);
            this.btnYeniListe.TabIndex = 0;
            this.btnYeniListe.Text = "Yeni Liste";
            this.btnYeniListe.Click += new System.EventHandler(this.btnYeniListe_Click);
            // 
            // btnSecilmisKupon
            // 
            this.btnSecilmisKupon.ImageOptions.Image = global::Kombinasyon1X2.Properties.Resources.zoom_32x32;
            this.btnSecilmisKupon.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter;
            this.btnSecilmisKupon.Location = new System.Drawing.Point(779, 172);
            this.btnSecilmisKupon.Name = "btnSecilmisKupon";
            this.btnSecilmisKupon.Size = new System.Drawing.Size(64, 64);
            this.btnSecilmisKupon.TabIndex = 0;
            this.btnSecilmisKupon.Text = "Seçili";
            // 
            // btnKuponDuzenle
            // 
            this.btnKuponDuzenle.ImageOptions.Image = global::Kombinasyon1X2.Properties.Resources.task_32x32;
            this.btnKuponDuzenle.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.TopCenter;
            this.btnKuponDuzenle.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            this.btnKuponDuzenle.Location = new System.Drawing.Point(779, 97);
            this.btnKuponDuzenle.Name = "btnKuponDuzenle";
            this.btnKuponDuzenle.Size = new System.Drawing.Size(64, 64);
            this.btnKuponDuzenle.TabIndex = 0;
            this.btnKuponDuzenle.Text = "Düzenle";
            // 
            // btnYeniKuponYap
            // 
            this.btnYeniKuponYap.ImageOptions.Image = global::Kombinasyon1X2.Properties.Resources.pictureshapeoutlinecolor_32x32;
            this.btnYeniKuponYap.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.TopCenter;
            this.btnYeniKuponYap.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            this.btnYeniKuponYap.Location = new System.Drawing.Point(779, 21);
            this.btnYeniKuponYap.Name = "btnYeniKuponYap";
            this.btnYeniKuponYap.Size = new System.Drawing.Size(64, 64);
            this.btnYeniKuponYap.TabIndex = 0;
            this.btnYeniKuponYap.Text = "Yeni";
            this.btnYeniKuponYap.Click += new System.EventHandler(this.btnYeniKuponYap_Click);
            // 
            // pnlAnaSayfa
            // 
            this.pnlAnaSayfa.Controls.Add(this.listKuponBaslik);
            this.pnlAnaSayfa.Controls.Add(this.btnYeniListe);
            this.pnlAnaSayfa.Controls.Add(this.listMach);
            this.pnlAnaSayfa.Controls.Add(this.btnSecilmisKupon);
            this.pnlAnaSayfa.Controls.Add(this.btnYeniKuponYap);
            this.pnlAnaSayfa.Controls.Add(this.btnKuponDuzenle);
            this.pnlAnaSayfa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAnaSayfa.Location = new System.Drawing.Point(0, 158);
            this.pnlAnaSayfa.Name = "pnlAnaSayfa";
            this.pnlAnaSayfa.Size = new System.Drawing.Size(1260, 368);
            this.pnlAnaSayfa.TabIndex = 5;
            // 
            // frmAna
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1260, 550);
            this.Controls.Add(this.pnlAnaSayfa);
            this.Controls.Add(this.ribbonStatusBar1);
            this.Controls.Add(this.ribbonControl1);
            this.IconOptions.ShowIcon = false;
            this.Name = "frmAna";
            this.Ribbon = this.ribbonControl1;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.StatusBar = this.ribbonStatusBar1;
            this.Load += new System.EventHandler(this.XtraForm1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAnaSayfa)).EndInit();
            this.pnlAnaSayfa.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar1;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage2;
        private DevExpress.XtraBars.BarButtonItem btnStartNew;
        private DevExpress.XtraBars.BarButtonItem btnSave;
        private System.Windows.Forms.ListBox listKuponBaslik;
        private System.Windows.Forms.ListBox listMach;
        private DevExpress.XtraEditors.SimpleButton btnYeniListe;
        private DevExpress.XtraEditors.SimpleButton btnSecilmisKupon;
        private DevExpress.XtraEditors.SimpleButton btnKuponDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnYeniKuponYap;
        private DevExpress.XtraEditors.PanelControl pnlAnaSayfa;
    }
}