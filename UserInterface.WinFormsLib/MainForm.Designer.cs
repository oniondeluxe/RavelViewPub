namespace Odl.Tools.Presentation
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.butLoad = new System.Windows.Forms.Button();
            this.txtPath = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tabControl1 = new VSControls.UxTabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tvSolutions = new System.Windows.Forms.TreeView();
            this.tvImages = new System.Windows.Forms.ImageList(this.components);
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tvProjects = new System.Windows.Forms.TreeView();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.tvLayers = new System.Windows.Forms.TreeView();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.tvNamespaces = new System.Windows.Forms.TreeView();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.lvHistory = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.lvReports = new System.Windows.Forms.ListView();
            this.lvImageList = new System.Windows.Forms.ImageList(this.components);
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.helpTextLabel = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.filterModeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.button1 = new System.Windows.Forms.Button();
            this.txtSvnPath = new System.Windows.Forms.TextBox();
            this.lblVersion = new System.Windows.Forms.Label();
            this.mnuProjectView = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tspEditItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.tabPage6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.mnuProjectView.SuspendLayout();
            this.SuspendLayout();
            // 
            // butLoad
            // 
            this.butLoad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.butLoad.Location = new System.Drawing.Point(1097, 39);
            this.butLoad.Name = "butLoad";
            this.butLoad.Size = new System.Drawing.Size(75, 23);
            this.butLoad.TabIndex = 0;
            this.butLoad.Text = "Load";
            this.butLoad.UseVisualStyleBackColor = true;
            this.butLoad.Click += new System.EventHandler(this.butLoad_Click);
            // 
            // txtPath
            // 
            this.txtPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPath.Location = new System.Drawing.Point(12, 39);
            this.txtPath.Name = "txtPath";
            this.txtPath.Size = new System.Drawing.Size(1015, 20);
            this.txtPath.TabIndex = 1;
            this.txtPath.TextChanged += new System.EventHandler(this.txtPath_TextChanged);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.splitContainer1);
            this.panel1.Location = new System.Drawing.Point(12, 68);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1160, 541);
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
            this.splitContainer1.Panel1.Controls.Add(this.tabControl1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(1160, 541);
            this.splitContainer1.SplitterDistance = 514;
            this.splitContainer1.TabIndex = 0;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Controls.Add(this.tabPage6);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.ImageList = this.tvImages;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(514, 541);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.tvSolutions);
            this.tabPage1.ImageIndex = 43;
            this.tabPage1.Location = new System.Drawing.Point(4, 4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(506, 514);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Solutions";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tvSolutions
            // 
            this.tvSolutions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvSolutions.HideSelection = false;
            this.tvSolutions.ImageIndex = 0;
            this.tvSolutions.ImageList = this.tvImages;
            this.tvSolutions.Location = new System.Drawing.Point(3, 3);
            this.tvSolutions.Name = "tvSolutions";
            this.tvSolutions.SelectedImageIndex = 0;
            this.tvSolutions.Size = new System.Drawing.Size(500, 508);
            this.tvSolutions.TabIndex = 1;
            // 
            // tvImages
            // 
            this.tvImages.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("tvImages.ImageStream")));
            this.tvImages.TransparentColor = System.Drawing.Color.Transparent;
            this.tvImages.Images.SetKeyName(0, "document.png");
            this.tvImages.Images.SetKeyName(1, "document_add.png");
            this.tvImages.Images.SetKeyName(2, "document_attachment.png");
            this.tvImages.Images.SetKeyName(3, "document_certificate.png");
            this.tvImages.Images.SetKeyName(4, "document_chart.png");
            this.tvImages.Images.SetKeyName(5, "document_check.png");
            this.tvImages.Images.SetKeyName(6, "document_connection.png");
            this.tvImages.Images.SetKeyName(7, "document_cup.png");
            this.tvImages.Images.SetKeyName(8, "document_delete.png");
            this.tvImages.Images.SetKeyName(9, "document_dirty.png");
            this.tvImages.Images.SetKeyName(10, "document_down.png");
            this.tvImages.Images.SetKeyName(11, "document_edit.png");
            this.tvImages.Images.SetKeyName(12, "document_error.png");
            this.tvImages.Images.SetKeyName(13, "document_find.png");
            this.tvImages.Images.SetKeyName(14, "document_forbidden.png");
            this.tvImages.Images.SetKeyName(15, "document_gear.png");
            this.tvImages.Images.SetKeyName(16, "document_heart.png");
            this.tvImages.Images.SetKeyName(17, "document_information.png");
            this.tvImages.Images.SetKeyName(18, "document_into.png");
            this.tvImages.Images.SetKeyName(19, "document_lock.png");
            this.tvImages.Images.SetKeyName(20, "document_music.png");
            this.tvImages.Images.SetKeyName(21, "document_new.png");
            this.tvImages.Images.SetKeyName(22, "document_notebook.png");
            this.tvImages.Images.SetKeyName(23, "document_ok.png");
            this.tvImages.Images.SetKeyName(24, "document_out.png");
            this.tvImages.Images.SetKeyName(25, "document_pinned.png");
            this.tvImages.Images.SetKeyName(26, "document_plain.png");
            this.tvImages.Images.SetKeyName(27, "document_plain_blue.png");
            this.tvImages.Images.SetKeyName(28, "document_plain_green.png");
            this.tvImages.Images.SetKeyName(29, "document_plain_new.png");
            this.tvImages.Images.SetKeyName(30, "document_plain_red.png");
            this.tvImages.Images.SetKeyName(31, "document_plain_yellow.png");
            this.tvImages.Images.SetKeyName(32, "document_preferences.png");
            this.tvImages.Images.SetKeyName(33, "document_pulse.png");
            this.tvImages.Images.SetKeyName(34, "document_refresh.png");
            this.tvImages.Images.SetKeyName(35, "document_stop.png");
            this.tvImages.Images.SetKeyName(36, "document_text.png");
            this.tvImages.Images.SetKeyName(37, "document_time.png");
            this.tvImages.Images.SetKeyName(38, "document_up.png");
            this.tvImages.Images.SetKeyName(39, "document_warning.png");
            this.tvImages.Images.SetKeyName(40, "document_view.png");
            this.tvImages.Images.SetKeyName(41, "document_zoom_in.png");
            this.tvImages.Images.SetKeyName(42, "document_zoom_out.png");
            this.tvImages.Images.SetKeyName(43, "jar.png");
            this.tvImages.Images.SetKeyName(44, "jar_add.png");
            this.tvImages.Images.SetKeyName(45, "jar_bean.png");
            this.tvImages.Images.SetKeyName(46, "jar_bean_add.png");
            this.tvImages.Images.SetKeyName(47, "jar_bean_delete.png");
            this.tvImages.Images.SetKeyName(48, "jar_bean_edit.png");
            this.tvImages.Images.SetKeyName(49, "jar_bean_enterprise.png");
            this.tvImages.Images.SetKeyName(50, "jar_bean_enterprise_add.png");
            this.tvImages.Images.SetKeyName(51, "jar_bean_enterprise_delete.png");
            this.tvImages.Images.SetKeyName(52, "jar_bean_enterprise_edit.png");
            this.tvImages.Images.SetKeyName(53, "jar_bean_enterprise_preferences.png");
            this.tvImages.Images.SetKeyName(54, "jar_bean_enterprise_view.png");
            this.tvImages.Images.SetKeyName(55, "jar_bean_into.png");
            this.tvImages.Images.SetKeyName(56, "jar_bean_new.png");
            this.tvImages.Images.SetKeyName(57, "jar_bean_out.png");
            this.tvImages.Images.SetKeyName(58, "jar_bean_preferences.png");
            this.tvImages.Images.SetKeyName(59, "jar_bean_view.png");
            this.tvImages.Images.SetKeyName(60, "jar_delete.png");
            this.tvImages.Images.SetKeyName(61, "jar_earth.png");
            this.tvImages.Images.SetKeyName(62, "jar_earth_add.png");
            this.tvImages.Images.SetKeyName(63, "jar_earth_delete.png");
            this.tvImages.Images.SetKeyName(64, "jar_earth_edit.png");
            this.tvImages.Images.SetKeyName(65, "jar_earth_into.png");
            this.tvImages.Images.SetKeyName(66, "jar_earth_out.png");
            this.tvImages.Images.SetKeyName(67, "jar_earth_preferences.png");
            this.tvImages.Images.SetKeyName(68, "jar_earth_view.png");
            this.tvImages.Images.SetKeyName(69, "jar_edit.png");
            this.tvImages.Images.SetKeyName(70, "jar_into.png");
            this.tvImages.Images.SetKeyName(71, "jar_new.png");
            this.tvImages.Images.SetKeyName(72, "jar_out.png");
            this.tvImages.Images.SetKeyName(73, "jar_preferences.png");
            this.tvImages.Images.SetKeyName(74, "jar_view.png");
            this.tvImages.Images.SetKeyName(75, "note.png");
            this.tvImages.Images.SetKeyName(76, "note_add.png");
            this.tvImages.Images.SetKeyName(77, "note_block.png");
            this.tvImages.Images.SetKeyName(78, "note_delete.png");
            this.tvImages.Images.SetKeyName(79, "note_edit.png");
            this.tvImages.Images.SetKeyName(80, "note_error.png");
            this.tvImages.Images.SetKeyName(81, "note_find.png");
            this.tvImages.Images.SetKeyName(82, "note_information.png");
            this.tvImages.Images.SetKeyName(83, "note_new.png");
            this.tvImages.Images.SetKeyName(84, "note_ok.png");
            this.tvImages.Images.SetKeyName(85, "note_pinned.png");
            this.tvImages.Images.SetKeyName(86, "note_plain.png");
            this.tvImages.Images.SetKeyName(87, "note_warning.png");
            this.tvImages.Images.SetKeyName(88, "note_view.png");
            this.tvImages.Images.SetKeyName(89, "cube_molecule.png");
            this.tvImages.Images.SetKeyName(90, "layout_horizontal.png");
            this.tvImages.Images.SetKeyName(91, "scroll.png");
            this.tvImages.Images.SetKeyName(92, "scroll_add.png");
            this.tvImages.Images.SetKeyName(93, "scroll_delete.png");
            this.tvImages.Images.SetKeyName(94, "scroll_edit.png");
            this.tvImages.Images.SetKeyName(95, "scroll_error.png");
            this.tvImages.Images.SetKeyName(96, "scroll_information.png");
            this.tvImages.Images.SetKeyName(97, "scroll_ok.png");
            this.tvImages.Images.SetKeyName(98, "scroll_preferences.png");
            this.tvImages.Images.SetKeyName(99, "scroll_refresh.png");
            this.tvImages.Images.SetKeyName(100, "scroll_replace.png");
            this.tvImages.Images.SetKeyName(101, "scroll_run.png");
            this.tvImages.Images.SetKeyName(102, "scroll_stop.png");
            this.tvImages.Images.SetKeyName(103, "scroll_warning.png");
            this.tvImages.Images.SetKeyName(104, "scroll_view.png");
            this.tvImages.Images.SetKeyName(105, "scroll2.png");
            this.tvImages.Images.SetKeyName(106, "scroll2_add.png");
            this.tvImages.Images.SetKeyName(107, "scroll2_delete.png");
            this.tvImages.Images.SetKeyName(108, "scroll2_edit.png");
            this.tvImages.Images.SetKeyName(109, "code_cplusplus.png");
            this.tvImages.Images.SetKeyName(110, "code_csharp.png");
            this.tvImages.Images.SetKeyName(111, "clock.png");
            this.tvImages.Images.SetKeyName(112, "folder_document.png");
            this.tvImages.Images.SetKeyName(113, "presentation.png");
            this.tvImages.Images.SetKeyName(114, "branch_delete.png");
            this.tvImages.Images.SetKeyName(115, "led_white.png");
            this.tvImages.Images.SetKeyName(116, "box.ico");
            this.tvImages.Images.SetKeyName(117, "history.png");
            this.tvImages.Images.SetKeyName(118, "chart_pie.png");
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.tvProjects);
            this.tabPage2.ImageIndex = 0;
            this.tabPage2.Location = new System.Drawing.Point(4, 4);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(506, 514);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Projects";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tvProjects
            // 
            this.tvProjects.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvProjects.HideSelection = false;
            this.tvProjects.ImageIndex = 0;
            this.tvProjects.ImageList = this.tvImages;
            this.tvProjects.Location = new System.Drawing.Point(3, 3);
            this.tvProjects.Name = "tvProjects";
            this.tvProjects.SelectedImageIndex = 0;
            this.tvProjects.Size = new System.Drawing.Size(500, 508);
            this.tvProjects.TabIndex = 0;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.tvLayers);
            this.tabPage3.ImageIndex = 90;
            this.tabPage3.Location = new System.Drawing.Point(4, 4);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(506, 514);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Layers";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // tvLayers
            // 
            this.tvLayers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvLayers.HideSelection = false;
            this.tvLayers.ImageIndex = 0;
            this.tvLayers.ImageList = this.tvImages;
            this.tvLayers.Location = new System.Drawing.Point(3, 3);
            this.tvLayers.Name = "tvLayers";
            this.tvLayers.SelectedImageIndex = 0;
            this.tvLayers.Size = new System.Drawing.Size(500, 508);
            this.tvLayers.TabIndex = 0;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.tvNamespaces);
            this.tabPage4.ImageIndex = 91;
            this.tabPage4.Location = new System.Drawing.Point(4, 4);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(506, 514);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Namespaces";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // tvNamespaces
            // 
            this.tvNamespaces.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvNamespaces.HideSelection = false;
            this.tvNamespaces.ImageIndex = 0;
            this.tvNamespaces.ImageList = this.tvImages;
            this.tvNamespaces.Location = new System.Drawing.Point(3, 3);
            this.tvNamespaces.Name = "tvNamespaces";
            this.tvNamespaces.SelectedImageIndex = 0;
            this.tvNamespaces.Size = new System.Drawing.Size(500, 508);
            this.tvNamespaces.TabIndex = 0;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.lvHistory);
            this.tabPage5.ImageIndex = 117;
            this.tabPage5.Location = new System.Drawing.Point(4, 4);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Size = new System.Drawing.Size(506, 514);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "Change tracking";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // lvHistory
            // 
            this.lvHistory.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3});
            this.lvHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvHistory.FullRowSelect = true;
            this.lvHistory.HideSelection = false;
            this.lvHistory.Location = new System.Drawing.Point(0, 0);
            this.lvHistory.Name = "lvHistory";
            this.lvHistory.Size = new System.Drawing.Size(506, 514);
            this.lvHistory.SmallImageList = this.tvImages;
            this.lvHistory.TabIndex = 0;
            this.lvHistory.UseCompatibleStateImageBehavior = false;
            this.lvHistory.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Rev";
            this.columnHeader1.Width = 80;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Date";
            this.columnHeader2.Width = 120;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Author";
            this.columnHeader3.Width = 120;
            // 
            // tabPage6
            // 
            this.tabPage6.Controls.Add(this.lvReports);
            this.tabPage6.ImageIndex = 118;
            this.tabPage6.Location = new System.Drawing.Point(4, 4);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage6.Size = new System.Drawing.Size(506, 514);
            this.tabPage6.TabIndex = 5;
            this.tabPage6.Text = "Reports";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // lvReports
            // 
            this.lvReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvReports.HideSelection = false;
            this.lvReports.Location = new System.Drawing.Point(3, 3);
            this.lvReports.Name = "lvReports";
            this.lvReports.Size = new System.Drawing.Size(500, 508);
            this.lvReports.SmallImageList = this.lvImageList;
            this.lvReports.TabIndex = 0;
            this.lvReports.UseCompatibleStateImageBehavior = false;
            this.lvReports.View = System.Windows.Forms.View.List;
            this.lvReports.SelectedIndexChanged += new System.EventHandler(this.lvReports_SelectedIndexChanged);
            // 
            // lvImageList
            // 
            this.lvImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("lvImageList.ImageStream")));
            this.lvImageList.TransparentColor = System.Drawing.Color.Transparent;
            this.lvImageList.Images.SetKeyName(0, "note_ok.png");
            this.lvImageList.Images.SetKeyName(1, "branch_delete.png");
            this.lvImageList.Images.SetKeyName(2, "component_blue.png");
            this.lvImageList.Images.SetKeyName(3, "element_warning.png");
            this.lvImageList.Images.SetKeyName(4, "element_down.png");
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.helpTextLabel);
            this.splitContainer2.Size = new System.Drawing.Size(642, 541);
            this.splitContainer2.SplitterDistance = 468;
            this.splitContainer2.TabIndex = 0;
            // 
            // helpTextLabel
            // 
            this.helpTextLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.helpTextLabel.Location = new System.Drawing.Point(3, 8);
            this.helpTextLabel.Name = "helpTextLabel";
            this.helpTextLabel.Size = new System.Drawing.Size(580, 53);
            this.helpTextLabel.TabIndex = 0;
            this.helpTextLabel.Text = "label1";
            this.helpTextLabel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.toolsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1184, 24);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(92, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // toolsToolStripMenuItem
            // 
            this.toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.filterModeToolStripMenuItem});
            this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            this.toolsToolStripMenuItem.Size = new System.Drawing.Size(47, 20);
            this.toolsToolStripMenuItem.Text = "Tools";
            // 
            // filterModeToolStripMenuItem
            // 
            this.filterModeToolStripMenuItem.Name = "filterModeToolStripMenuItem";
            this.filterModeToolStripMenuItem.Size = new System.Drawing.Size(134, 22);
            this.filterModeToolStripMenuItem.Text = "Filter Mode";
            this.filterModeToolStripMenuItem.Click += new System.EventHandler(this.filterModeToolStripMenuItem_Click);
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.Location = new System.Drawing.Point(1033, 39);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(58, 23);
            this.button1.TabIndex = 4;
            this.button1.Text = "...";
            this.button1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.browseDirectories_Click);
            // 
            // txtSvnPath
            // 
            this.txtSvnPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSvnPath.Location = new System.Drawing.Point(85, 300);
            this.txtSvnPath.Name = "txtSvnPath";
            this.txtSvnPath.Size = new System.Drawing.Size(1056, 20);
            this.txtSvnPath.TabIndex = 5;
            this.txtSvnPath.TextChanged += new System.EventHandler(this.txtSvnPath_TextChanged);
            // 
            // lblVersion
            // 
            this.lblVersion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblVersion.AutoSize = true;
            this.lblVersion.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVersion.Location = new System.Drawing.Point(1139, 609);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(29, 12);
            this.lblVersion.TabIndex = 6;
            this.lblVersion.Text = "label1";
            // 
            // mnuProjectView
            // 
            this.mnuProjectView.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tspEditItem});
            this.mnuProjectView.Name = "mnuProjectView";
            this.mnuProjectView.Size = new System.Drawing.Size(104, 26);
            // 
            // tspEditItem
            // 
            this.tspEditItem.Name = "tspEditItem";
            this.tspEditItem.Size = new System.Drawing.Size(103, 22);
            this.tspEditItem.Text = "Edit...";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 621);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.txtSvnPath);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.txtPath);
            this.Controls.Add(this.butLoad);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VisualStudio Development Stack Management";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.tabPage5.ResumeLayout(false);
            this.tabPage6.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.mnuProjectView.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button butLoad;
        private System.Windows.Forms.TextBox txtPath;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ImageList tvImages;
        private VSControls.UxTabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TreeView tvSolutions;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TreeView tvProjects;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem filterModeToolStripMenuItem;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TreeView tvNamespaces;
        private System.Windows.Forms.TreeView tvLayers;
        private System.Windows.Forms.TextBox txtSvnPath;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.Label helpTextLabel;
        private System.Windows.Forms.ListView lvHistory;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.ListView lvReports;
        private System.Windows.Forms.ImageList lvImageList;
        private System.Windows.Forms.ToolStripMenuItem tspEditItem;
        internal System.Windows.Forms.ContextMenuStrip mnuProjectView;
    }
}