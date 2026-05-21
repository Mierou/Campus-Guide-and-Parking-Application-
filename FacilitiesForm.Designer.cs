namespace Campus_Guide_Menu
{
    partial class FacilitiesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FacilitiesForm));
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            viewToolStripMenuItem = new ToolStripMenuItem();
            resetMapToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            panelSidebar = new Panel();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            button1 = new Button();
            label1 = new Label();
            btnFacilities = new Button();
            panelHeader = new Panel();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            panelMain = new Panel();
            panelLeft = new Panel();
            panelMap = new Panel();
            gMapControl1 = new GMap.NET.WindowsForms.GMapControl();
            panelCardList = new Panel();
            panelFilters = new Panel();
            panelSearch = new Panel();
            txtSearch = new TextBox();
            panel1 = new Panel();
            btnGetDirections = new Button();
            panelServiceTags = new Panel();
            lblServicesHeader = new Label();
            lblHours = new Label();
            lblCategoryVal = new Label();
            lblCategoryLbl = new Label();
            panelDivider = new Panel();
            lblStatusBadge = new Label();
            lblBuildingName = new Label();
            picBuilding = new PictureBox();
            lblInfoTitle = new Label();
            menuStrip1.SuspendLayout();
            panelSidebar.SuspendLayout();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelMain.SuspendLayout();
            panelLeft.SuspendLayout();
            panelMap.SuspendLayout();
            panelSearch.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBuilding).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, viewToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1184, 24);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(92, 22);
            exitToolStripMenuItem.Text = "Exit";
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { resetMapToolStripMenuItem });
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(44, 20);
            viewToolStripMenuItem.Text = "View";
            // 
            // resetMapToolStripMenuItem
            // 
            resetMapToolStripMenuItem.Name = "resetMapToolStripMenuItem";
            resetMapToolStripMenuItem.Size = new Size(129, 22);
            resetMapToolStripMenuItem.Text = "Reset Map";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(44, 20);
            helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(107, 22);
            aboutToolStripMenuItem.Text = "About";
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.Maroon;
            panelSidebar.Controls.Add(btnDelete);
            panelSidebar.Controls.Add(btnEdit);
            panelSidebar.Controls.Add(btnAdd);
            panelSidebar.Controls.Add(button1);
            panelSidebar.Controls.Add(label1);
            panelSidebar.Controls.Add(btnFacilities);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 24);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(220, 737);
            panelSidebar.TabIndex = 8;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Transparent;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.White;
            btnDelete.Image = (Image)resources.GetObject("btnDelete.Image");
            btnDelete.ImageAlign = ContentAlignment.MiddleLeft;
            btnDelete.Location = new Point(3, 676);
            btnDelete.Name = "btnDelete";
            btnDelete.Padding = new Padding(20, 0, 0, 0);
            btnDelete.Size = new Size(200, 50);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete";
            btnDelete.TextAlign = ContentAlignment.MiddleLeft;
            btnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            btnDelete.MouseEnter += btn_MouseEnter;
            btnDelete.MouseLeave += btn_MouseLeave;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Transparent;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.ForeColor = Color.White;
            btnEdit.Image = (Image)resources.GetObject("btnEdit.Image");
            btnEdit.ImageAlign = ContentAlignment.MiddleLeft;
            btnEdit.Location = new Point(3, 620);
            btnEdit.Name = "btnEdit";
            btnEdit.Padding = new Padding(20, 0, 0, 0);
            btnEdit.Size = new Size(200, 50);
            btnEdit.TabIndex = 8;
            btnEdit.Text = "Edit";
            btnEdit.TextAlign = ContentAlignment.MiddleLeft;
            btnEdit.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            btnEdit.MouseEnter += btn_MouseEnter;
            btnEdit.MouseLeave += btn_MouseLeave;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Transparent;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.Image = (Image)resources.GetObject("btnAdd.Image");
            btnAdd.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdd.Location = new Point(3, 564);
            btnAdd.Name = "btnAdd";
            btnAdd.Padding = new Padding(20, 0, 0, 0);
            btnAdd.Size = new Size(200, 50);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Add";
            btnAdd.TextAlign = ContentAlignment.MiddleLeft;
            btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            btnAdd.MouseEnter += btn_MouseEnter;
            btnAdd.MouseLeave += btn_MouseLeave;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(3, 113);
            button1.Name = "button1";
            button1.Padding = new Padding(20, 0, 0, 0);
            button1.Size = new Size(200, 50);
            button1.TabIndex = 3;
            button1.Text = "Facilities";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.TextImageRelation = TextImageRelation.ImageBeforeText;
            button1.UseVisualStyleBackColor = false;
            button1.MouseEnter += btn_MouseEnter;
            button1.MouseLeave += btn_MouseLeave;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 6);
            label1.Name = "label1";
            label1.Padding = new Padding(20);
            label1.Size = new Size(195, 70);
            label1.TabIndex = 1;
            label1.Text = "Campus Guide";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnFacilities
            // 
            btnFacilities.BackColor = Color.Transparent;
            btnFacilities.FlatAppearance.BorderSize = 0;
            btnFacilities.FlatStyle = FlatStyle.Flat;
            btnFacilities.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFacilities.ForeColor = Color.White;
            btnFacilities.ImageAlign = ContentAlignment.MiddleLeft;
            btnFacilities.Location = new Point(3, 169);
            btnFacilities.Name = "btnFacilities";
            btnFacilities.Padding = new Padding(20, 0, 0, 0);
            btnFacilities.Size = new Size(200, 50);
            btnFacilities.TabIndex = 2;
            btnFacilities.Text = "Back";
            btnFacilities.TextAlign = ContentAlignment.MiddleLeft;
            btnFacilities.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnFacilities.UseVisualStyleBackColor = false;
            btnFacilities.Click += btnFacilities_Click;
            btnFacilities.MouseEnter += btn_MouseEnter;
            btnFacilities.MouseLeave += btn_MouseLeave;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Maroon;
            panelHeader.Controls.Add(pictureBox1);
            panelHeader.Controls.Add(label2);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(220, 24);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(964, 70);
            panelHeader.TabIndex = 9;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.Image = Properties.Resources.image_2b113536_9f75_4dd8_b9a1_63cda23faa90_removebg_preview;
            pictureBox1.Location = new Point(714, -24);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(250, 127);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(19, 14);
            label2.Name = "label2";
            label2.Size = new Size(147, 45);
            label2.TabIndex = 0;
            label2.Text = "Facilities";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.WhiteSmoke;
            panelMain.Controls.Add(panelLeft);
            panelMain.Controls.Add(panel1);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(220, 94);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(10);
            panelMain.Size = new Size(964, 667);
            panelMain.TabIndex = 10;
            // 
            // panelLeft
            // 
            panelLeft.Controls.Add(panelMap);
            panelLeft.Controls.Add(panelCardList);
            panelLeft.Controls.Add(panelFilters);
            panelLeft.Controls.Add(panelSearch);
            panelLeft.Dock = DockStyle.Fill;
            panelLeft.Location = new Point(10, 10);
            panelLeft.Name = "panelLeft";
            panelLeft.Padding = new Padding(0, 0, 10, 0);
            panelLeft.Size = new Size(714, 647);
            panelLeft.TabIndex = 10;
            // 
            // panelMap
            // 
            panelMap.Controls.Add(gMapControl1);
            panelMap.Dock = DockStyle.Fill;
            panelMap.Location = new Point(0, 306);
            panelMap.Name = "panelMap";
            panelMap.Size = new Size(704, 341);
            panelMap.TabIndex = 3;
            // 
            // gMapControl1
            // 
            gMapControl1.Bearing = 0F;
            gMapControl1.CanDragMap = true;
            gMapControl1.Dock = DockStyle.Fill;
            gMapControl1.EmptyTileColor = Color.Navy;
            gMapControl1.GrayScaleMode = false;
            gMapControl1.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            gMapControl1.LevelsKeepInMemory = 5;
            gMapControl1.Location = new Point(0, 0);
            gMapControl1.MarkersEnabled = true;
            gMapControl1.MaxZoom = 2;
            gMapControl1.MinZoom = 2;
            gMapControl1.MouseWheelZoomEnabled = true;
            gMapControl1.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            gMapControl1.Name = "gMapControl1";
            gMapControl1.NegativeMode = false;
            gMapControl1.PolygonsEnabled = true;
            gMapControl1.RetryLoadTile = 0;
            gMapControl1.RoutesEnabled = true;
            gMapControl1.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            gMapControl1.SelectedAreaFillColor = Color.FromArgb(33, 65, 105, 225);
            gMapControl1.ShowTileGridLines = false;
            gMapControl1.Size = new Size(704, 341);
            gMapControl1.TabIndex = 4;
            gMapControl1.Zoom = 0D;
            // 
            // panelCardList
            // 
            panelCardList.AutoScroll = true;
            panelCardList.BackColor = Color.WhiteSmoke;
            panelCardList.Dock = DockStyle.Top;
            panelCardList.Location = new Point(0, 76);
            panelCardList.Name = "panelCardList";
            panelCardList.Size = new Size(704, 230);
            panelCardList.TabIndex = 2;
            // 
            // panelFilters
            // 
            panelFilters.BackColor = Color.White;
            panelFilters.BorderStyle = BorderStyle.FixedSingle;
            panelFilters.Dock = DockStyle.Top;
            panelFilters.Location = new Point(0, 42);
            panelFilters.Name = "panelFilters";
            panelFilters.Padding = new Padding(6, 0, 6, 0);
            panelFilters.Size = new Size(704, 34);
            panelFilters.TabIndex = 1;
            // 
            // panelSearch
            // 
            panelSearch.BackColor = Color.White;
            panelSearch.Controls.Add(txtSearch);
            panelSearch.Dock = DockStyle.Top;
            panelSearch.Location = new Point(0, 0);
            panelSearch.Name = "panelSearch";
            panelSearch.Padding = new Padding(4, 6, 10, 6);
            panelSearch.Size = new Size(704, 42);
            panelSearch.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(4, 6);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search facilities...";
            txtSearch.Size = new Size(690, 24);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btnGetDirections);
            panel1.Controls.Add(panelServiceTags);
            panel1.Controls.Add(lblServicesHeader);
            panel1.Controls.Add(lblHours);
            panel1.Controls.Add(lblCategoryVal);
            panel1.Controls.Add(lblCategoryLbl);
            panel1.Controls.Add(panelDivider);
            panel1.Controls.Add(lblStatusBadge);
            panel1.Controls.Add(lblBuildingName);
            panel1.Controls.Add(picBuilding);
            panel1.Controls.Add(lblInfoTitle);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(724, 10);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(14);
            panel1.Size = new Size(230, 647);
            panel1.TabIndex = 7;
            // 
            // btnGetDirections
            // 
            btnGetDirections.BackColor = Color.Maroon;
            btnGetDirections.FlatAppearance.BorderSize = 0;
            btnGetDirections.FlatStyle = FlatStyle.Flat;
            btnGetDirections.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGetDirections.ForeColor = Color.White;
            btnGetDirections.Location = new Point(14, 384);
            btnGetDirections.Name = "btnGetDirections";
            btnGetDirections.Size = new Size(198, 36);
            btnGetDirections.TabIndex = 9;
            btnGetDirections.Text = "Get Directions";
            btnGetDirections.UseVisualStyleBackColor = false;
            btnGetDirections.Click += btnGetDirections_Click;
            // 
            // panelServiceTags
            // 
            panelServiceTags.Location = new Point(14, 314);
            panelServiceTags.Name = "panelServiceTags";
            panelServiceTags.Size = new Size(198, 60);
            panelServiceTags.TabIndex = 8;
            // 
            // lblServicesHeader
            // 
            lblServicesHeader.AutoSize = true;
            lblServicesHeader.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblServicesHeader.ForeColor = Color.DimGray;
            lblServicesHeader.Location = new Point(14, 296);
            lblServicesHeader.Name = "lblServicesHeader";
            lblServicesHeader.Size = new Size(54, 15);
            lblServicesHeader.TabIndex = 1;
            lblServicesHeader.Text = "Services";
            // 
            // lblHours
            // 
            lblHours.AutoSize = true;
            lblHours.Font = new Font("Segoe UI", 8.5F);
            lblHours.ForeColor = Color.DimGray;
            lblHours.Location = new Point(14, 272);
            lblHours.Name = "lblHours";
            lblHours.Size = new Size(42, 15);
            lblHours.TabIndex = 4;
            lblHours.Text = "Hours:";
            // 
            // lblCategoryVal
            // 
            lblCategoryVal.AutoSize = true;
            lblCategoryVal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCategoryVal.Location = new Point(14, 248);
            lblCategoryVal.Name = "lblCategoryVal";
            lblCategoryVal.Size = new Size(12, 15);
            lblCategoryVal.TabIndex = 12;
            lblCategoryVal.Text = "-";
            // 
            // lblCategoryLbl
            // 
            lblCategoryLbl.AutoSize = true;
            lblCategoryLbl.Font = new Font("Segoe UI", 8F);
            lblCategoryLbl.ForeColor = Color.Gray;
            lblCategoryLbl.Location = new Point(14, 232);
            lblCategoryLbl.Name = "lblCategoryLbl";
            lblCategoryLbl.Size = new Size(53, 13);
            lblCategoryLbl.TabIndex = 11;
            lblCategoryLbl.Text = "Category";
            // 
            // panelDivider
            // 
            panelDivider.BackColor = Color.Gainsboro;
            panelDivider.Location = new Point(14, 224);
            panelDivider.Name = "panelDivider";
            panelDivider.Size = new Size(196, 1);
            panelDivider.TabIndex = 20;
            // 
            // lblStatusBadge
            // 
            lblStatusBadge.AutoSize = true;
            lblStatusBadge.BackColor = Color.FromArgb(212, 237, 218);
            lblStatusBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblStatusBadge.ForeColor = Color.FromArgb(21, 87, 36);
            lblStatusBadge.Location = new Point(14, 198);
            lblStatusBadge.Name = "lblStatusBadge";
            lblStatusBadge.Padding = new Padding(6, 2, 6, 2);
            lblStatusBadge.Size = new Size(49, 19);
            lblStatusBadge.TabIndex = 6;
            lblStatusBadge.Text = "Open";
            // 
            // lblBuildingName
            // 
            lblBuildingName.AutoSize = true;
            lblBuildingName.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBuildingName.Location = new Point(14, 170);
            lblBuildingName.Name = "lblBuildingName";
            lblBuildingName.Size = new Size(15, 20);
            lblBuildingName.TabIndex = 2;
            lblBuildingName.Text = "-";
            // 
            // picBuilding
            // 
            picBuilding.BorderStyle = BorderStyle.FixedSingle;
            picBuilding.Location = new Point(14, 44);
            picBuilding.Name = "picBuilding";
            picBuilding.Size = new Size(198, 118);
            picBuilding.SizeMode = PictureBoxSizeMode.StretchImage;
            picBuilding.TabIndex = 5;
            picBuilding.TabStop = false;
            // 
            // lblInfoTitle
            // 
            lblInfoTitle.AutoSize = true;
            lblInfoTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInfoTitle.ForeColor = Color.Maroon;
            lblInfoTitle.Location = new Point(14, 14);
            lblInfoTitle.Name = "lblInfoTitle";
            lblInfoTitle.Size = new Size(122, 21);
            lblInfoTitle.TabIndex = 0;
            lblInfoTitle.Text = "Facility Details";
            // 
            // FacilitiesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1184, 761);
            Controls.Add(panelMain);
            Controls.Add(panelHeader);
            Controls.Add(panelSidebar);
            Controls.Add(menuStrip1);
            Name = "FacilitiesForm";
            Text = "FacilitiesForm";
            Load += FacilitiesForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panelSidebar.ResumeLayout(false);
            panelSidebar.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelMain.ResumeLayout(false);
            panelLeft.ResumeLayout(false);
            panelMap.ResumeLayout(false);
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picBuilding).EndInit();
            ResumeLayout(false);
            PerformLayout();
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
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnFacilities;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Panel panelFilters;
        private System.Windows.Forms.Panel panelCardList;
        private System.Windows.Forms.Panel panelMap;
        private GMap.NET.WindowsForms.GMapControl gMapControl1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblInfoTitle;
        private System.Windows.Forms.PictureBox picBuilding;
        private System.Windows.Forms.Label lblBuildingName;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.Panel panelDivider;
        private System.Windows.Forms.Label lblCategoryLbl;
        private System.Windows.Forms.Label lblCategoryVal;
        private System.Windows.Forms.Label lblHours;
        private System.Windows.Forms.Label lblServicesHeader;
        private System.Windows.Forms.Label lblDepartments;
        private System.Windows.Forms.Panel panelServiceTags;
        private System.Windows.Forms.Button btnGetDirections;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
    }
}
