namespace Kombinasyon1X2
{
    partial class frmYeniKupon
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblBaslik = new System.Windows.Forms.Label();
            this.dgvMatches = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.repositoryItemCheckEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.repositoryItemCheckEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.repositoryItemCheckEdit3 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.btnGeri1 = new DevExpress.XtraEditors.SimpleButton();
            this.btnIleri1 = new DevExpress.XtraEditors.SimpleButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblUcluSecimSayisi = new System.Windows.Forms.Label();
            this.lblCiftliSecimSayisi = new System.Windows.Forms.Label();
            this.lblTekliSecimSayisi = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblKolonSayisi = new System.Windows.Forms.Label();
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatches)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.Location = new System.Drawing.Point(20, 35);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(46, 15);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Başlık";
            // 
            // dgvMatches
            // 
            this.dgvMatches.Location = new System.Drawing.Point(15, 57);
            this.dgvMatches.MainView = this.gridView1;
            this.dgvMatches.Name = "dgvMatches";
            this.dgvMatches.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemCheckEdit1,
            this.repositoryItemCheckEdit2,
            this.repositoryItemCheckEdit3});
            this.dgvMatches.Size = new System.Drawing.Size(439, 390);
            this.dgvMatches.TabIndex = 1;
            this.dgvMatches.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.GridControl = this.dgvMatches;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.CellValueChanging += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.gridView1_CellValueChanging);
            // 
            // repositoryItemCheckEdit1
            // 
            this.repositoryItemCheckEdit1.AutoHeight = false;
            this.repositoryItemCheckEdit1.Name = "repositoryItemCheckEdit1";
            // 
            // repositoryItemCheckEdit2
            // 
            this.repositoryItemCheckEdit2.AutoHeight = false;
            this.repositoryItemCheckEdit2.Name = "repositoryItemCheckEdit2";
            // 
            // repositoryItemCheckEdit3
            // 
            this.repositoryItemCheckEdit3.AutoHeight = false;
            this.repositoryItemCheckEdit3.Name = "repositoryItemCheckEdit3";
            // 
            // btnGeri1
            // 
            this.btnGeri1.ImageOptions.Image = global::Kombinasyon1X2.Properties.Resources.undo_32x32;
            this.btnGeri1.Location = new System.Drawing.Point(492, 450);
            this.btnGeri1.Name = "btnGeri1";
            this.btnGeri1.Size = new System.Drawing.Size(90, 40);
            this.btnGeri1.TabIndex = 4;
            this.btnGeri1.Text = "Geri";
            this.btnGeri1.Click += new System.EventHandler(this.btnGeri1_Click);
            // 
            // btnIleri1
            // 
            this.btnIleri1.ImageOptions.Image = global::Kombinasyon1X2.Properties.Resources.redo_32x32;
            this.btnIleri1.Location = new System.Drawing.Point(614, 450);
            this.btnIleri1.Name = "btnIleri1";
            this.btnIleri1.Size = new System.Drawing.Size(90, 40);
            this.btnIleri1.TabIndex = 5;
            this.btnIleri1.Text = "İleri";
            this.btnIleri1.Click += new System.EventHandler(this.btnIleri1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(12, 451);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 15);
            this.label1.TabIndex = 6;
            this.label1.Text = "Üçlü Seçim";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(13, 475);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 15);
            this.label2.TabIndex = 7;
            this.label2.Text = "Çiftli Seçim";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(11, 498);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 15);
            this.label3.TabIndex = 7;
            this.label3.Text = "Tekli Seçim";
            // 
            // lblUcluSecimSayisi
            // 
            this.lblUcluSecimSayisi.AutoSize = true;
            this.lblUcluSecimSayisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblUcluSecimSayisi.Location = new System.Drawing.Point(83, 454);
            this.lblUcluSecimSayisi.Name = "lblUcluSecimSayisi";
            this.lblUcluSecimSayisi.Size = new System.Drawing.Size(0, 15);
            this.lblUcluSecimSayisi.TabIndex = 6;
            // 
            // lblCiftliSecimSayisi
            // 
            this.lblCiftliSecimSayisi.AutoSize = true;
            this.lblCiftliSecimSayisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCiftliSecimSayisi.Location = new System.Drawing.Point(84, 477);
            this.lblCiftliSecimSayisi.Name = "lblCiftliSecimSayisi";
            this.lblCiftliSecimSayisi.Size = new System.Drawing.Size(0, 15);
            this.lblCiftliSecimSayisi.TabIndex = 7;
            // 
            // lblTekliSecimSayisi
            // 
            this.lblTekliSecimSayisi.AutoSize = true;
            this.lblTekliSecimSayisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTekliSecimSayisi.Location = new System.Drawing.Point(84, 498);
            this.lblTekliSecimSayisi.Name = "lblTekliSecimSayisi";
            this.lblTekliSecimSayisi.Size = new System.Drawing.Size(0, 15);
            this.lblTekliSecimSayisi.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(222, 450);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 15);
            this.label4.TabIndex = 8;
            this.label4.Text = "Toplam Kolon";
            // 
            // lblKolonSayisi
            // 
            this.lblKolonSayisi.AutoSize = true;
            this.lblKolonSayisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKolonSayisi.Location = new System.Drawing.Point(258, 470);
            this.lblKolonSayisi.Name = "lblKolonSayisi";
            this.lblKolonSayisi.Size = new System.Drawing.Size(0, 15);
            this.lblKolonSayisi.TabIndex = 8;
            // 
            // groupControl1
            // 
            this.groupControl1.Controls.Add(this.dgvMatches);
            this.groupControl1.Controls.Add(this.btnIleri1);
            this.groupControl1.Controls.Add(this.btnGeri1);
            this.groupControl1.Controls.Add(this.lblKolonSayisi);
            this.groupControl1.Controls.Add(this.lblBaslik);
            this.groupControl1.Controls.Add(this.label4);
            this.groupControl1.Controls.Add(this.label1);
            this.groupControl1.Controls.Add(this.lblTekliSecimSayisi);
            this.groupControl1.Controls.Add(this.label2);
            this.groupControl1.Controls.Add(this.lblCiftliSecimSayisi);
            this.groupControl1.Controls.Add(this.lblUcluSecimSayisi);
            this.groupControl1.Controls.Add(this.label3);
            this.groupControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupControl1.Location = new System.Drawing.Point(0, 0);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(1091, 534);
            this.groupControl1.TabIndex = 9;
            this.groupControl1.Text = "Bülten Seçim";
            // 
            // frmYeniKupon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupControl1);
            this.Name = "frmYeniKupon";
            this.Size = new System.Drawing.Size(1091, 534);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatches)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            this.groupControl1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private DevExpress.XtraGrid.GridControl dgvMatches;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEdit1;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEdit2;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEdit3;
        private DevExpress.XtraEditors.SimpleButton btnGeri1;
        private DevExpress.XtraEditors.SimpleButton btnIleri1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblUcluSecimSayisi;
        private System.Windows.Forms.Label lblCiftliSecimSayisi;
        private System.Windows.Forms.Label lblTekliSecimSayisi;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblKolonSayisi;
        private DevExpress.XtraEditors.GroupControl groupControl1;
    }
}
