namespace Kombinasyon1X2
{
    partial class frmFiltre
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
            this.dgvFiltre = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFiltre)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvFiltre
            // 
            this.dgvFiltre.Location = new System.Drawing.Point(35, 67);
            this.dgvFiltre.MainView = this.gridView1;
            this.dgvFiltre.Name = "dgvFiltre";
            this.dgvFiltre.Size = new System.Drawing.Size(400, 376);
            this.dgvFiltre.TabIndex = 0;
            this.dgvFiltre.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.GridControl = this.dgvFiltre;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // frmFiltre
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgvFiltre);
            this.Name = "frmFiltre";
            this.Size = new System.Drawing.Size(916, 489);
            this.Load += new System.EventHandler(this.frmFiltre_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFiltre)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl dgvFiltre;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
    }
}
