namespace Campus_Guide_Menu
{
    partial class ParkingForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ParkingForm));
            panelSidebar = new Panel();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            button1 = new Button();
            label1 = new Label();
            btnFacilities = new Button();
            panelHeader = new Panel();
            pictureBox1 = new PictureBox();
            Mainlabel = new Label();
            panelMain = new Panel();
            panelLeft = new Panel();
            panelMap = new Panel();
            gMapControl1 = new GMap.NET.WindowsForms.GMapControl();
            panelSpotMapOuter = new Panel();
            panelSpotMap = new Panel();
            panelLegend = new Panel();
            picLegendRes = new PictureBox();
            lblLegendRes = new Label();
            picLegendOcc = new PictureBox();
            lblLegendOcc = new Label();
            picLegendAvail = new PictureBox();
            lblLegendAvail = new Label();
            panelStats = new Panel();
            lblStatTotal = new Label();
            lblStatTotLbl = new Label();
            lblStatOccupied = new Label();
            lblStatOccLbl = new Label();
            lblStatAvail = new Label();
            lblStatAvailLbl = new Label();
            lblSpotMapTitle = new Label();
            panelMenu = new Panel();
            lstParking = new ListView();
            panel1 = new Panel();
            lblSpotStatus = new Label();
            lblSpotStatusLbl = new Label();
            lblSpotLot = new Label();
            lblSelectedSpot = new Label();
            lblSelectedSpotTitle = new Label();
            panelDivider = new Panel();
            lblReservedFor = new Label();
            lblUserHint = new Label();
            btnMarkOccupied = new Button();
            btnMarkAvailable = new Button();
            btnMarkReserved = new Button();
            btnClearReserved = new Button();
            lblHours = new Label();
            lblDepartments = new Label();
            lblBuildingName = new Label();
            lblInfoTitle = new Label();
            panelSidebar.SuspendLayout();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelMain.SuspendLayout();
            panelLeft.SuspendLayout();
            panelMap.SuspendLayout();
            panelSpotMapOuter.SuspendLayout();
            panelLegend.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLegendRes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picLegendOcc).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picLegendAvail).BeginInit();
            panelStats.SuspendLayout();
            panelMenu.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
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
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(220, 761);
            panelSidebar.TabIndex = 9;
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
            btnDelete.Location = new Point(0, 688);
            btnDelete.Name = "btnDelete";
            btnDelete.Padding = new Padding(20, 0, 0, 0);
            btnDelete.Size = new Size(200, 50);
            btnDelete.TabIndex = 6;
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
            btnEdit.Location = new Point(0, 632);
            btnEdit.Name = "btnEdit";
            btnEdit.Padding = new Padding(20, 0, 0, 0);
            btnEdit.Size = new Size(200, 50);
            btnEdit.TabIndex = 5;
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
            btnAdd.Location = new Point(0, 576);
            btnAdd.Name = "btnAdd";
            btnAdd.Padding = new Padding(20, 0, 0, 0);
            btnAdd.Size = new Size(200, 50);
            btnAdd.TabIndex = 4;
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
            button1.Text = "Parking";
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
            panelHeader.Controls.Add(Mainlabel);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(220, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(964, 70);
            panelHeader.TabIndex = 10;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.Image = Properties.Resources.image_2b113536_9f75_4dd8_b9a1_63cda23faa90_removebg_preview;
            pictureBox1.Location = new Point(714, -24);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(250, 127);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // Mainlabel
            // 
            Mainlabel.AutoSize = true;
            Mainlabel.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Mainlabel.ForeColor = Color.White;
            Mainlabel.Location = new Point(6, -7);
            Mainlabel.Name = "Mainlabel";
            Mainlabel.Padding = new Padding(20);
            Mainlabel.Size = new Size(155, 77);
            Mainlabel.TabIndex = 0;
            Mainlabel.Text = "Parking";
            Mainlabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.WhiteSmoke;
            panelMain.Controls.Add(panelLeft);
            panelMain.Controls.Add(panel1);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(220, 70);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(10);
            panelMain.Size = new Size(964, 691);
            panelMain.TabIndex = 11;
            // 
            // panelLeft
            // 
            panelLeft.Controls.Add(panelMap);
            panelLeft.Controls.Add(panelSpotMapOuter);
            panelLeft.Controls.Add(panelMenu);
            panelLeft.Dock = DockStyle.Fill;
            panelLeft.Location = new Point(10, 10);
            panelLeft.Name = "panelLeft";
            panelLeft.Padding = new Padding(0, 0, 10, 0);
            panelLeft.Size = new Size(714, 671);
            panelLeft.TabIndex = 1;
            // 
            // panelMap
            // 
            panelMap.Controls.Add(gMapControl1);
            panelMap.Dock = DockStyle.Fill;
            panelMap.Location = new Point(0, 420);
            panelMap.Name = "panelMap";
            panelMap.Size = new Size(704, 251);
            panelMap.TabIndex = 8;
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
            gMapControl1.Size = new Size(704, 251);
            gMapControl1.TabIndex = 4;
            gMapControl1.Zoom = 0D;
            // 
            // panelSpotMapOuter
            // 
            panelSpotMapOuter.BackColor = Color.White;
            panelSpotMapOuter.BorderStyle = BorderStyle.FixedSingle;
            panelSpotMapOuter.Controls.Add(panelSpotMap);
            panelSpotMapOuter.Controls.Add(panelLegend);
            panelSpotMapOuter.Controls.Add(panelStats);
            panelSpotMapOuter.Controls.Add(lblSpotMapTitle);
            panelSpotMapOuter.Dock = DockStyle.Top;
            panelSpotMapOuter.Location = new Point(0, 130);
            panelSpotMapOuter.Name = "panelSpotMapOuter";
            panelSpotMapOuter.Padding = new Padding(8, 6, 8, 6);
            panelSpotMapOuter.Size = new Size(704, 290);
            panelSpotMapOuter.TabIndex = 10;
            // 
            // panelSpotMap
            // 
            panelSpotMap.AutoScroll = true;
            panelSpotMap.BackColor = Color.White;
            panelSpotMap.Dock = DockStyle.Fill;
            panelSpotMap.Location = new Point(8, 88);
            panelSpotMap.Name = "panelSpotMap";
            panelSpotMap.Size = new Size(686, 194);
            panelSpotMap.TabIndex = 3;
            // 
            // panelLegend
            // 
            panelLegend.BackColor = Color.White;
            panelLegend.Controls.Add(picLegendRes);
            panelLegend.Controls.Add(lblLegendRes);
            panelLegend.Controls.Add(picLegendOcc);
            panelLegend.Controls.Add(lblLegendOcc);
            panelLegend.Controls.Add(picLegendAvail);
            panelLegend.Controls.Add(lblLegendAvail);
            panelLegend.Dock = DockStyle.Top;
            panelLegend.Location = new Point(8, 66);
            panelLegend.Name = "panelLegend";
            panelLegend.Size = new Size(686, 22);
            panelLegend.TabIndex = 2;
            // 
            // picLegendRes
            // 
            picLegendRes.BackColor = Color.FromArgb(255, 243, 205);
            picLegendRes.BorderStyle = BorderStyle.FixedSingle;
            picLegendRes.Location = new Point(160, 4);
            picLegendRes.Name = "picLegendRes";
            picLegendRes.Size = new Size(13, 13);
            picLegendRes.TabIndex = 4;
            picLegendRes.TabStop = false;
            // 
            // lblLegendRes
            // 
            lblLegendRes.AutoSize = true;
            lblLegendRes.Font = new Font("Segoe UI", 7.5F);
            lblLegendRes.ForeColor = Color.DimGray;
            lblLegendRes.Location = new Point(175, 4);
            lblLegendRes.Name = "lblLegendRes";
            lblLegendRes.Size = new Size(44, 12);
            lblLegendRes.TabIndex = 5;
            lblLegendRes.Text = "Reserved";
            // 
            // picLegendOcc
            // 
            picLegendOcc.BackColor = Color.FromArgb(248, 215, 218);
            picLegendOcc.BorderStyle = BorderStyle.FixedSingle;
            picLegendOcc.Location = new Point(80, 4);
            picLegendOcc.Name = "picLegendOcc";
            picLegendOcc.Size = new Size(13, 13);
            picLegendOcc.TabIndex = 2;
            picLegendOcc.TabStop = false;
            // 
            // lblLegendOcc
            // 
            lblLegendOcc.AutoSize = true;
            lblLegendOcc.Font = new Font("Segoe UI", 7.5F);
            lblLegendOcc.ForeColor = Color.DimGray;
            lblLegendOcc.Location = new Point(95, 4);
            lblLegendOcc.Name = "lblLegendOcc";
            lblLegendOcc.Size = new Size(48, 12);
            lblLegendOcc.TabIndex = 3;
            lblLegendOcc.Text = "Occupied";
            // 
            // picLegendAvail
            // 
            picLegendAvail.BackColor = Color.FromArgb(212, 237, 218);
            picLegendAvail.BorderStyle = BorderStyle.FixedSingle;
            picLegendAvail.Location = new Point(4, 4);
            picLegendAvail.Name = "picLegendAvail";
            picLegendAvail.Size = new Size(13, 13);
            picLegendAvail.TabIndex = 0;
            picLegendAvail.TabStop = false;
            // 
            // lblLegendAvail
            // 
            lblLegendAvail.AutoSize = true;
            lblLegendAvail.Font = new Font("Segoe UI", 7.5F);
            lblLegendAvail.ForeColor = Color.DimGray;
            lblLegendAvail.Location = new Point(19, 4);
            lblLegendAvail.Name = "lblLegendAvail";
            lblLegendAvail.Size = new Size(43, 12);
            lblLegendAvail.TabIndex = 1;
            lblLegendAvail.Text = "Available";
            // 
            // panelStats
            // 
            panelStats.BackColor = Color.FromArgb(245, 245, 245);
            panelStats.Controls.Add(lblStatTotal);
            panelStats.Controls.Add(lblStatTotLbl);
            panelStats.Controls.Add(lblStatOccupied);
            panelStats.Controls.Add(lblStatOccLbl);
            panelStats.Controls.Add(lblStatAvail);
            panelStats.Controls.Add(lblStatAvailLbl);
            panelStats.Dock = DockStyle.Top;
            panelStats.Location = new Point(8, 28);
            panelStats.Name = "panelStats";
            panelStats.Size = new Size(686, 38);
            panelStats.TabIndex = 1;
            // 
            // lblStatTotal
            // 
            lblStatTotal.AutoSize = true;
            lblStatTotal.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblStatTotal.ForeColor = Color.DimGray;
            lblStatTotal.Location = new Point(345, 15);
            lblStatTotal.Name = "lblStatTotal";
            lblStatTotal.Size = new Size(19, 25);
            lblStatTotal.TabIndex = 5;
            lblStatTotal.Text = "-";
            // 
            // lblStatTotLbl
            // 
            lblStatTotLbl.AutoSize = true;
            lblStatTotLbl.Font = new Font("Segoe UI", 7.5F);
            lblStatTotLbl.ForeColor = Color.DimGray;
            lblStatTotLbl.Location = new Point(345, 2);
            lblStatTotLbl.Name = "lblStatTotLbl";
            lblStatTotLbl.Size = new Size(25, 12);
            lblStatTotLbl.TabIndex = 4;
            lblStatTotLbl.Text = "Total";
            // 
            // lblStatOccupied
            // 
            lblStatOccupied.AutoSize = true;
            lblStatOccupied.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblStatOccupied.ForeColor = Color.Crimson;
            lblStatOccupied.Location = new Point(175, 15);
            lblStatOccupied.Name = "lblStatOccupied";
            lblStatOccupied.Size = new Size(19, 25);
            lblStatOccupied.TabIndex = 3;
            lblStatOccupied.Text = "-";
            // 
            // lblStatOccLbl
            // 
            lblStatOccLbl.AutoSize = true;
            lblStatOccLbl.Font = new Font("Segoe UI", 7.5F);
            lblStatOccLbl.ForeColor = Color.DimGray;
            lblStatOccLbl.Location = new Point(175, 2);
            lblStatOccLbl.Name = "lblStatOccLbl";
            lblStatOccLbl.Size = new Size(48, 12);
            lblStatOccLbl.TabIndex = 2;
            lblStatOccLbl.Text = "Occupied";
            // 
            // lblStatAvail
            // 
            lblStatAvail.AutoSize = true;
            lblStatAvail.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblStatAvail.ForeColor = Color.ForestGreen;
            lblStatAvail.Location = new Point(6, 15);
            lblStatAvail.Name = "lblStatAvail";
            lblStatAvail.Size = new Size(19, 25);
            lblStatAvail.TabIndex = 1;
            lblStatAvail.Text = "-";
            // 
            // lblStatAvailLbl
            // 
            lblStatAvailLbl.AutoSize = true;
            lblStatAvailLbl.Font = new Font("Segoe UI", 7.5F);
            lblStatAvailLbl.ForeColor = Color.DimGray;
            lblStatAvailLbl.Location = new Point(6, 2);
            lblStatAvailLbl.Name = "lblStatAvailLbl";
            lblStatAvailLbl.Size = new Size(43, 12);
            lblStatAvailLbl.TabIndex = 0;
            lblStatAvailLbl.Text = "Available";
            // 
            // lblSpotMapTitle
            // 
            lblSpotMapTitle.Dock = DockStyle.Top;
            lblSpotMapTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSpotMapTitle.ForeColor = Color.Maroon;
            lblSpotMapTitle.Location = new Point(8, 6);
            lblSpotMapTitle.Name = "lblSpotMapTitle";
            lblSpotMapTitle.Size = new Size(686, 22);
            lblSpotMapTitle.TabIndex = 0;
            lblSpotMapTitle.Text = "Spot Map — select a lot above";
            // 
            // panelMenu
            // 
            panelMenu.Controls.Add(lstParking);
            panelMenu.Dock = DockStyle.Top;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Padding = new Padding(0, 0, 10, 4);
            panelMenu.Size = new Size(704, 130);
            panelMenu.TabIndex = 9;
            // 
            // lstParking
            // 
            lstParking.Dock = DockStyle.Fill;
            lstParking.Font = new Font("Segoe UI", 10F);
            lstParking.FullRowSelect = true;
            lstParking.Location = new Point(0, 0);
            lstParking.Name = "lstParking";
            lstParking.Size = new Size(694, 126);
            lstParking.TabIndex = 6;
            lstParking.UseCompatibleStateImageBehavior = false;
            lstParking.View = View.List;
            lstParking.SelectedIndexChanged += lstParking_SelectedIndexChanged;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btnMarkOccupied);
            panel1.Controls.Add(btnMarkAvailable);
            panel1.Controls.Add(btnMarkReserved);
            panel1.Controls.Add(btnClearReserved);
            panel1.Controls.Add(lblReservedFor);
            panel1.Controls.Add(lblUserHint);
            panel1.Controls.Add(lblSpotStatus);
            panel1.Controls.Add(lblSpotStatusLbl);
            panel1.Controls.Add(lblSpotLot);
            panel1.Controls.Add(lblSelectedSpot);
            panel1.Controls.Add(lblSelectedSpotTitle);
            panel1.Controls.Add(panelDivider);
            panel1.Controls.Add(lblHours);
            panel1.Controls.Add(lblDepartments);
            panel1.Controls.Add(lblBuildingName);
            panel1.Controls.Add(lblInfoTitle);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(724, 10);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(15);
            panel1.Size = new Size(230, 671);
            panel1.TabIndex = 7;
            // 
            // btnMarkOccupied
            btnMarkOccupied.BackColor = Color.FromArgb(220, 53, 69);
            btnMarkOccupied.Enabled = false;
            btnMarkOccupied.FlatAppearance.BorderSize = 0;
            btnMarkOccupied.FlatStyle = FlatStyle.Flat;
            btnMarkOccupied.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMarkOccupied.ForeColor = Color.White;
            btnMarkOccupied.Location = new Point(15, 268);
            btnMarkOccupied.Name = "btnMarkOccupied";
            btnMarkOccupied.Size = new Size(196, 36);
            btnMarkOccupied.TabIndex = 30;
            btnMarkOccupied.Text = "Mark as Occupied";
            btnMarkOccupied.UseVisualStyleBackColor = false;
            btnMarkOccupied.Click += btnMarkOccupied_Click;
            // btnMarkAvailable
            btnMarkAvailable.BackColor = Color.FromArgb(40, 167, 69);
            btnMarkAvailable.Enabled = false;
            btnMarkAvailable.FlatAppearance.BorderSize = 0;
            btnMarkAvailable.FlatStyle = FlatStyle.Flat;
            btnMarkAvailable.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMarkAvailable.ForeColor = Color.White;
            btnMarkAvailable.Location = new Point(15, 312);
            btnMarkAvailable.Name = "btnMarkAvailable";
            btnMarkAvailable.Size = new Size(196, 36);
            btnMarkAvailable.TabIndex = 31;
            btnMarkAvailable.Text = "Mark as Available";
            btnMarkAvailable.UseVisualStyleBackColor = false;
            btnMarkAvailable.Click += btnMarkAvailable_Click;
            // btnMarkReserved
            btnMarkReserved.BackColor = Color.FromArgb(133, 100, 4);
            btnMarkReserved.Enabled = false;
            btnMarkReserved.FlatAppearance.BorderSize = 0;
            btnMarkReserved.FlatStyle = FlatStyle.Flat;
            btnMarkReserved.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMarkReserved.ForeColor = Color.White;
            btnMarkReserved.Location = new Point(15, 358);
            btnMarkReserved.Name = "btnMarkReserved";
            btnMarkReserved.Size = new Size(196, 36);
            btnMarkReserved.TabIndex = 32;
            btnMarkReserved.Text = "Reserve for Person…";
            btnMarkReserved.UseVisualStyleBackColor = false;
            btnMarkReserved.Click += btnMarkReserved_Click;
            // btnClearReserved
            btnClearReserved.BackColor = Color.DimGray;
            btnClearReserved.Enabled = false;
            btnClearReserved.FlatAppearance.BorderSize = 0;
            btnClearReserved.FlatStyle = FlatStyle.Flat;
            btnClearReserved.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClearReserved.ForeColor = Color.White;
            btnClearReserved.Location = new Point(15, 402);
            btnClearReserved.Name = "btnClearReserved";
            btnClearReserved.Size = new Size(196, 36);
            btnClearReserved.TabIndex = 33;
            btnClearReserved.Text = "Clear Reservation";
            btnClearReserved.UseVisualStyleBackColor = false;
            btnClearReserved.Click += btnClearReserved_Click;
            // lblReservedFor
            lblReservedFor.AutoSize = false;
            lblReservedFor.BackColor = Color.FromArgb(255, 243, 205);
            lblReservedFor.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblReservedFor.ForeColor = Color.FromArgb(133, 100, 4);
            lblReservedFor.Location = new Point(15, 252);
            lblReservedFor.Name = "lblReservedFor";
            lblReservedFor.Padding = new Padding(6, 3, 6, 3);
            lblReservedFor.Size = new Size(196, 22);
            lblReservedFor.TabIndex = 26;
            lblReservedFor.Visible = false;
            // lblUserHint
            lblUserHint.AutoSize = false;
            lblUserHint.Font = new Font("Segoe UI", 8.5F);
            lblUserHint.ForeColor = Color.DimGray;
            lblUserHint.Location = new Point(15, 252);
            lblUserHint.Name = "lblUserHint";
            lblUserHint.Size = new Size(196, 60);
            lblUserHint.TabIndex = 27;
            lblUserHint.Text = "Green = Available\nRed = Occupied\nYellow = Reserved\n\nAsk security for an available spot.";
            lblUserHint.Visible = false;
            // 
            // lblSpotStatus
            // 
            lblSpotStatus.AutoSize = true;
            lblSpotStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSpotStatus.Location = new Point(15, 233);
            lblSpotStatus.Name = "lblSpotStatus";
            lblSpotStatus.Size = new Size(0, 19);
            lblSpotStatus.TabIndex = 25;
            // 
            // lblSpotStatusLbl
            // 
            lblSpotStatusLbl.AutoSize = true;
            lblSpotStatusLbl.Font = new Font("Segoe UI", 8.5F);
            lblSpotStatusLbl.ForeColor = Color.Gray;
            lblSpotStatusLbl.Location = new Point(15, 215);
            lblSpotStatusLbl.Name = "lblSpotStatusLbl";
            lblSpotStatusLbl.Size = new Size(42, 15);
            lblSpotStatusLbl.TabIndex = 24;
            lblSpotStatusLbl.Text = "Status:";
            // 
            // lblSpotLot
            // 
            lblSpotLot.AutoSize = true;
            lblSpotLot.Font = new Font("Segoe UI", 8.5F);
            lblSpotLot.ForeColor = Color.DimGray;
            lblSpotLot.Location = new Point(15, 195);
            lblSpotLot.Name = "lblSpotLot";
            lblSpotLot.Size = new Size(0, 15);
            lblSpotLot.TabIndex = 23;
            // 
            // lblSelectedSpot
            // 
            lblSelectedSpot.AutoSize = true;
            lblSelectedSpot.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblSelectedSpot.Location = new Point(15, 155);
            lblSelectedSpot.Name = "lblSelectedSpot";
            lblSelectedSpot.Size = new Size(24, 32);
            lblSelectedSpot.TabIndex = 22;
            lblSelectedSpot.Text = "-";
            // 
            // lblSelectedSpotTitle
            // 
            lblSelectedSpotTitle.AutoSize = true;
            lblSelectedSpotTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSelectedSpotTitle.ForeColor = Color.Maroon;
            lblSelectedSpotTitle.Location = new Point(15, 134);
            lblSelectedSpotTitle.Name = "lblSelectedSpotTitle";
            lblSelectedSpotTitle.Size = new Size(85, 15);
            lblSelectedSpotTitle.TabIndex = 21;
            lblSelectedSpotTitle.Text = "Selected Spot";
            // 
            // panelDivider
            // 
            panelDivider.BackColor = Color.Gainsboro;
            panelDivider.Location = new Point(15, 124);
            panelDivider.Name = "panelDivider";
            panelDivider.Size = new Size(196, 1);
            panelDivider.TabIndex = 20;
            // 
            // lblHours
            // 
            lblHours.AutoSize = true;
            lblHours.Font = new Font("Segoe UI", 8.5F);
            lblHours.ForeColor = Color.DimGray;
            lblHours.Location = new Point(15, 98);
            lblHours.Name = "lblHours";
            lblHours.Size = new Size(42, 15);
            lblHours.TabIndex = 4;
            lblHours.Text = "Hours:";
            // 
            // lblDepartments
            // 
            lblDepartments.AutoSize = true;
            lblDepartments.Font = new Font("Segoe UI", 8.5F);
            lblDepartments.ForeColor = Color.DimGray;
            lblDepartments.Location = new Point(15, 76);
            lblDepartments.Name = "lblDepartments";
            lblDepartments.Size = new Size(78, 15);
            lblDepartments.TabIndex = 1;
            lblDepartments.Text = "Departments:";
            // 
            // lblBuildingName
            // 
            lblBuildingName.AutoSize = true;
            lblBuildingName.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBuildingName.Location = new Point(15, 50);
            lblBuildingName.Name = "lblBuildingName";
            lblBuildingName.Size = new Size(15, 20);
            lblBuildingName.TabIndex = 2;
            lblBuildingName.Text = "-";
            // 
            // lblInfoTitle
            // 
            lblInfoTitle.AutoSize = true;
            lblInfoTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInfoTitle.ForeColor = Color.Maroon;
            lblInfoTitle.Location = new Point(15, 15);
            lblInfoTitle.Name = "lblInfoTitle";
            lblInfoTitle.Size = new Size(154, 25);
            lblInfoTitle.TabIndex = 0;
            lblInfoTitle.Text = "Selected Parking";
            // 
            // ParkingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 761);
            Controls.Add(panelMain);
            Controls.Add(panelHeader);
            Controls.Add(panelSidebar);
            Name = "ParkingForm";
            Text = "ParkingForm";
            Load += ParkingForm_Load;
            panelSidebar.ResumeLayout(false);
            panelSidebar.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelMain.ResumeLayout(false);
            panelLeft.ResumeLayout(false);
            panelMap.ResumeLayout(false);
            panelSpotMapOuter.ResumeLayout(false);
            panelLegend.ResumeLayout(false);
            panelLegend.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLegendRes).EndInit();
            ((System.ComponentModel.ISupportInitialize)picLegendOcc).EndInit();
            ((System.ComponentModel.ISupportInitialize)picLegendAvail).EndInit();
            panelStats.ResumeLayout(false);
            panelStats.PerformLayout();
            panelMenu.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnFacilities;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label Mainlabel;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.ListView lstParking;
        private System.Windows.Forms.Panel panelSpotMapOuter;
        private System.Windows.Forms.Label lblSpotMapTitle;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Label lblStatAvailLbl;
        private System.Windows.Forms.Label lblStatAvail;
        private System.Windows.Forms.Label lblStatOccLbl;
        private System.Windows.Forms.Label lblStatOccupied;
        private System.Windows.Forms.Label lblStatTotLbl;
        private System.Windows.Forms.Label lblStatTotal;
        private System.Windows.Forms.Panel panelLegend;
        private System.Windows.Forms.Label lblLegendAvail;
        private System.Windows.Forms.Label lblLegendOcc;
        private System.Windows.Forms.Label lblLegendRes;
        private System.Windows.Forms.PictureBox picLegendAvail;
        private System.Windows.Forms.PictureBox picLegendOcc;
        private System.Windows.Forms.PictureBox picLegendRes;
        private System.Windows.Forms.Panel panelSpotMap;
        private System.Windows.Forms.Panel panelMap;
        private GMap.NET.WindowsForms.GMapControl gMapControl1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblInfoTitle;
        private System.Windows.Forms.Label lblBuildingName;
        private System.Windows.Forms.Label lblDepartments;
        private System.Windows.Forms.Label lblHours;
        private System.Windows.Forms.Panel panelDivider;
        private System.Windows.Forms.Label lblSelectedSpotTitle;
        private System.Windows.Forms.Label lblSelectedSpot;
        private System.Windows.Forms.Label lblSpotLot;
        private System.Windows.Forms.Label lblSpotStatusLbl;
        private System.Windows.Forms.Label lblSpotStatus;
        private System.Windows.Forms.Label lblReservedFor;
        private System.Windows.Forms.Label lblUserHint;
        private System.Windows.Forms.Button btnMarkOccupied;
        private System.Windows.Forms.Button btnMarkAvailable;
        private System.Windows.Forms.Button btnMarkReserved;
        private System.Windows.Forms.Button btnClearReserved;
    }
}
