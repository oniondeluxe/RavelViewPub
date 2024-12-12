namespace Odl.Tools.Presentation.Viewers
{
    partial class ReportViewer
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
            this.tvData = new System.Windows.Forms.TreeView();
            this.SuspendLayout();
            // 
            // tvData
            // 
            this.tvData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tvData.Location = new System.Drawing.Point(3, 3);
            this.tvData.Name = "tvData";
            this.tvData.Size = new System.Drawing.Size(915, 471);
            this.tvData.TabIndex = 1;
            // 
            // GuidConflictReportViewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tvData);
            this.Name = "GuidConflictReportViewer";
            this.Size = new System.Drawing.Size(921, 477);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TreeView tvData;
    }
}
