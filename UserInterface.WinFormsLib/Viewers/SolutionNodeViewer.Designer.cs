namespace Odl.Tools.Presentation.Viewers
{
    partial class SolutionNodeViewer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SolutionNodeViewer));
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.lvProjects = new System.Windows.Forms.ListView();
            this.smallImages = new System.Windows.Forms.ImageList(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.lvNeededReferences = new System.Windows.Forms.ListView();
            this.label3 = new System.Windows.Forms.Label();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBox1.Location = new System.Drawing.Point(7, 16);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(793, 20);
            this.textBox1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Solution:";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.splitContainer1);
            this.panel1.Location = new System.Drawing.Point(7, 42);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(793, 406);
            this.panel1.TabIndex = 2;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.lvProjects);
            this.splitContainer1.Panel1.Controls.Add(this.label2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.lvNeededReferences);
            this.splitContainer1.Panel2.Controls.Add(this.label3);
            this.splitContainer1.Size = new System.Drawing.Size(793, 406);
            this.splitContainer1.SplitterDistance = 389;
            this.splitContainer1.TabIndex = 0;
            // 
            // lvProjects
            // 
            this.lvProjects.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvProjects.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1});
            this.lvProjects.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.lvProjects.Location = new System.Drawing.Point(6, 21);
            this.lvProjects.Name = "lvProjects";
            this.lvProjects.Size = new System.Drawing.Size(380, 382);
            this.lvProjects.SmallImageList = this.smallImages;
            this.lvProjects.TabIndex = 1;
            this.lvProjects.UseCompatibleStateImageBehavior = false;
            this.lvProjects.View = System.Windows.Forms.View.Details;
            this.lvProjects.SizeChanged += new System.EventHandler(this.lvProjects_SizeChanged);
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
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Included projects";
            // 
            // lvNeededReferences
            // 
            this.lvNeededReferences.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvNeededReferences.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader2});
            this.lvNeededReferences.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.lvNeededReferences.Location = new System.Drawing.Point(6, 21);
            this.lvNeededReferences.Name = "lvNeededReferences";
            this.lvNeededReferences.Size = new System.Drawing.Size(391, 382);
            this.lvNeededReferences.SmallImageList = this.smallImages;
            this.lvNeededReferences.TabIndex = 2;
            this.lvNeededReferences.UseCompatibleStateImageBehavior = false;
            this.lvNeededReferences.View = System.Windows.Forms.View.Details;
            this.lvNeededReferences.SizeChanged += new System.EventHandler(this.lvNeededReferences_SizeChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "Needed references";
            // 
            // SolutionNodeViewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox1);
            this.Name = "SolutionNodeViewer";
            this.Size = new System.Drawing.Size(803, 451);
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

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ImageList smallImages;
        private System.Windows.Forms.ListView lvProjects;
        private System.Windows.Forms.ListView lvNeededReferences;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
    }
}
