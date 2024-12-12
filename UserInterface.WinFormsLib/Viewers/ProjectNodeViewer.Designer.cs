namespace Odl.Tools.Presentation.Viewers
{
    partial class ProjectNodeViewer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProjectNodeViewer));
            this.panel1 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.lvSolutionUsages = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.smallImages = new System.Windows.Forms.ImageList(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.lvNeededReferences = new System.Windows.Forms.ListView();
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtProject = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtNamespace = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtLayer = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtExpectedName = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.splitContainer1);
            this.panel1.Location = new System.Drawing.Point(6, 201);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(709, 355);
            this.panel1.TabIndex = 5;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.lvSolutionUsages);
            this.splitContainer1.Panel1.Controls.Add(this.label2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.lvNeededReferences);
            this.splitContainer1.Panel2.Controls.Add(this.label3);
            this.splitContainer1.Size = new System.Drawing.Size(709, 355);
            this.splitContainer1.SplitterDistance = 343;
            this.splitContainer1.TabIndex = 0;
            // 
            // lvSolutionUsages
            // 
            this.lvSolutionUsages.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvSolutionUsages.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1});
            this.lvSolutionUsages.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.lvSolutionUsages.Location = new System.Drawing.Point(6, 25);
            this.lvSolutionUsages.Name = "lvSolutionUsages";
            this.lvSolutionUsages.Size = new System.Drawing.Size(334, 327);
            this.lvSolutionUsages.SmallImageList = this.smallImages;
            this.lvSolutionUsages.TabIndex = 1;
            this.lvSolutionUsages.UseCompatibleStateImageBehavior = false;
            this.lvSolutionUsages.View = System.Windows.Forms.View.Details;
            this.lvSolutionUsages.SizeChanged += new System.EventHandler(this.lvSolutionUsages_SizeChanged);
            // 
            // smallImages
            // 
            this.smallImages.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("smallImages.ImageStream")));
            this.smallImages.TransparentColor = System.Drawing.Color.Transparent;
            this.smallImages.Images.SetKeyName(0, "note.png");
            this.smallImages.Images.SetKeyName(1, "note_add.png");
            this.smallImages.Images.SetKeyName(2, "note_delete.png");
            this.smallImages.Images.SetKeyName(3, "note_edit.png");
            this.smallImages.Images.SetKeyName(4, "note_error.png");
            this.smallImages.Images.SetKeyName(5, "note_find.png");
            this.smallImages.Images.SetKeyName(6, "note_information.png");
            this.smallImages.Images.SetKeyName(7, "note_new.png");
            this.smallImages.Images.SetKeyName(8, "note_ok.png");
            this.smallImages.Images.SetKeyName(9, "note_pinned.png");
            this.smallImages.Images.SetKeyName(10, "note_plain.png");
            this.smallImages.Images.SetKeyName(11, "note_warning.png");
            this.smallImages.Images.SetKeyName(12, "note_view.png");
            this.smallImages.Images.SetKeyName(13, "document.png");
            this.smallImages.Images.SetKeyName(14, "document_add.png");
            this.smallImages.Images.SetKeyName(15, "document_attachment.png");
            this.smallImages.Images.SetKeyName(16, "document_certificate.png");
            this.smallImages.Images.SetKeyName(17, "document_chart.png");
            this.smallImages.Images.SetKeyName(18, "document_check.png");
            this.smallImages.Images.SetKeyName(19, "document_connection.png");
            this.smallImages.Images.SetKeyName(20, "document_cup.png");
            this.smallImages.Images.SetKeyName(21, "document_delete.png");
            this.smallImages.Images.SetKeyName(22, "document_dirty.png");
            this.smallImages.Images.SetKeyName(23, "document_down.png");
            this.smallImages.Images.SetKeyName(24, "document_edit.png");
            this.smallImages.Images.SetKeyName(25, "document_error.png");
            this.smallImages.Images.SetKeyName(26, "document_exchange.png");
            this.smallImages.Images.SetKeyName(27, "document_find.png");
            this.smallImages.Images.SetKeyName(28, "document_forbidden.png");
            this.smallImages.Images.SetKeyName(29, "document_gear.png");
            this.smallImages.Images.SetKeyName(30, "document_heart.png");
            this.smallImages.Images.SetKeyName(31, "document_info.png");
            this.smallImages.Images.SetKeyName(32, "document_into.png");
            this.smallImages.Images.SetKeyName(33, "document_lock.png");
            this.smallImages.Images.SetKeyName(34, "document_music.png");
            this.smallImages.Images.SetKeyName(35, "document_new.png");
            this.smallImages.Images.SetKeyName(36, "document_notebook.png");
            this.smallImages.Images.SetKeyName(37, "document_ok.png");
            this.smallImages.Images.SetKeyName(38, "document_out.png");
            this.smallImages.Images.SetKeyName(39, "document_pinned.png");
            this.smallImages.Images.SetKeyName(40, "document_plain.png");
            this.smallImages.Images.SetKeyName(41, "document_plain_green.png");
            this.smallImages.Images.SetKeyName(42, "document_plain_new.png");
            this.smallImages.Images.SetKeyName(43, "document_plain_red.png");
            this.smallImages.Images.SetKeyName(44, "document_plain_yellow.png");
            this.smallImages.Images.SetKeyName(45, "document_preferences.png");
            this.smallImages.Images.SetKeyName(46, "document_pulse.png");
            this.smallImages.Images.SetKeyName(47, "document_refresh.png");
            this.smallImages.Images.SetKeyName(48, "document_stop.png");
            this.smallImages.Images.SetKeyName(49, "document_text.png");
            this.smallImages.Images.SetKeyName(50, "document_time.png");
            this.smallImages.Images.SetKeyName(51, "document_up.png");
            this.smallImages.Images.SetKeyName(52, "document_warning.png");
            this.smallImages.Images.SetKeyName(53, "document_view.png");
            this.smallImages.Images.SetKeyName(54, "document_zoom_in.png");
            this.smallImages.Images.SetKeyName(55, "document_zoom_out.png");
            this.smallImages.Images.SetKeyName(56, "jar.png");
            this.smallImages.Images.SetKeyName(57, "component_blue.png");
            this.smallImages.Images.SetKeyName(58, "component_blue_add.png");
            this.smallImages.Images.SetKeyName(59, "component_blue_delete.png");
            this.smallImages.Images.SetKeyName(60, "component_blue_edit.png");
            this.smallImages.Images.SetKeyName(61, "component_blue_find.png");
            this.smallImages.Images.SetKeyName(62, "component_blue_new.png");
            this.smallImages.Images.SetKeyName(63, "component_blue_preferences.png");
            this.smallImages.Images.SetKeyName(64, "component_blue_replace.png");
            this.smallImages.Images.SetKeyName(65, "component_blue_view.png");
            this.smallImages.Images.SetKeyName(66, "component_green.png");
            this.smallImages.Images.SetKeyName(67, "component_red.png");
            this.smallImages.Images.SetKeyName(68, "component_yellow.png");
            this.smallImages.Images.SetKeyName(69, "components.png");
            this.smallImages.Images.SetKeyName(70, "jar_new.png");
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Used by:";
            // 
            // lvNeededReferences
            // 
            this.lvNeededReferences.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvNeededReferences.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader2});
            this.lvNeededReferences.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.lvNeededReferences.Location = new System.Drawing.Point(6, 25);
            this.lvNeededReferences.Name = "lvNeededReferences";
            this.lvNeededReferences.Size = new System.Drawing.Size(353, 327);
            this.lvNeededReferences.SmallImageList = this.smallImages;
            this.lvNeededReferences.TabIndex = 2;
            this.lvNeededReferences.UseCompatibleStateImageBehavior = false;
            this.lvNeededReferences.View = System.Windows.Forms.View.Details;
            this.lvNeededReferences.SizeChanged += new System.EventHandler(this.lvNeededReferences_SizeChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "Using:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Project:";
            // 
            // txtProject
            // 
            this.txtProject.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProject.Location = new System.Drawing.Point(6, 20);
            this.txtProject.Name = "txtProject";
            this.txtProject.Size = new System.Drawing.Size(709, 20);
            this.txtProject.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 50);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Root namespace:";
            // 
            // txtNamespace
            // 
            this.txtNamespace.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNamespace.Location = new System.Drawing.Point(6, 66);
            this.txtNamespace.Name = "txtNamespace";
            this.txtNamespace.Size = new System.Drawing.Size(709, 20);
            this.txtNamespace.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(3, 96);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "Output name:";
            // 
            // txtOutput
            // 
            this.txtOutput.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOutput.Location = new System.Drawing.Point(6, 112);
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.Size = new System.Drawing.Size(709, 20);
            this.txtOutput.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(3, 142);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(36, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "Layer:";
            // 
            // txtLayer
            // 
            this.txtLayer.Location = new System.Drawing.Point(6, 158);
            this.txtLayer.Name = "txtLayer";
            this.txtLayer.Size = new System.Drawing.Size(236, 20);
            this.txtLayer.TabIndex = 10;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(245, 142);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(84, 13);
            this.label7.TabIndex = 13;
            this.label7.Text = "Expected name:";
            // 
            // txtExpectedName
            // 
            this.txtExpectedName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtExpectedName.Location = new System.Drawing.Point(248, 158);
            this.txtExpectedName.Name = "txtExpectedName";
            this.txtExpectedName.Size = new System.Drawing.Size(467, 20);
            this.txtExpectedName.TabIndex = 12;
            // 
            // ProjectNodeViewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtExpectedName);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtLayer);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtOutput);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtNamespace);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtProject);
            this.Name = "ProjectNodeViewer";
            this.Size = new System.Drawing.Size(718, 559);
            this.panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ListView lvSolutionUsages;
        private System.Windows.Forms.ImageList smallImages;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListView lvNeededReferences;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtProject;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtNamespace;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtLayer;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtExpectedName;
    }
}
