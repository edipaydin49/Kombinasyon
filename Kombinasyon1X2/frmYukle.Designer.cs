namespace Kombinasyon1X2
{
    partial class frmYukle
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnGiris = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtParola = new DevExpress.XtraEditors.TextEdit();
            this.txtKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.btnFile = new DevExpress.XtraEditors.ButtonEdit();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnKuponYap = new System.Windows.Forms.Button();
            this.btnVeriCek = new System.Windows.Forms.Button();
            this.txtResult = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dtListele = new System.Windows.Forms.DataGridView();
            this.panel3 = new System.Windows.Forms.Panel();
            this.listViewTahminler = new System.Windows.Forms.ListView();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtParola.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKullaniciAdi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnFile.Properties)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtListele)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnGiris);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtParola);
            this.groupBox1.Controls.Add(this.txtKullaniciAdi);
            this.groupBox1.Location = new System.Drawing.Point(3, 33);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(313, 80);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Kullanıcı Bilgileri";
            // 
            // btnGiris
            // 
            this.btnGiris.Location = new System.Drawing.Point(220, 19);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(75, 46);
            this.btnGiris.TabIndex = 2;
            this.btnGiris.Text = "Giriş";
            this.btnGiris.UseVisualStyleBackColor = true;
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Parola";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Kullanıcı Adı";
            // 
            // txtParola
            // 
            this.txtParola.EditValue = "Pl200815.";
            this.txtParola.Location = new System.Drawing.Point(77, 45);
            this.txtParola.Name = "txtParola";
            this.txtParola.Size = new System.Drawing.Size(137, 20);
            this.txtParola.TabIndex = 0;
            // 
            // txtKullaniciAdi
            // 
            this.txtKullaniciAdi.EditValue = "27286195640";
            this.txtKullaniciAdi.Location = new System.Drawing.Point(77, 19);
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(137, 20);
            this.txtKullaniciAdi.TabIndex = 0;
            // 
            // btnFile
            // 
            this.btnFile.Location = new System.Drawing.Point(3, 3);
            this.btnFile.Name = "btnFile";
            this.btnFile.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.btnFile.Size = new System.Drawing.Size(313, 20);
            this.btnFile.TabIndex = 1;
            this.btnFile.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.btnFile_ButtonClick);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnKuponYap);
            this.panel1.Controls.Add(this.btnVeriCek);
            this.panel1.Controls.Add(this.txtResult);
            this.panel1.Controls.Add(this.btnFile);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1144, 150);
            this.panel1.TabIndex = 2;
            // 
            // btnKuponYap
            // 
            this.btnKuponYap.Location = new System.Drawing.Point(354, 55);
            this.btnKuponYap.Name = "btnKuponYap";
            this.btnKuponYap.Size = new System.Drawing.Size(75, 58);
            this.btnKuponYap.TabIndex = 3;
            this.btnKuponYap.Text = "Kupon Yap";
            this.btnKuponYap.UseVisualStyleBackColor = true;
            this.btnKuponYap.Click += new System.EventHandler(this.btnKuponYap_Click);
            // 
            // btnVeriCek
            // 
            this.btnVeriCek.Location = new System.Drawing.Point(12, 121);
            this.btnVeriCek.Name = "btnVeriCek";
            this.btnVeriCek.Size = new System.Drawing.Size(304, 23);
            this.btnVeriCek.TabIndex = 2;
            this.btnVeriCek.Text = "Veri ÇEK";
            this.btnVeriCek.UseVisualStyleBackColor = true;
            this.btnVeriCek.Click += new System.EventHandler(this.btnVeriCek_Click);
            // 
            // txtResult
            // 
            this.txtResult.AutoSize = true;
            this.txtResult.Location = new System.Drawing.Point(389, 10);
            this.txtResult.Name = "txtResult";
            this.txtResult.Size = new System.Drawing.Size(40, 13);
            this.txtResult.TabIndex = 0;
            this.txtResult.Text = "LABEL";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dtListele);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 150);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(446, 320);
            this.panel2.TabIndex = 3;
            // 
            // dtListele
            // 
            this.dtListele.AllowUserToAddRows = false;
            this.dtListele.AllowUserToDeleteRows = false;
            this.dtListele.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtListele.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtListele.Location = new System.Drawing.Point(0, 0);
            this.dtListele.Name = "dtListele";
            this.dtListele.ReadOnly = true;
            this.dtListele.Size = new System.Drawing.Size(446, 320);
            this.dtListele.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.listViewTahminler);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(446, 150);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(698, 320);
            this.panel3.TabIndex = 4;
            // 
            // listViewTahminler
            // 
            this.listViewTahminler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewTahminler.HideSelection = false;
            this.listViewTahminler.Location = new System.Drawing.Point(0, 0);
            this.listViewTahminler.Name = "listViewTahminler";
            this.listViewTahminler.Size = new System.Drawing.Size(698, 320);
            this.listViewTahminler.TabIndex = 0;
            this.listViewTahminler.UseCompatibleStateImageBehavior = false;
            this.listViewTahminler.View = System.Windows.Forms.View.Details;
            // 
            // frmYukle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1144, 470);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "frmYukle";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yükle";
            this.Load += new System.EventHandler(this.frmYukle_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtParola.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKullaniciAdi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnFile.Properties)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtListele)).EndInit();
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private DevExpress.XtraEditors.TextEdit txtKullaniciAdi;
        private System.Windows.Forms.Button btnGiris;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.TextEdit txtParola;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private DevExpress.XtraEditors.ButtonEdit btnFile;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ListView listViewTahminler;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label txtResult;
        private System.Windows.Forms.DataGridView dtListele;
        private System.Windows.Forms.Button btnVeriCek;
        private System.Windows.Forms.Button btnKuponYap;
    }
}

