namespace Campus_Guide_Menu
{
    partial class RoutesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RoutesForm));
            panelSidebar = new Panel();
            btnRoutes = new Button();
            btnFacilities = new Button();
            label3 = new Label();
            panelHeader = new Panel();
            pictureBox1 = new PictureBox();
            lblHeaderSub = new Label();
            Mainlabel = new Label();
            panelContent = new Panel();
            panelMapArea = new Panel();
            panelMap = new Panel();
            gMapControl1 = new GMap.NET.WindowsForms.GMapControl();
            panelSteps = new Panel();
            panelRouteStats = new Panel();
            panelStatDist = new Panel();
            lblStatDistLbl = new Label();
            lblStatDist = new Label();
            panelStatTime = new Panel();
            lblStatTimeLbl = new Label();
            lblStatTime = new Label();
            panelStatWaypoints = new Panel();
            lblStatWaypointsLbl = new Label();
            lblStatWaypoints = new Label();
            panelRouteControls = new Panel();
            panelStartRow = new Panel();
            picDotStart = new Panel();
            lblStartLabel = new Label();
            cmbStart = new ComboBox();
            panelConnector = new Panel();
            panelConnectorLine = new Panel();
            btnSwap = new Button();
            panelEndRow = new Panel();
            picDotEnd = new Panel();
            lblEndLabel = new Label();
            cmbEnd = new ComboBox();
            btnGetRoute = new Button();
            panelRightPanel = new Panel();
            lblRouteNote = new Label();
            lblRouteSummaryType = new Label();
            lblRouteSummaryTime = new Label();
            lblRouteSummaryDist = new Label();
            panelSummaryDivider = new Panel();
            lblRouteSummaryTitle = new Label();
            lblRightPanelTitle = new Label();
            panelSidebar.SuspendLayout();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelContent.SuspendLayout();
            panelMapArea.SuspendLayout();
            panelMap.SuspendLayout();
            panelRouteStats.SuspendLayout();
            panelStatDist.SuspendLayout();
            panelStatTime.SuspendLayout();
            panelStatWaypoints.SuspendLayout();
            panelRouteControls.SuspendLayout();
            panelStartRow.SuspendLayout();
            panelConnector.SuspendLayout();
            panelEndRow.SuspendLayout();
            panelRightPanel.SuspendLayout();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.Maroon;
            panelSidebar.Controls.Add(btnRoutes);
            panelSidebar.Controls.Add(btnFacilities);
            panelSidebar.Controls.Add(label3);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(220, 761);
            panelSidebar.TabIndex = 7;
            // 
            // btnRoutes
            // 
            btnRoutes.BackColor = Color.Transparent;
            btnRoutes.FlatAppearance.BorderSize = 0;
            btnRoutes.FlatStyle = FlatStyle.Flat;
            btnRoutes.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRoutes.ForeColor = Color.White;
            btnRoutes.Image = (Image)resources.GetObject("btnRoutes.Image");
            btnRoutes.ImageAlign = ContentAlignment.MiddleLeft;
            btnRoutes.Location = new Point(0, 113);
            btnRoutes.Name = "btnRoutes";
            btnRoutes.Padding = new Padding(20, 0, 0, 0);
            btnRoutes.Size = new Size(200, 50);
            btnRoutes.TabIndex = 3;
            btnRoutes.Text = "Routes";
            btnRoutes.TextAlign = ContentAlignment.MiddleLeft;
            btnRoutes.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRoutes.UseVisualStyleBackColor = false;
            btnRoutes.MouseEnter += btn_MouseEnter;
            btnRoutes.MouseLeave += btn_MouseLeave;
            // 
            // btnFacilities
            // 
            btnFacilities.BackColor = Color.Transparent;
            btnFacilities.FlatAppearance.BorderSize = 0;
            btnFacilities.FlatStyle = FlatStyle.Flat;
            btnFacilities.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFacilities.ForeColor = Color.White;
            btnFacilities.ImageAlign = ContentAlignment.MiddleLeft;
            btnFacilities.Location = new Point(0, 169);
            btnFacilities.Name = "btnFacilities";
            btnFacilities.Padding = new Padding(20, 0, 0, 0);
            btnFacilities.Size = new Size(200, 50);
            btnFacilities.TabIndex = 4;
            btnFacilities.Text = "Back";
            btnFacilities.TextAlign = ContentAlignment.MiddleLeft;
            btnFacilities.UseVisualStyleBackColor = false;
            btnFacilities.Click += btnFacilities_Click;
            btnFacilities.MouseEnter += btn_MouseEnter;
            btnFacilities.MouseLeave += btn_MouseLeave;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(12, 6);
            label3.Name = "label3";
            label3.Padding = new Padding(20);
            label3.Size = new Size(195, 70);
            label3.TabIndex = 1;
            label3.Text = "Campus Guide";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Maroon;
            panelHeader.Controls.Add(pictureBox1);
            panelHeader.Controls.Add(lblHeaderSub);
            panelHeader.Controls.Add(Mainlabel);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(220, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(964, 70);
            panelHeader.TabIndex = 8;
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
            // lblHeaderSub
            // 
            lblHeaderSub.AutoSize = true;
            lblHeaderSub.Font = new Font("Segoe UI", 8.5F);
            lblHeaderSub.ForeColor = Color.FromArgb(200, 200, 200);
            lblHeaderSub.Location = new Point(160, 32);
            lblHeaderSub.Name = "lblHeaderSub";
            lblHeaderSub.Size = new Size(167, 15);
            lblHeaderSub.TabIndex = 2;
            lblHeaderSub.Text = "Walking directions on campus";
            // 
            // Mainlabel
            // 
            Mainlabel.AutoSize = true;
            Mainlabel.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Mainlabel.ForeColor = Color.White;
            Mainlabel.Location = new Point(6, -7);
            Mainlabel.Name = "Mainlabel";
            Mainlabel.Padding = new Padding(20);
            Mainlabel.Size = new Size(145, 77);
            Mainlabel.TabIndex = 0;
            Mainlabel.Text = "Routes";
            Mainlabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.WhiteSmoke;
            panelContent.Controls.Add(panelMapArea);
            panelContent.Controls.Add(panelRightPanel);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(220, 70);
            panelContent.Name = "panelContent";
            panelContent.Padding = new Padding(10);
            panelContent.Size = new Size(964, 691);
            panelContent.TabIndex = 9;
            // 
            // panelMapArea
            // 
            panelMapArea.Controls.Add(panelMap);
            panelMapArea.Controls.Add(panelSteps);
            panelMapArea.Controls.Add(panelRouteStats);
            panelMapArea.Controls.Add(panelRouteControls);
            panelMapArea.Dock = DockStyle.Fill;
            panelMapArea.Location = new Point(10, 10);
            panelMapArea.Name = "panelMapArea";
            panelMapArea.Padding = new Padding(0, 0, 10, 0);
            panelMapArea.Size = new Size(714, 671);
            panelMapArea.TabIndex = 0;
            // 
            // panelMap
            // 
            panelMap.Controls.Add(gMapControl1);
            panelMap.Dock = DockStyle.Fill;
            panelMap.Location = new Point(0, 148);
            panelMap.Name = "panelMap";
            panelMap.Size = new Size(704, 327);
            panelMap.TabIndex = 1;
            // 
            // gMapControl1
            // 
            gMapControl1.BackColor = Color.White;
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
            gMapControl1.Size = new Size(704, 327);
            gMapControl1.TabIndex = 6;
            gMapControl1.Zoom = 0D;
            // 
            // panelSteps
            // 
            panelSteps.AutoScroll = true;
            panelSteps.BackColor = Color.White;
            panelSteps.BorderStyle = BorderStyle.FixedSingle;
            panelSteps.Dock = DockStyle.Bottom;
            panelSteps.Location = new Point(0, 475);
            panelSteps.Name = "panelSteps";
            panelSteps.Padding = new Padding(6);
            panelSteps.Size = new Size(704, 140);
            panelSteps.TabIndex = 3;
            panelSteps.Visible = false;
            // 
            // panelRouteStats
            // 
            panelRouteStats.BackColor = Color.White;
            panelRouteStats.BorderStyle = BorderStyle.FixedSingle;
            panelRouteStats.Controls.Add(panelStatDist);
            panelRouteStats.Controls.Add(panelStatTime);
            panelRouteStats.Controls.Add(panelStatWaypoints);
            panelRouteStats.Dock = DockStyle.Bottom;
            panelRouteStats.Location = new Point(0, 615);
            panelRouteStats.Name = "panelRouteStats";
            panelRouteStats.Padding = new Padding(8, 6, 8, 6);
            panelRouteStats.Size = new Size(704, 56);
            panelRouteStats.TabIndex = 2;
            panelRouteStats.Visible = false;
            // 
            // panelStatDist
            // 
            panelStatDist.BackColor = Color.FromArgb(245, 245, 245);
            panelStatDist.Controls.Add(lblStatDistLbl);
            panelStatDist.Controls.Add(lblStatDist);
            panelStatDist.Location = new Point(8, 6);
            panelStatDist.Name = "panelStatDist";
            panelStatDist.Size = new Size(200, 40);
            panelStatDist.TabIndex = 0;
            // 
            // lblStatDistLbl
            // 
            lblStatDistLbl.AutoSize = true;
            lblStatDistLbl.Font = new Font("Segoe UI", 7.5F);
            lblStatDistLbl.ForeColor = Color.DimGray;
            lblStatDistLbl.Location = new Point(4, 2);
            lblStatDistLbl.Name = "lblStatDistLbl";
            lblStatDistLbl.Size = new Size(42, 12);
            lblStatDistLbl.TabIndex = 0;
            lblStatDistLbl.Text = "Distance";
            // 
            // lblStatDist
            // 
            lblStatDist.AutoSize = true;
            lblStatDist.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblStatDist.ForeColor = Color.Maroon;
            lblStatDist.Location = new Point(4, 16);
            lblStatDist.Name = "lblStatDist";
            lblStatDist.Size = new Size(19, 25);
            lblStatDist.TabIndex = 1;
            lblStatDist.Text = "-";
            // 
            // panelStatTime
            // 
            panelStatTime.BackColor = Color.FromArgb(245, 245, 245);
            panelStatTime.Controls.Add(lblStatTimeLbl);
            panelStatTime.Controls.Add(lblStatTime);
            panelStatTime.Location = new Point(220, 6);
            panelStatTime.Name = "panelStatTime";
            panelStatTime.Size = new Size(200, 40);
            panelStatTime.TabIndex = 1;
            // 
            // lblStatTimeLbl
            // 
            lblStatTimeLbl.AutoSize = true;
            lblStatTimeLbl.Font = new Font("Segoe UI", 7.5F);
            lblStatTimeLbl.ForeColor = Color.DimGray;
            lblStatTimeLbl.Location = new Point(4, 2);
            lblStatTimeLbl.Name = "lblStatTimeLbl";
            lblStatTimeLbl.Size = new Size(48, 12);
            lblStatTimeLbl.TabIndex = 0;
            lblStatTimeLbl.Text = "Walk time";
            // 
            // lblStatTime
            // 
            lblStatTime.AutoSize = true;
            lblStatTime.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblStatTime.ForeColor = Color.Maroon;
            lblStatTime.Location = new Point(4, 16);
            lblStatTime.Name = "lblStatTime";
            lblStatTime.Size = new Size(19, 25);
            lblStatTime.TabIndex = 1;
            lblStatTime.Text = "-";
            // 
            // panelStatWaypoints
            // 
            panelStatWaypoints.BackColor = Color.FromArgb(245, 245, 245);
            panelStatWaypoints.Controls.Add(lblStatWaypointsLbl);
            panelStatWaypoints.Controls.Add(lblStatWaypoints);
            panelStatWaypoints.Location = new Point(432, 6);
            panelStatWaypoints.Name = "panelStatWaypoints";
            panelStatWaypoints.Size = new Size(200, 40);
            panelStatWaypoints.TabIndex = 2;
            // 
            // lblStatWaypointsLbl
            // 
            lblStatWaypointsLbl.AutoSize = true;
            lblStatWaypointsLbl.Font = new Font("Segoe UI", 7.5F);
            lblStatWaypointsLbl.ForeColor = Color.DimGray;
            lblStatWaypointsLbl.Location = new Point(4, 2);
            lblStatWaypointsLbl.Name = "lblStatWaypointsLbl";
            lblStatWaypointsLbl.Size = new Size(51, 12);
            lblStatWaypointsLbl.TabIndex = 0;
            lblStatWaypointsLbl.Text = "Waypoints";
            // 
            // lblStatWaypoints
            // 
            lblStatWaypoints.AutoSize = true;
            lblStatWaypoints.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblStatWaypoints.ForeColor = Color.Maroon;
            lblStatWaypoints.Location = new Point(4, 16);
            lblStatWaypoints.Name = "lblStatWaypoints";
            lblStatWaypoints.Size = new Size(19, 25);
            lblStatWaypoints.TabIndex = 1;
            lblStatWaypoints.Text = "-";
            // 
            // panelRouteControls
            // 
            panelRouteControls.BackColor = Color.White;
            panelRouteControls.BorderStyle = BorderStyle.FixedSingle;
            panelRouteControls.Controls.Add(panelStartRow);
            panelRouteControls.Controls.Add(panelConnector);
            panelRouteControls.Controls.Add(panelEndRow);
            panelRouteControls.Controls.Add(btnGetRoute);
            panelRouteControls.Dock = DockStyle.Top;
            panelRouteControls.Location = new Point(0, 0);
            panelRouteControls.Name = "panelRouteControls";
            panelRouteControls.Padding = new Padding(12, 10, 12, 10);
            panelRouteControls.Size = new Size(704, 148);
            panelRouteControls.TabIndex = 0;
            // 
            // panelStartRow
            // 
            panelStartRow.Controls.Add(picDotEnd);
            panelStartRow.Controls.Add(lblEndLabel);
            panelStartRow.Controls.Add(cmbEnd);
            panelStartRow.Dock = DockStyle.Top;
            panelStartRow.Location = new Point(12, 70);
            panelStartRow.Name = "panelStartRow";
            panelStartRow.Size = new Size(678, 38);
            panelStartRow.TabIndex = 0;
            // 
            // picDotStart
            // 
            picDotStart.BackColor = Color.FromArgb(40, 167, 69);
            picDotStart.Location = new Point(3, 11);
            picDotStart.Name = "picDotStart";
            picDotStart.Size = new Size(10, 10);
            picDotStart.TabIndex = 0;
            // 
            // lblStartLabel
            // 
            lblStartLabel.AutoSize = true;
            lblStartLabel.Font = new Font("Segoe UI", 8.5F);
            lblStartLabel.ForeColor = Color.DimGray;
            lblStartLabel.Location = new Point(21, -3);
            lblStartLabel.Name = "lblStartLabel";
            lblStartLabel.Size = new Size(35, 15);
            lblStartLabel.TabIndex = 1;
            lblStartLabel.Text = "From";
            // 
            // cmbStart
            // 
            cmbStart.FormattingEnabled = true;
            cmbStart.Location = new Point(21, 15);
            cmbStart.Name = "cmbStart";
            cmbStart.Size = new Size(580, 23);
            cmbStart.TabIndex = 2;
            // 
            // panelConnector
            // 
            panelConnector.Controls.Add(panelConnectorLine);
            panelConnector.Controls.Add(btnSwap);
            panelConnector.Dock = DockStyle.Top;
            panelConnector.Location = new Point(12, 48);
            panelConnector.Name = "panelConnector";
            panelConnector.Size = new Size(678, 22);
            panelConnector.TabIndex = 1;
            // 
            // panelConnectorLine
            // 
            panelConnectorLine.BackColor = Color.Gainsboro;
            panelConnectorLine.Location = new Point(4, 0);
            panelConnectorLine.Name = "panelConnectorLine";
            panelConnectorLine.Size = new Size(2, 22);
            panelConnectorLine.TabIndex = 0;
            // 
            // btnSwap
            // 
            btnSwap.BackColor = Color.White;
            btnSwap.FlatAppearance.BorderColor = Color.Gainsboro;
            btnSwap.FlatStyle = FlatStyle.Flat;
            btnSwap.Font = new Font("Segoe UI", 11F);
            btnSwap.ForeColor = Color.DimGray;
            btnSwap.Location = new Point(596, 0);
            btnSwap.Name = "btnSwap";
            btnSwap.Size = new Size(26, 22);
            btnSwap.TabIndex = 1;
            btnSwap.Text = "⇅";
            btnSwap.UseVisualStyleBackColor = false;
            btnSwap.Click += btnSwap_Click;
            // 
            // panelEndRow
            // 
            panelEndRow.Controls.Add(cmbStart);
            panelEndRow.Controls.Add(picDotStart);
            panelEndRow.Controls.Add(lblStartLabel);
            panelEndRow.Dock = DockStyle.Top;
            panelEndRow.Location = new Point(12, 10);
            panelEndRow.Name = "panelEndRow";
            panelEndRow.Size = new Size(678, 38);
            panelEndRow.TabIndex = 2;
            // 
            // picDotEnd
            // 
            picDotEnd.BackColor = Color.FromArgb(220, 53, 69);
            picDotEnd.Location = new Point(3, 13);
            picDotEnd.Name = "picDotEnd";
            picDotEnd.Size = new Size(10, 10);
            picDotEnd.TabIndex = 0;
            // 
            // lblEndLabel
            // 
            lblEndLabel.AutoSize = true;
            lblEndLabel.Font = new Font("Segoe UI", 8.5F);
            lblEndLabel.ForeColor = Color.DimGray;
            lblEndLabel.Location = new Point(21, -1);
            lblEndLabel.Name = "lblEndLabel";
            lblEndLabel.Size = new Size(20, 15);
            lblEndLabel.TabIndex = 1;
            lblEndLabel.Text = "To";
            // 
            // cmbEnd
            // 
            cmbEnd.FormattingEnabled = true;
            cmbEnd.Location = new Point(21, 15);
            cmbEnd.Name = "cmbEnd";
            cmbEnd.Size = new Size(580, 23);
            cmbEnd.TabIndex = 2;
            // 
            // btnGetRoute
            // 
            btnGetRoute.BackColor = Color.Maroon;
            btnGetRoute.FlatAppearance.BorderSize = 0;
            btnGetRoute.FlatStyle = FlatStyle.Flat;
            btnGetRoute.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGetRoute.ForeColor = Color.White;
            btnGetRoute.Location = new Point(12, 108);
            btnGetRoute.Name = "btnGetRoute";
            btnGetRoute.Size = new Size(674, 36);
            btnGetRoute.TabIndex = 3;
            btnGetRoute.Text = "Get Directions";
            btnGetRoute.UseVisualStyleBackColor = false;
            btnGetRoute.Click += btnGetRoute_Click;
            // 
            // panelRightPanel
            // 
            panelRightPanel.BackColor = Color.White;
            panelRightPanel.BorderStyle = BorderStyle.FixedSingle;
            panelRightPanel.Controls.Add(lblRouteNote);
            panelRightPanel.Controls.Add(lblRouteSummaryType);
            panelRightPanel.Controls.Add(lblRouteSummaryTime);
            panelRightPanel.Controls.Add(lblRouteSummaryDist);
            panelRightPanel.Controls.Add(panelSummaryDivider);
            panelRightPanel.Controls.Add(lblRouteSummaryTitle);
            panelRightPanel.Controls.Add(lblRightPanelTitle);
            panelRightPanel.Dock = DockStyle.Right;
            panelRightPanel.Location = new Point(724, 10);
            panelRightPanel.Name = "panelRightPanel";
            panelRightPanel.Padding = new Padding(14);
            panelRightPanel.Size = new Size(230, 671);
            panelRightPanel.TabIndex = 1;
            // 
            // lblRouteNote
            // 
            lblRouteNote.Font = new Font("Segoe UI", 8F);
            lblRouteNote.ForeColor = Color.FromArgb(120, 120, 120);
            lblRouteNote.Location = new Point(14, 168);
            lblRouteNote.Name = "lblRouteNote";
            lblRouteNote.Size = new Size(196, 60);
            lblRouteNote.TabIndex = 6;
            lblRouteNote.Text = "Note: Routes are manually mapped. Additional paths will be added.";
            lblRouteNote.Visible = false;
            // 
            // lblRouteSummaryType
            // 
            lblRouteSummaryType.AutoSize = true;
            lblRouteSummaryType.Font = new Font("Segoe UI", 8.5F);
            lblRouteSummaryType.ForeColor = Color.DimGray;
            lblRouteSummaryType.Location = new Point(14, 138);
            lblRouteSummaryType.Name = "lblRouteSummaryType";
            lblRouteSummaryType.Size = new Size(0, 15);
            lblRouteSummaryType.TabIndex = 5;
            // 
            // lblRouteSummaryTime
            // 
            lblRouteSummaryTime.AutoSize = true;
            lblRouteSummaryTime.Font = new Font("Segoe UI", 8.5F);
            lblRouteSummaryTime.ForeColor = Color.DimGray;
            lblRouteSummaryTime.Location = new Point(14, 116);
            lblRouteSummaryTime.Name = "lblRouteSummaryTime";
            lblRouteSummaryTime.Size = new Size(0, 15);
            lblRouteSummaryTime.TabIndex = 4;
            // 
            // lblRouteSummaryDist
            // 
            lblRouteSummaryDist.AutoSize = true;
            lblRouteSummaryDist.Font = new Font("Segoe UI", 8.5F);
            lblRouteSummaryDist.ForeColor = Color.DimGray;
            lblRouteSummaryDist.Location = new Point(14, 94);
            lblRouteSummaryDist.Name = "lblRouteSummaryDist";
            lblRouteSummaryDist.Size = new Size(0, 15);
            lblRouteSummaryDist.TabIndex = 3;
            // 
            // panelSummaryDivider
            // 
            panelSummaryDivider.BackColor = Color.Gainsboro;
            panelSummaryDivider.Location = new Point(14, 44);
            panelSummaryDivider.Name = "panelSummaryDivider";
            panelSummaryDivider.Size = new Size(196, 1);
            panelSummaryDivider.TabIndex = 1;
            // 
            // lblRouteSummaryTitle
            // 
            lblRouteSummaryTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRouteSummaryTitle.ForeColor = Color.FromArgb(30, 30, 30);
            lblRouteSummaryTitle.Location = new Point(14, 52);
            lblRouteSummaryTitle.Name = "lblRouteSummaryTitle";
            lblRouteSummaryTitle.Size = new Size(196, 36);
            lblRouteSummaryTitle.TabIndex = 2;
            lblRouteSummaryTitle.Text = "Select start and destination";
            // 
            // lblRightPanelTitle
            // 
            lblRightPanelTitle.AutoSize = true;
            lblRightPanelTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRightPanelTitle.ForeColor = Color.Maroon;
            lblRightPanelTitle.Location = new Point(14, 14);
            lblRightPanelTitle.Name = "lblRightPanelTitle";
            lblRightPanelTitle.Size = new Size(90, 21);
            lblRightPanelTitle.TabIndex = 0;
            lblRightPanelTitle.Text = "Route Info";
            // 
            // RoutesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 761);
            Controls.Add(panelContent);
            Controls.Add(panelHeader);
            Controls.Add(panelSidebar);
            Name = "RoutesForm";
            Text = "RoutesForm";
            Load += RoutesForm_Load;
            panelSidebar.ResumeLayout(false);
            panelSidebar.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelContent.ResumeLayout(false);
            panelMapArea.ResumeLayout(false);
            panelMap.ResumeLayout(false);
            panelRouteStats.ResumeLayout(false);
            panelStatDist.ResumeLayout(false);
            panelStatDist.PerformLayout();
            panelStatTime.ResumeLayout(false);
            panelStatTime.PerformLayout();
            panelStatWaypoints.ResumeLayout(false);
            panelStatWaypoints.PerformLayout();
            panelRouteControls.ResumeLayout(false);
            panelStartRow.ResumeLayout(false);
            panelStartRow.PerformLayout();
            panelConnector.ResumeLayout(false);
            panelEndRow.ResumeLayout(false);
            panelEndRow.PerformLayout();
            panelRightPanel.ResumeLayout(false);
            panelRightPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Button btnRoutes;
        private System.Windows.Forms.Button btnFacilities;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label Mainlabel;
        private System.Windows.Forms.Label lblHeaderSub;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelMapArea;
        private System.Windows.Forms.Panel panelRouteControls;
        private System.Windows.Forms.Panel panelStartRow;
        private System.Windows.Forms.Panel picDotStart;
        private System.Windows.Forms.Label lblStartLabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbStart;
        private System.Windows.Forms.Panel panelConnector;
        private System.Windows.Forms.Panel panelConnectorLine;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.Panel panelEndRow;
        private System.Windows.Forms.Panel picDotEnd;
        private System.Windows.Forms.Label lblEndLabel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbEnd;
        private System.Windows.Forms.Button btnGetRoute;
        private System.Windows.Forms.Panel panelMap;
        private GMap.NET.WindowsForms.GMapControl gMapControl1;
        private System.Windows.Forms.Panel panelRouteStats;
        private System.Windows.Forms.Panel panelStatDist;
        private System.Windows.Forms.Label lblStatDistLbl;
        private System.Windows.Forms.Label lblStatDist;
        private System.Windows.Forms.Panel panelStatTime;
        private System.Windows.Forms.Label lblStatTimeLbl;
        private System.Windows.Forms.Label lblStatTime;
        private System.Windows.Forms.Panel panelStatWaypoints;
        private System.Windows.Forms.Label lblStatWaypointsLbl;
        private System.Windows.Forms.Label lblStatWaypoints;
        private System.Windows.Forms.Panel panelSteps;
        private System.Windows.Forms.Panel panelRightPanel;
        private System.Windows.Forms.Label lblRightPanelTitle;
        private System.Windows.Forms.Panel panelSummaryDivider;
        private System.Windows.Forms.Label lblRouteSummaryTitle;
        private System.Windows.Forms.Label lblRouteSummaryDist;
        private System.Windows.Forms.Label lblRouteSummaryTime;
        private System.Windows.Forms.Label lblRouteSummaryType;
        private System.Windows.Forms.Label lblRouteNote;
    }
}
