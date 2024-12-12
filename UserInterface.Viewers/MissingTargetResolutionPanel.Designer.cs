namespace Odl.Tools.Presentation
{
    partial class MissingTargetResolutionPanel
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MissingTargetResolutionPanel));
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.lvPossibleProjects = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtHintPath = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "document.png");
            // 
            // lvPossibleProjects
            // 
            this.lvPossibleProjects.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvPossibleProjects.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1});
            this.lvPossibleProjects.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.lvPossibleProjects.Location = new System.Drawing.Point(7, 72);
            this.lvPossibleProjects.Name = "lvPossibleProjects";
            this.lvPossibleProjects.Size = new System.Drawing.Size(718, 436);
            this.lvPossibleProjects.SmallImageList = this.imageList1;
            this.lvPossibleProjects.TabIndex = 12;
            this.lvPossibleProjects.UseCompatibleStateImageBehavior = false;
            this.lvPossibleProjects.View = System.Windows.Forms.View.Details;
            this.lvPossibleProjects.DoubleClick += new System.EventHandler(this.lvPossibleProjects_DoubleClick);
            this.lvPossibleProjects.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lvPossibleProjects_MouseDoubleClick);
            this.lvPossibleProjects.Resize += new System.EventHandler(this.lvPossibleProjects_Resize);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Width = 200;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "Hint path:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "Possible projects:";
            // 
            // txtHintPath
            // 
            this.txtHintPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHintPath.Location = new System.Drawing.Point(7, 20);
            this.txtHintPath.Name = "txtHintPath";
            this.txtHintPath.Size = new System.Drawing.Size(718, 20);
            this.txtHintPath.TabIndex = 14;
            // 
            // MissingTargetResolutionPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.txtHintPath);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lvPossibleProjects);
            this.Controls.Add(this.label1);
            this.Name = "MissingTargetResolutionPanel";
            this.Size = new System.Drawing.Size(728, 511);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ListView lvPossibleProjects;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtHintPath;
        private System.Windows.Forms.ColumnHeader columnHeader1;
    }
}
