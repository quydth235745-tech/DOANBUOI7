namespace QuanLyHosting.Reports
{
    partial class frmThongKeDoanhThu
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
            reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            qlhtDataSet1 = new QLHTDataSet();
            ((System.ComponentModel.ISupportInitialize)qlhtDataSet1).BeginInit();
            SuspendLayout();
            // 
            // reportViewer1
            // 
            reportViewer1.Dock = DockStyle.Fill;
            reportViewer1.Location = new Point(0, 0);
            reportViewer1.Name = "reportViewer1";
            reportViewer1.ServerReport.BearerToken = null;
            reportViewer1.Size = new Size(926, 534);
            reportViewer1.TabIndex = 0;
            // 
            // qlhtDataSet1
            // 
            qlhtDataSet1.DataSetName = "QLHTDataSet";
            qlhtDataSet1.Namespace = "http://tempuri.org/QLHTDataSet.xsd";
            qlhtDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // frmThongKeDoanhThu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(926, 534);
            Controls.Add(reportViewer1);
            Name = "frmThongKeDoanhThu";
            Text = "frmThongKeDoanhThu";
            WindowState = FormWindowState.Maximized;
            Load += frmThongKeDoanhThu_Load;
            ((System.ComponentModel.ISupportInitialize)qlhtDataSet1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private QLHTDataSet qlhtDataSet1;
    }
}