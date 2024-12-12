namespace Odl.Tools.Presentation.Viewers
{
    partial class NamespaceEditPanel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NamespaceEditPanel));
            this.lvPossibleProjects = new System.Windows.Forms.ListView();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.butRepair = new System.Windows.Forms.Button();
            this.txtNamespace = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lvPossibleProjects
            // 
            this.lvPossibleProjects.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvPossibleProjects.HideSelection = false;
            this.lvPossibleProjects.Location = new System.Drawing.Point(3, 62);
            this.lvPossibleProjects.Name = "lvPossibleProjects";
            this.lvPossibleProjects.Size = new System.Drawing.Size(730, 189);
            this.lvPossibleProjects.SmallImageList = this.imageList1;
            this.lvPossibleProjects.TabIndex = 12;
            this.lvPossibleProjects.UseCompatibleStateImageBehavior = false;
            this.lvPossibleProjects.View = System.Windows.Forms.View.List;
            this.lvPossibleProjects.SelectedIndexChanged += new System.EventHandler(this.lvPossibleProjects_SelectedIndexChanged);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "document.png");
            this.imageList1.Images.SetKeyName(1, "note.png");
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(0, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(115, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "Used in these projects:";
            // 
            // butRepair
            // 
            this.butRepair.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.butRepair.Location = new System.Drawing.Point(612, 257);
            this.butRepair.Name = "butRepair";
            this.butRepair.Size = new System.Drawing.Size(121, 23);
            this.butRepair.TabIndex = 13;
            this.butRepair.Text = "Modify";
            this.butRepair.UseVisualStyleBackColor = true;
            this.butRepair.Click += new System.EventHandler(this.butRepair_Click);
            // 
            // txtNamespace
            // 
            this.txtNamespace.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNamespace.Location = new System.Drawing.Point(7, 20);
            this.txtNamespace.Name = "txtNamespace";
            this.txtNamespace.Size = new System.Drawing.Size(729, 20);
            this.txtNamespace.TabIndex = 14;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(4, 4);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 13);
            this.label2.TabIndex = 15;
            this.label2.Text = "Namespace:";
            // 
            // NamespaceEditPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtNamespace);
            this.Controls.Add(this.butRepair);
            this.Controls.Add(this.lvPossibleProjects);
            this.Controls.Add(this.label1);
            this.Name = "NamespaceEditPanel";
            this.Size = new System.Drawing.Size(739, 564);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lvPossibleProjects;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Button butRepair;
        private System.Windows.Forms.TextBox txtNamespace;
        private System.Windows.Forms.Label label2;
    }
}
