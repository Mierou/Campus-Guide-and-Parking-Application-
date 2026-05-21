namespace Campus_Guide_Menu
{
    partial class HomeForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomeForm));

            this.menuStrip1                = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem     = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem     = new System.Windows.Forms.ToolStripMenuItem();
            this.viewToolStripMenuItem     = new System.Windows.Forms.ToolStripMenuItem();
            this.resetMapToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem     = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem    = new System.Windows.Forms.ToolStripMenuItem();
            this.panelSidebar              = new System.Windows.Forms.Panel();
            this.panelUserChip             = new System.Windows.Forms.Panel();
            this.lblUserInitials           = new System.Windows.Forms.Label();
            this.panelUserText             = new System.Windows.Forms.Panel();
            this.lblUserName               = new System.Windows.Forms.Label();
            this.lblUserRole               = new System.Windows.Forms.Label();
            this.label1                    = new System.Windows.Forms.Label();
            this.btnBuildings              = new System.Windows.Forms.Button();
            this.btnFacilities             = new System.Windows.Forms.Button();
            this.btnRoutes                 = new System.Windows.Forms.Button();
            this.btnParking                = new System.Windows.Forms.Button();
            this.btnAnalytics              = new System.Windows.Forms.Button();
            this.btnLogout                 = new System.Windows.Forms.Button();
            this.panelHeader               = new System.Windows.Forms.Panel();
            this.pictureBox1               = new System.Windows.Forms.PictureBox();
            this.Mainlabel                 = new System.Windows.Forms.Label();
            this.lblHeaderSub              = new System.Windows.Forms.Label();
            this.panelMain                 = new System.Windows.Forms.Panel();
            this.panelMap                  = new System.Windows.Forms.Panel();
            this.gMapControl1              = new GMap.NET.WindowsForms.GMapControl();
            this.panel1                    = new System.Windows.Forms.Panel();
            this.lblInfoTitle              = new System.Windows.Forms.Label();
            this.picBuilding               = new System.Windows.Forms.PictureBox();
            this.lblBuildingName           = new System.Windows.Forms.Label();
            this.lblStatusBadge            = new System.Windows.Forms.Label();
            this.panelDivider              = new System.Windows.Forms.Panel();
            this.lblHours                  = new System.Windows.Forms.Label();
            this.lblDeptHeader             = new System.Windows.Forms.Label();
            this.panelDeptTags             = new System.Windows.Forms.Panel();
            this.btnGetDirections          = new System.Windows.Forms.Button();
            // keep old name for compatibility
            this.lblDepartments            = this.lblDeptHeader;

            this.menuStrip1.SuspendLayout();
            this.panelSidebar.SuspendLayout();
            this.panelUserChip.SuspendLayout();
            this.panelUserText.SuspendLayout();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelMain.SuspendLayout();
            this.panelMap.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBuilding)).BeginInit();
            this.SuspendLayout();

            // menuStrip1
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.fileToolStripMenuItem, this.viewToolStripMenuItem, this.helpToolStripMenuItem });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1184, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.exitToolStripMenuItem });
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(92, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.resetMapToolStripMenuItem });
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.viewToolStripMenuItem.Text = "View";
            this.resetMapToolStripMenuItem.Name = "resetMapToolStripMenuItem";
            this.resetMapToolStripMenuItem.Size = new System.Drawing.Size(129, 22);
            this.resetMapToolStripMenuItem.Text = "Reset Map";
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.aboutToolStripMenuItem });
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "Help";
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(107, 22);
            this.aboutToolStripMenuItem.Text = "About";

            // panelSidebar
            this.panelSidebar.BackColor = System.Drawing.Color.Maroon;
            this.panelSidebar.Controls.Add(this.panelUserChip);
            this.panelSidebar.Controls.Add(this.label1);
            this.panelSidebar.Controls.Add(this.btnBuildings);
            this.panelSidebar.Controls.Add(this.btnFacilities);
            this.panelSidebar.Controls.Add(this.btnRoutes);
            this.panelSidebar.Controls.Add(this.btnParking);
            this.panelSidebar.Controls.Add(this.btnAnalytics);
            this.panelSidebar.Controls.Add(this.btnLogout);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 24);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(220, 737);
            this.panelSidebar.TabIndex = 6;

            // label1 — Campus Guide title
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(12, 6);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(20);
            this.label1.Size = new System.Drawing.Size(195, 70);
            this.label1.TabIndex = 1;
            this.label1.Text = "Campus Guide";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // panelUserChip
            this.panelUserChip.Controls.Add(this.lblUserInitials);
            this.panelUserChip.Controls.Add(this.panelUserText);
            this.panelUserChip.BackColor = System.Drawing.Color.FromArgb(120, 0, 0);
            this.panelUserChip.Location = new System.Drawing.Point(0, 76);
            this.panelUserChip.Name = "panelUserChip";
            this.panelUserChip.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.panelUserChip.Size = new System.Drawing.Size(220, 44);
            this.panelUserChip.TabIndex = 10;

            this.lblUserInitials.AutoSize = false;
            this.lblUserInitials.Size = new System.Drawing.Size(30, 30);
            this.lblUserInitials.Location = new System.Drawing.Point(10, 7);
            this.lblUserInitials.Name = "lblUserInitials";
            this.lblUserInitials.BackColor = System.Drawing.Color.FromArgb(160, 0, 0);
            this.lblUserInitials.ForeColor = System.Drawing.Color.White;
            this.lblUserInitials.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserInitials.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblUserInitials.Text = "AU";
            this.lblUserInitials.TabIndex = 0;

            this.panelUserText.Controls.Add(this.lblUserName);
            this.panelUserText.Controls.Add(this.lblUserRole);
            this.panelUserText.BackColor = System.Drawing.Color.Transparent;
            this.panelUserText.Location = new System.Drawing.Point(46, 6);
            this.panelUserText.Name = "panelUserText";
            this.panelUserText.Size = new System.Drawing.Size(160, 32);
            this.panelUserText.TabIndex = 1;

            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Location = new System.Drawing.Point(0, 0);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.TabIndex = 0;
            this.lblUserName.Text = "Admin User";

            this.lblUserRole.AutoSize = true;
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(200, 200, 200);
            this.lblUserRole.Location = new System.Drawing.Point(0, 16);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.TabIndex = 1;
            this.lblUserRole.Text = "Role";

            // Sidebar nav buttons
            this.btnBuildings.BackColor = System.Drawing.Color.Transparent;
            this.btnBuildings.FlatAppearance.BorderSize = 0;
            this.btnBuildings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuildings.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuildings.ForeColor = System.Drawing.Color.White;
            this.btnBuildings.Image = ((System.Drawing.Image)(resources.GetObject("btnBuildings.Image")));
            this.btnBuildings.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBuildings.Location = new System.Drawing.Point(0, 120);
            this.btnBuildings.Name = "btnBuildings";
            this.btnBuildings.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnBuildings.Size = new System.Drawing.Size(200, 50);
            this.btnBuildings.TabIndex = 1;
            this.btnBuildings.Text = "Buildings";
            this.btnBuildings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBuildings.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnBuildings.UseVisualStyleBackColor = false;
            this.btnBuildings.Click += new System.EventHandler(this.btnBuildings_Click);
            this.btnBuildings.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            this.btnBuildings.MouseLeave += new System.EventHandler(this.btn_MouseLeave);

            this.btnFacilities.BackColor = System.Drawing.Color.Transparent;
            this.btnFacilities.FlatAppearance.BorderSize = 0;
            this.btnFacilities.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFacilities.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFacilities.ForeColor = System.Drawing.Color.White;
            this.btnFacilities.Image = ((System.Drawing.Image)(resources.GetObject("btnFacilities.Image")));
            this.btnFacilities.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFacilities.Location = new System.Drawing.Point(0, 170);
            this.btnFacilities.Name = "btnFacilities";
            this.btnFacilities.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnFacilities.Size = new System.Drawing.Size(200, 50);
            this.btnFacilities.TabIndex = 2;
            this.btnFacilities.Text = "Facilities";
            this.btnFacilities.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFacilities.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnFacilities.UseVisualStyleBackColor = false;
            this.btnFacilities.Click += new System.EventHandler(this.btnFacilities_Click);
            this.btnFacilities.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            this.btnFacilities.MouseLeave += new System.EventHandler(this.btn_MouseLeave);

            this.btnRoutes.BackColor = System.Drawing.Color.Transparent;
            this.btnRoutes.FlatAppearance.BorderSize = 0;
            this.btnRoutes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRoutes.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRoutes.ForeColor = System.Drawing.Color.White;
            this.btnRoutes.Image = ((System.Drawing.Image)(resources.GetObject("btnRoutes.Image")));
            this.btnRoutes.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRoutes.Location = new System.Drawing.Point(0, 220);
            this.btnRoutes.Name = "btnRoutes";
            this.btnRoutes.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnRoutes.Size = new System.Drawing.Size(200, 50);
            this.btnRoutes.TabIndex = 3;
            this.btnRoutes.Text = "Routes";
            this.btnRoutes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRoutes.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRoutes.UseVisualStyleBackColor = false;
            this.btnRoutes.Click += new System.EventHandler(this.btnRoutes_Click);
            this.btnRoutes.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            this.btnRoutes.MouseLeave += new System.EventHandler(this.btn_MouseLeave);

            this.btnParking.BackColor = System.Drawing.Color.Transparent;
            this.btnParking.FlatAppearance.BorderSize = 0;
            this.btnParking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnParking.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnParking.ForeColor = System.Drawing.Color.White;
            this.btnParking.Image = ((System.Drawing.Image)(resources.GetObject("btnParking.Image")));
            this.btnParking.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnParking.Location = new System.Drawing.Point(0, 270);
            this.btnParking.Name = "btnParking";
            this.btnParking.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnParking.Size = new System.Drawing.Size(200, 50);
            this.btnParking.TabIndex = 4;
            this.btnParking.Text = "Parking";
            this.btnParking.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnParking.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnParking.UseVisualStyleBackColor = false;
            this.btnParking.Click += new System.EventHandler(this.btnParking_Click);
            this.btnParking.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            this.btnParking.MouseLeave += new System.EventHandler(this.btn_MouseLeave);

            // btnAnalytics — Admin only (visibility set at runtime)
            this.btnAnalytics.BackColor = System.Drawing.Color.Transparent;
            this.btnAnalytics.FlatAppearance.BorderSize = 0;
            this.btnAnalytics.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnalytics.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnalytics.ForeColor = System.Drawing.Color.White;
            this.btnAnalytics.Image = ((System.Drawing.Image)(resources.GetObject("btnAnalytics.Image")));
            this.btnAnalytics.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAnalytics.Location = new System.Drawing.Point(0, 320);
            this.btnAnalytics.Name = "btnAnalytics";
            this.btnAnalytics.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnAnalytics.Size = new System.Drawing.Size(200, 50);
            this.btnAnalytics.TabIndex = 5;
            this.btnAnalytics.Text = "Analytics";
            this.btnAnalytics.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAnalytics.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAnalytics.UseVisualStyleBackColor = false;
            this.btnAnalytics.Visible = false;
            this.btnAnalytics.Click += new System.EventHandler(this.btnAnalytics_Click);
            this.btnAnalytics.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            this.btnAnalytics.MouseLeave += new System.EventHandler(this.btn_MouseLeave);

            // btnLogout — pinned to bottom of sidebar
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(100, 0, 0);
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(140, 0, 0);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.Location = new System.Drawing.Point(0, 687);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnLogout.Size = new System.Drawing.Size(220, 50);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "⏻  Sign Out";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            this.btnLogout.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            this.btnLogout.MouseLeave += new System.EventHandler(this.btn_MouseLeave);

            // panelHeader
            this.panelHeader.BackColor = System.Drawing.Color.Maroon;
            this.panelHeader.Controls.Add(this.pictureBox1);
            this.panelHeader.Controls.Add(this.lblHeaderSub);
            this.panelHeader.Controls.Add(this.Mainlabel);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(220, 24);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(964, 70);
            this.panelHeader.TabIndex = 7;

            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.Image = global::Campus_Guide_Menu.Properties.Resources.image_2b113536_9f75_4dd8_b9a1_63cda23faa90_removebg_preview;
            this.pictureBox1.Location = new System.Drawing.Point(714, -24);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(250, 127);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;

            this.Mainlabel.AutoSize = true;
            this.Mainlabel.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Mainlabel.ForeColor = System.Drawing.Color.White;
            this.Mainlabel.Location = new System.Drawing.Point(6, -4);
            this.Mainlabel.Name = "Mainlabel";
            this.Mainlabel.Padding = new System.Windows.Forms.Padding(20);
            this.Mainlabel.Size = new System.Drawing.Size(135, 77);
            this.Mainlabel.TabIndex = 0;
            this.Mainlabel.Text = "Home";
            this.Mainlabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblHeaderSub.AutoSize = true;
            this.lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(200, 200, 200);
            this.lblHeaderSub.Location = new System.Drawing.Point(160, 32);
            this.lblHeaderSub.Name = "lblHeaderSub";
            this.lblHeaderSub.TabIndex = 2;
            this.lblHeaderSub.Text = "Click a marker on the map to view details";

            // panelMain
            this.panelMain.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelMain.Controls.Add(this.panelMap);
            this.panelMain.Controls.Add(this.panel1);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(220, 94);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(10);
            this.panelMain.Size = new System.Drawing.Size(964, 667);
            this.panelMain.TabIndex = 1;

            // panelMap
            this.panelMap.Controls.Add(this.gMapControl1);
            this.panelMap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMap.Location = new System.Drawing.Point(10, 10);
            this.panelMap.Name = "panelMap";
            this.panelMap.Size = new System.Drawing.Size(714, 647);
            this.panelMap.TabIndex = 6;

            // gMapControl1
            this.gMapControl1.Bearing = 0F;
            this.gMapControl1.CanDragMap = true;
            this.gMapControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gMapControl1.EmptyTileColor = System.Drawing.Color.Navy;
            this.gMapControl1.GrayScaleMode = false;
            this.gMapControl1.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            this.gMapControl1.LevelsKeepInMemory = 5;
            this.gMapControl1.Location = new System.Drawing.Point(0, 0);
            this.gMapControl1.MarkersEnabled = true;
            this.gMapControl1.MaxZoom = 2;
            this.gMapControl1.MinZoom = 2;
            this.gMapControl1.MouseWheelZoomEnabled = true;
            this.gMapControl1.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            this.gMapControl1.Name = "gMapControl1";
            this.gMapControl1.NegativeMode = false;
            this.gMapControl1.PolygonsEnabled = true;
            this.gMapControl1.RetryLoadTile = 0;
            this.gMapControl1.RoutesEnabled = true;
            this.gMapControl1.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            this.gMapControl1.SelectedAreaFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(225)))));
            this.gMapControl1.ShowTileGridLines = false;
            this.gMapControl1.Size = new System.Drawing.Size(714, 647);
            this.gMapControl1.TabIndex = 4;
            this.gMapControl1.Zoom = 0D;

            // panel1 — right detail panel
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnGetDirections);
            this.panel1.Controls.Add(this.panelDeptTags);
            this.panel1.Controls.Add(this.lblDeptHeader);
            this.panel1.Controls.Add(this.lblHours);
            this.panel1.Controls.Add(this.panelDivider);
            this.panel1.Controls.Add(this.lblStatusBadge);
            this.panel1.Controls.Add(this.lblBuildingName);
            this.panel1.Controls.Add(this.picBuilding);
            this.panel1.Controls.Add(this.lblInfoTitle);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(724, 10);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(14);
            this.panel1.Size = new System.Drawing.Size(230, 647);
            this.panel1.TabIndex = 5;

            this.lblInfoTitle.AutoSize = true;
            this.lblInfoTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfoTitle.ForeColor = System.Drawing.Color.Maroon;
            this.lblInfoTitle.Location = new System.Drawing.Point(14, 14);
            this.lblInfoTitle.Name = "lblInfoTitle";
            this.lblInfoTitle.TabIndex = 0;
            this.lblInfoTitle.Text = "Selected Location";

            this.picBuilding.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picBuilding.Location = new System.Drawing.Point(14, 44);
            this.picBuilding.Name = "picBuilding";
            this.picBuilding.Size = new System.Drawing.Size(198, 118);
            this.picBuilding.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBuilding.TabIndex = 5;
            this.picBuilding.TabStop = false;

            this.lblBuildingName.AutoSize = true;
            this.lblBuildingName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBuildingName.Location = new System.Drawing.Point(14, 170);
            this.lblBuildingName.Name = "lblBuildingName";
            this.lblBuildingName.TabIndex = 2;
            this.lblBuildingName.Text = "-";

            this.lblStatusBadge.AutoSize = true;
            this.lblStatusBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblStatusBadge.ForeColor = System.Drawing.Color.FromArgb(21, 87, 36);
            this.lblStatusBadge.BackColor = System.Drawing.Color.Transparent;
            this.lblStatusBadge.Location = new System.Drawing.Point(14, 196);
            this.lblStatusBadge.Name = "lblStatusBadge";
            this.lblStatusBadge.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.lblStatusBadge.TabIndex = 6;
            this.lblStatusBadge.Text = "";

            this.panelDivider.BackColor = System.Drawing.Color.Gainsboro;
            this.panelDivider.Location = new System.Drawing.Point(14, 222);
            this.panelDivider.Name = "panelDivider";
            this.panelDivider.Size = new System.Drawing.Size(196, 1);
            this.panelDivider.TabIndex = 20;

            this.lblHours.AutoSize = true;
            this.lblHours.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblHours.ForeColor = System.Drawing.Color.DimGray;
            this.lblHours.Location = new System.Drawing.Point(14, 230);
            this.lblHours.Name = "lblHours";
            this.lblHours.TabIndex = 4;
            this.lblHours.Text = "Hours:";

            this.lblDeptHeader.AutoSize = true;
            this.lblDeptHeader.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDeptHeader.ForeColor = System.Drawing.Color.DimGray;
            this.lblDeptHeader.Location = new System.Drawing.Point(14, 254);
            this.lblDeptHeader.Name = "lblDeptHeader";
            this.lblDeptHeader.TabIndex = 1;
            this.lblDeptHeader.Text = "Departments";
            this.lblDeptHeader.Visible = false;

            this.panelDeptTags.AutoScroll = false;
            this.panelDeptTags.Location = new System.Drawing.Point(14, 272);
            this.panelDeptTags.Name = "panelDeptTags";
            this.panelDeptTags.Size = new System.Drawing.Size(198, 60);
            this.panelDeptTags.TabIndex = 8;
            this.panelDeptTags.Visible = false;

            this.btnGetDirections.BackColor = System.Drawing.Color.Maroon;
            this.btnGetDirections.FlatAppearance.BorderSize = 0;
            this.btnGetDirections.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetDirections.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGetDirections.ForeColor = System.Drawing.Color.White;
            this.btnGetDirections.Location = new System.Drawing.Point(14, 342);
            this.btnGetDirections.Name = "btnGetDirections";
            this.btnGetDirections.Size = new System.Drawing.Size(198, 36);
            this.btnGetDirections.TabIndex = 9;
            this.btnGetDirections.Text = "Get Directions";
            this.btnGetDirections.UseVisualStyleBackColor = false;
            this.btnGetDirections.Visible = false;
            this.btnGetDirections.Click += new System.EventHandler(this.btnGetDirections_Click);

            // HomeForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 248);
            this.ClientSize = new System.Drawing.Size(1184, 761);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelSidebar);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "HomeForm";
            this.Text = "Campus Guide Home";
            this.Load += new System.EventHandler(this.HomeForm_Load);

            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panelSidebar.ResumeLayout(false);
            this.panelSidebar.PerformLayout();
            this.panelUserChip.ResumeLayout(false);
            this.panelUserText.ResumeLayout(false);
            this.panelUserText.PerformLayout();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelMain.ResumeLayout(false);
            this.panelMap.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBuilding)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem resetMapToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelUserChip;
        private System.Windows.Forms.Label lblUserInitials;
        private System.Windows.Forms.Panel panelUserText;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnBuildings;
        private System.Windows.Forms.Button btnFacilities;
        private System.Windows.Forms.Button btnRoutes;
        private System.Windows.Forms.Button btnParking;
        private System.Windows.Forms.Button btnAnalytics;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label Mainlabel;
        private System.Windows.Forms.Label lblHeaderSub;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelMap;
        private GMap.NET.WindowsForms.GMapControl gMapControl1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblInfoTitle;
        private System.Windows.Forms.PictureBox picBuilding;
        private System.Windows.Forms.Label lblBuildingName;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.Panel panelDivider;
        private System.Windows.Forms.Label lblHours;
        private System.Windows.Forms.Label lblDeptHeader;
        private System.Windows.Forms.Label lblDepartments;
        private System.Windows.Forms.Panel panelDeptTags;
        private System.Windows.Forms.Button btnGetDirections;
    }
}
