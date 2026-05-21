namespace Campus_Guide_Menu
{
    partial class AnalyticsForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panelSidebar = new Panel();
            panelUserChip = new Panel();
            lblUserInitials = new Label();
            panelUserText = new Panel();
            lblUserName = new Label();
            lblUserRole = new Label();
            label1 = new Label();
            btnAnalytics = new Button();
            btnBack = new Button();
            panelHeader = new Panel();
            pictureBox1 = new PictureBox();
            btnRefresh = new Button();
            lblHeaderSub = new Label();
            Mainlabel = new Label();
            panelMain = new Panel();
            panelTableOuter = new Panel();
            dgvReservations = new DataGridView();
            panelSearchBar = new Panel();
            lblResultCount = new Label();
            btnClearSearch = new Button();
            txtSearch = new TextBox();
            lblTableTitle = new Label();
            panelPeakDaysOuter = new Panel();
            panelPeakDays = new Panel();
            lblPeakDaysTitle = new Label();
            panelPeakOuter = new Panel();
            panelPeakHours = new Panel();
            lblPeakHoursTitle = new Label();
            panelChartsRow = new Panel();
            panelBarOuter = new Panel();
            panelBarChart = new Panel();
            lblBarTitle = new Label();
            panelDonutOuter = new Panel();
            panelDonutRow = new Panel();
            panelDonut = new Panel();
            panelDonutLegend = new Panel();
            lblDonutTitle = new Label();
            panelMetricsRow = new Panel();
            panelMetric1 = new Panel();
            panelMetric2 = new Panel();
            panelMetric3 = new Panel();
            panelMetric4 = new Panel();
            panelSidebar.SuspendLayout();
            panelUserChip.SuspendLayout();
            panelUserText.SuspendLayout();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelMain.SuspendLayout();
            panelTableOuter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservations).BeginInit();
            panelSearchBar.SuspendLayout();
            panelPeakDaysOuter.SuspendLayout();
            panelPeakOuter.SuspendLayout();
            panelChartsRow.SuspendLayout();
            panelBarOuter.SuspendLayout();
            panelDonutOuter.SuspendLayout();
            panelDonutRow.SuspendLayout();
            panelMetricsRow.SuspendLayout();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.Maroon;
            panelSidebar.Controls.Add(panelUserChip);
            panelSidebar.Controls.Add(label1);
            panelSidebar.Controls.Add(btnAnalytics);
            panelSidebar.Controls.Add(btnBack);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(220, 761);
            panelSidebar.TabIndex = 0;
            // 
            // panelUserChip
            // 
            panelUserChip.BackColor = Color.FromArgb(120, 0, 0);
            panelUserChip.Controls.Add(lblUserInitials);
            panelUserChip.Controls.Add(panelUserText);
            panelUserChip.Location = new Point(0, 76);
            panelUserChip.Name = "panelUserChip";
            panelUserChip.Size = new Size(220, 44);
            panelUserChip.TabIndex = 5;
            // 
            // lblUserInitials
            // 
            lblUserInitials.BackColor = Color.FromArgb(160, 0, 0);
            lblUserInitials.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUserInitials.ForeColor = Color.White;
            lblUserInitials.Location = new Point(10, 7);
            lblUserInitials.Name = "lblUserInitials";
            lblUserInitials.Size = new Size(30, 30);
            lblUserInitials.TabIndex = 0;
            lblUserInitials.Text = "AU";
            lblUserInitials.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelUserText
            // 
            panelUserText.BackColor = Color.Transparent;
            panelUserText.Controls.Add(lblUserName);
            panelUserText.Controls.Add(lblUserRole);
            panelUserText.Location = new Point(46, 6);
            panelUserText.Name = "panelUserText";
            panelUserText.Size = new Size(160, 32);
            panelUserText.TabIndex = 1;
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUserName.ForeColor = Color.White;
            lblUserName.Location = new Point(0, 0);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(72, 15);
            lblUserName.TabIndex = 0;
            lblUserName.Text = "Admin User";
            // 
            // lblUserRole
            // 
            lblUserRole.AutoSize = true;
            lblUserRole.Font = new Font("Segoe UI", 8F);
            lblUserRole.ForeColor = Color.FromArgb(200, 200, 200);
            lblUserRole.Location = new Point(0, 16);
            lblUserRole.Name = "lblUserRole";
            lblUserRole.Size = new Size(77, 13);
            lblUserRole.TabIndex = 1;
            lblUserRole.Text = "Administrator";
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
            label1.TabIndex = 0;
            label1.Text = "Campus Guide";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAnalytics
            // 
            btnAnalytics.BackColor = Color.FromArgb(160, 0, 0);
            btnAnalytics.FlatAppearance.BorderSize = 0;
            btnAnalytics.FlatStyle = FlatStyle.Flat;
            btnAnalytics.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAnalytics.ForeColor = Color.White;
            btnAnalytics.ImageAlign = ContentAlignment.MiddleLeft;
            btnAnalytics.Location = new Point(0, 120);
            btnAnalytics.Name = "btnAnalytics";
            btnAnalytics.Padding = new Padding(20, 0, 0, 0);
            btnAnalytics.Size = new Size(200, 50);
            btnAnalytics.TabIndex = 1;
            btnAnalytics.Text = "Analytics";
            btnAnalytics.TextAlign = ContentAlignment.MiddleLeft;
            btnAnalytics.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAnalytics.UseVisualStyleBackColor = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Transparent;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.ImageAlign = ContentAlignment.MiddleLeft;
            btnBack.Location = new Point(0, 170);
            btnBack.Name = "btnBack";
            btnBack.Padding = new Padding(20, 0, 0, 0);
            btnBack.Size = new Size(200, 50);
            btnBack.TabIndex = 2;
            btnBack.Text = "Back";
            btnBack.TextAlign = ContentAlignment.MiddleLeft;
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            btnBack.MouseEnter += btn_MouseEnter;
            btnBack.MouseLeave += btn_MouseLeave;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Maroon;
            panelHeader.Controls.Add(pictureBox1);
            panelHeader.Controls.Add(btnRefresh);
            panelHeader.Controls.Add(lblHeaderSub);
            panelHeader.Controls.Add(Mainlabel);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(220, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(964, 70);
            panelHeader.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.Image = Properties.Resources.image_2b113536_9f75_4dd8_b9a1_63cda23faa90_removebg_preview;
            pictureBox1.Location = new Point(714, -24);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(250, 127);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(160, 0, 0);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(630, 20);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(80, 30);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // lblHeaderSub
            // 
            lblHeaderSub.AutoSize = true;
            lblHeaderSub.Font = new Font("Segoe UI", 8.5F);
            lblHeaderSub.ForeColor = Color.FromArgb(200, 200, 200);
            lblHeaderSub.Location = new Point(180, 32);
            lblHeaderSub.Name = "lblHeaderSub";
            lblHeaderSub.Size = new Size(210, 15);
            lblHeaderSub.TabIndex = 2;
            lblHeaderSub.Text = "Admin only — live data from database";
            // 
            // Mainlabel
            // 
            Mainlabel.AutoSize = true;
            Mainlabel.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Mainlabel.ForeColor = Color.White;
            Mainlabel.Location = new Point(6, -7);
            Mainlabel.Name = "Mainlabel";
            Mainlabel.Padding = new Padding(20);
            Mainlabel.Size = new Size(174, 77);
            Mainlabel.TabIndex = 1;
            Mainlabel.Text = "Analytics";
            Mainlabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelMain
            // 
            panelMain.AutoScroll = true;
            panelMain.BackColor = Color.FromArgb(245, 246, 248);
            panelMain.Controls.Add(panelTableOuter);
            panelMain.Controls.Add(panelPeakDaysOuter);
            panelMain.Controls.Add(panelPeakOuter);
            panelMain.Controls.Add(panelChartsRow);
            panelMain.Controls.Add(panelMetricsRow);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(220, 70);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(16);
            panelMain.Size = new Size(964, 691);
            panelMain.TabIndex = 2;
            // 
            // panelTableOuter
            // 
            panelTableOuter.BackColor = Color.White;
            panelTableOuter.BorderStyle = BorderStyle.FixedSingle;
            panelTableOuter.Controls.Add(dgvReservations);
            panelTableOuter.Controls.Add(panelSearchBar);
            panelTableOuter.Controls.Add(lblTableTitle);
            panelTableOuter.Dock = DockStyle.Top;
            panelTableOuter.Location = new Point(16, 672);
            panelTableOuter.Name = "panelTableOuter";
            panelTableOuter.Padding = new Padding(12, 10, 12, 10);
            panelTableOuter.Size = new Size(915, 340);
            panelTableOuter.TabIndex = 2;
            // 
            // dgvReservations
            // 
            dgvReservations.AllowUserToAddRows = false;
            dgvReservations.AllowUserToDeleteRows = false;
            dgvReservations.AllowUserToResizeRows = false;
            dgvReservations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservations.BackgroundColor = Color.White;
            dgvReservations.BorderStyle = BorderStyle.None;
            dgvReservations.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvReservations.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 246, 248);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(80, 80, 80);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvReservations.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvReservations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 8.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(248, 242, 242);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvReservations.DefaultCellStyle = dataGridViewCellStyle2;
            dgvReservations.Dock = DockStyle.Fill;
            dgvReservations.EnableHeadersVisualStyles = false;
            dgvReservations.GridColor = Color.FromArgb(230, 230, 230);
            dgvReservations.Location = new Point(12, 61);
            dgvReservations.MultiSelect = false;
            dgvReservations.Name = "dgvReservations";
            dgvReservations.ReadOnly = true;
            dgvReservations.RowHeadersVisible = false;
            dgvReservations.RowTemplate.Height = 28;
            dgvReservations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservations.Size = new Size(889, 267);
            dgvReservations.TabIndex = 1;
            // 
            // panelSearchBar
            // 
            panelSearchBar.BackColor = Color.FromArgb(248, 248, 248);
            panelSearchBar.Controls.Add(lblResultCount);
            panelSearchBar.Controls.Add(btnClearSearch);
            panelSearchBar.Controls.Add(txtSearch);
            panelSearchBar.Dock = DockStyle.Top;
            panelSearchBar.Location = new Point(12, 25);
            panelSearchBar.Name = "panelSearchBar";
            panelSearchBar.Padding = new Padding(0, 4, 0, 4);
            panelSearchBar.Size = new Size(889, 36);
            panelSearchBar.TabIndex = 1;
            // 
            // lblResultCount
            // 
            lblResultCount.AutoSize = true;
            lblResultCount.Font = new Font("Segoe UI", 8F);
            lblResultCount.ForeColor = Color.DimGray;
            lblResultCount.Location = new Point(628, 10);
            lblResultCount.Name = "lblResultCount";
            lblResultCount.Size = new Size(0, 13);
            lblResultCount.TabIndex = 2;
            // 
            // btnClearSearch
            // 
            btnClearSearch.BackColor = Color.FromArgb(200, 200, 200);
            btnClearSearch.FlatAppearance.BorderSize = 0;
            btnClearSearch.FlatStyle = FlatStyle.Flat;
            btnClearSearch.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnClearSearch.ForeColor = Color.FromArgb(50, 50, 50);
            btnClearSearch.Location = new Point(566, 6);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(56, 24);
            btnClearSearch.TabIndex = 1;
            btnClearSearch.Text = "Clear";
            btnClearSearch.UseVisualStyleBackColor = false;
            btnClearSearch.Click += btnClearSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(0, 6);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by user, spot, vehicle, date or status…";
            txtSearch.Size = new Size(560, 24);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblTableTitle
            // 
            lblTableTitle.AutoSize = true;
            lblTableTitle.Dock = DockStyle.Top;
            lblTableTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTableTitle.ForeColor = Color.FromArgb(90, 90, 90);
            lblTableTitle.Location = new Point(12, 10);
            lblTableTitle.Name = "lblTableTitle";
            lblTableTitle.Size = new Size(119, 15);
            lblTableTitle.TabIndex = 0;
            lblTableTitle.Text = "Recent reservations";
            // 
            // panelPeakDaysOuter
            // 
            panelPeakDaysOuter.BackColor = Color.White;
            panelPeakDaysOuter.BorderStyle = BorderStyle.FixedSingle;
            panelPeakDaysOuter.Controls.Add(panelPeakDays);
            panelPeakDaysOuter.Controls.Add(lblPeakDaysTitle);
            panelPeakDaysOuter.Dock = DockStyle.Top;
            panelPeakDaysOuter.Location = new Point(16, 522);
            panelPeakDaysOuter.Name = "panelPeakDaysOuter";
            panelPeakDaysOuter.Padding = new Padding(12, 10, 12, 10);
            panelPeakDaysOuter.Size = new Size(915, 150);
            panelPeakDaysOuter.TabIndex = 4;
            // 
            // panelPeakDays
            // 
            panelPeakDays.Dock = DockStyle.Fill;
            panelPeakDays.Location = new Point(12, 25);
            panelPeakDays.Name = "panelPeakDays";
            panelPeakDays.Size = new Size(889, 113);
            panelPeakDays.TabIndex = 1;
            // 
            // lblPeakDaysTitle
            // 
            lblPeakDaysTitle.AutoSize = true;
            lblPeakDaysTitle.Dock = DockStyle.Top;
            lblPeakDaysTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPeakDaysTitle.ForeColor = Color.FromArgb(90, 90, 90);
            lblPeakDaysTitle.Location = new Point(12, 10);
            lblPeakDaysTitle.Name = "lblPeakDaysTitle";
            lblPeakDaysTitle.Size = new Size(132, 15);
            lblPeakDaysTitle.TabIndex = 0;
            lblPeakDaysTitle.Text = "Peak days of the week";
            // 
            // panelPeakOuter
            // 
            panelPeakOuter.BackColor = Color.White;
            panelPeakOuter.BorderStyle = BorderStyle.FixedSingle;
            panelPeakOuter.Controls.Add(panelPeakHours);
            panelPeakOuter.Controls.Add(lblPeakHoursTitle);
            panelPeakOuter.Dock = DockStyle.Top;
            panelPeakOuter.Location = new Point(16, 322);
            panelPeakOuter.Name = "panelPeakOuter";
            panelPeakOuter.Padding = new Padding(12, 10, 12, 10);
            panelPeakOuter.Size = new Size(915, 200);
            panelPeakOuter.TabIndex = 3;
            // 
            // panelPeakHours
            // 
            panelPeakHours.AutoScroll = true;
            panelPeakHours.Dock = DockStyle.Fill;
            panelPeakHours.Location = new Point(12, 25);
            panelPeakHours.Name = "panelPeakHours";
            panelPeakHours.Size = new Size(889, 163);
            panelPeakHours.TabIndex = 1;
            // 
            // lblPeakHoursTitle
            // 
            lblPeakHoursTitle.AutoSize = true;
            lblPeakHoursTitle.Dock = DockStyle.Top;
            lblPeakHoursTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPeakHoursTitle.ForeColor = Color.FromArgb(90, 90, 90);
            lblPeakHoursTitle.Location = new Point(12, 10);
            lblPeakHoursTitle.Name = "lblPeakHoursTitle";
            lblPeakHoursTitle.Size = new Size(217, 15);
            lblPeakHoursTitle.TabIndex = 0;
            lblPeakHoursTitle.Text = "Peak hours (by reservation start time)";
            // 
            // panelChartsRow
            // 
            panelChartsRow.BackColor = Color.Transparent;
            panelChartsRow.Controls.Add(panelBarOuter);
            panelChartsRow.Controls.Add(panelDonutOuter);
            panelChartsRow.Dock = DockStyle.Top;
            panelChartsRow.Location = new Point(16, 112);
            panelChartsRow.Name = "panelChartsRow";
            panelChartsRow.Padding = new Padding(0, 10, 0, 0);
            panelChartsRow.Size = new Size(915, 210);
            panelChartsRow.TabIndex = 1;
            // 
            // panelBarOuter
            // 
            panelBarOuter.BackColor = Color.White;
            panelBarOuter.BorderStyle = BorderStyle.FixedSingle;
            panelBarOuter.Controls.Add(panelBarChart);
            panelBarOuter.Controls.Add(lblBarTitle);
            panelBarOuter.Location = new Point(0, 10);
            panelBarOuter.Name = "panelBarOuter";
            panelBarOuter.Padding = new Padding(12, 10, 12, 10);
            panelBarOuter.Size = new Size(450, 192);
            panelBarOuter.TabIndex = 0;
            // 
            // panelBarChart
            // 
            panelBarChart.Dock = DockStyle.Fill;
            panelBarChart.Location = new Point(12, 25);
            panelBarChart.Name = "panelBarChart";
            panelBarChart.Size = new Size(424, 155);
            panelBarChart.TabIndex = 1;
            // 
            // lblBarTitle
            // 
            lblBarTitle.AutoSize = true;
            lblBarTitle.Dock = DockStyle.Top;
            lblBarTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBarTitle.ForeColor = Color.FromArgb(90, 90, 90);
            lblBarTitle.Location = new Point(12, 10);
            lblBarTitle.Name = "lblBarTitle";
            lblBarTitle.Size = new Size(158, 15);
            lblBarTitle.TabIndex = 0;
            lblBarTitle.Text = "Reservations by parking lot";
            // 
            // panelDonutOuter
            // 
            panelDonutOuter.BackColor = Color.White;
            panelDonutOuter.BorderStyle = BorderStyle.FixedSingle;
            panelDonutOuter.Controls.Add(panelDonutRow);
            panelDonutOuter.Controls.Add(lblDonutTitle);
            panelDonutOuter.Location = new Point(462, 10);
            panelDonutOuter.Name = "panelDonutOuter";
            panelDonutOuter.Padding = new Padding(12, 10, 12, 10);
            panelDonutOuter.Size = new Size(460, 192);
            panelDonutOuter.TabIndex = 1;
            // 
            // panelDonutRow
            // 
            panelDonutRow.Controls.Add(panelDonut);
            panelDonutRow.Controls.Add(panelDonutLegend);
            panelDonutRow.Dock = DockStyle.Fill;
            panelDonutRow.Location = new Point(12, 25);
            panelDonutRow.Name = "panelDonutRow";
            panelDonutRow.Size = new Size(434, 155);
            panelDonutRow.TabIndex = 1;
            // 
            // panelDonut
            // 
            panelDonut.BackColor = Color.White;
            panelDonut.Location = new Point(0, 10);
            panelDonut.Name = "panelDonut";
            panelDonut.Size = new Size(130, 130);
            panelDonut.TabIndex = 0;
            // 
            // panelDonutLegend
            // 
            panelDonutLegend.Location = new Point(140, 10);
            panelDonutLegend.Name = "panelDonutLegend";
            panelDonutLegend.Size = new Size(280, 130);
            panelDonutLegend.TabIndex = 1;
            // 
            // lblDonutTitle
            // 
            lblDonutTitle.AutoSize = true;
            lblDonutTitle.Dock = DockStyle.Top;
            lblDonutTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDonutTitle.ForeColor = Color.FromArgb(90, 90, 90);
            lblDonutTitle.Location = new Point(12, 10);
            lblDonutTitle.Name = "lblDonutTitle";
            lblDonutTitle.Size = new Size(133, 15);
            lblDonutTitle.TabIndex = 0;
            lblDonutTitle.Text = "Vehicle types reserved";
            // 
            // panelMetricsRow
            // 
            panelMetricsRow.BackColor = Color.Transparent;
            panelMetricsRow.Controls.Add(panelMetric1);
            panelMetricsRow.Controls.Add(panelMetric2);
            panelMetricsRow.Controls.Add(panelMetric3);
            panelMetricsRow.Controls.Add(panelMetric4);
            panelMetricsRow.Dock = DockStyle.Top;
            panelMetricsRow.Location = new Point(16, 16);
            panelMetricsRow.Name = "panelMetricsRow";
            panelMetricsRow.Size = new Size(915, 96);
            panelMetricsRow.TabIndex = 0;
            // 
            // panelMetric1
            // 
            panelMetric1.Location = new Point(0, 0);
            panelMetric1.Name = "panelMetric1";
            panelMetric1.Size = new Size(200, 100);
            panelMetric1.TabIndex = 0;
            // 
            // panelMetric2
            // 
            panelMetric2.Location = new Point(0, 0);
            panelMetric2.Name = "panelMetric2";
            panelMetric2.Size = new Size(200, 100);
            panelMetric2.TabIndex = 1;
            // 
            // panelMetric3
            // 
            panelMetric3.Location = new Point(0, 0);
            panelMetric3.Name = "panelMetric3";
            panelMetric3.Size = new Size(200, 100);
            panelMetric3.TabIndex = 2;
            // 
            // panelMetric4
            // 
            panelMetric4.Location = new Point(0, 0);
            panelMetric4.Name = "panelMetric4";
            panelMetric4.Size = new Size(200, 100);
            panelMetric4.TabIndex = 3;
            // 
            // AnalyticsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 761);
            Controls.Add(panelMain);
            Controls.Add(panelHeader);
            Controls.Add(panelSidebar);
            Name = "AnalyticsForm";
            Text = "Analytics — Admin Only";
            Load += AnalyticsForm_Load;
            panelSidebar.ResumeLayout(false);
            panelSidebar.PerformLayout();
            panelUserChip.ResumeLayout(false);
            panelUserText.ResumeLayout(false);
            panelUserText.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelMain.ResumeLayout(false);
            panelTableOuter.ResumeLayout(false);
            panelTableOuter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservations).EndInit();
            panelSearchBar.ResumeLayout(false);
            panelSearchBar.PerformLayout();
            panelPeakDaysOuter.ResumeLayout(false);
            panelPeakDaysOuter.PerformLayout();
            panelPeakOuter.ResumeLayout(false);
            panelPeakOuter.PerformLayout();
            panelChartsRow.ResumeLayout(false);
            panelBarOuter.ResumeLayout(false);
            panelBarOuter.PerformLayout();
            panelDonutOuter.ResumeLayout(false);
            panelDonutOuter.PerformLayout();
            panelDonutRow.ResumeLayout(false);
            panelMetricsRow.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void SetupMetricCard(System.Windows.Forms.Panel card, int x, int w)
        {
            card.BackColor   = System.Drawing.Color.White;
            card.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            card.Location    = new System.Drawing.Point(x, 0);
            card.Size        = new System.Drawing.Size(w, 88);
            card.TabIndex    = 0;
        }

        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelUserChip;
        private System.Windows.Forms.Label lblUserInitials;
        private System.Windows.Forms.Panel panelUserText;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Button btnAnalytics;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label Mainlabel;
        private System.Windows.Forms.Label lblHeaderSub;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelMetricsRow;
        private System.Windows.Forms.Panel panelMetric1;
        private System.Windows.Forms.Panel panelMetric2;
        private System.Windows.Forms.Panel panelMetric3;
        private System.Windows.Forms.Panel panelMetric4;
        private System.Windows.Forms.Panel panelChartsRow;
        private System.Windows.Forms.Panel panelBarOuter;
        private System.Windows.Forms.Label lblBarTitle;
        private System.Windows.Forms.Panel panelBarChart;
        private System.Windows.Forms.Panel panelDonutOuter;
        private System.Windows.Forms.Label lblDonutTitle;
        private System.Windows.Forms.Panel panelDonutRow;
        private System.Windows.Forms.Panel panelDonut;
        private System.Windows.Forms.Panel panelDonutLegend;
        private System.Windows.Forms.Panel panelTableOuter;
        private System.Windows.Forms.Label lblTableTitle;
        private System.Windows.Forms.DataGridView dgvReservations;
        private Panel panelPeakOuter;
        private Label lblPeakHoursTitle;
        private Panel panelPeakHours;
        private Panel panelPeakDaysOuter;
        private Label lblPeakDaysTitle;
        private Panel panelPeakDays;
        private Panel panelSearchBar;
        private TextBox txtSearch;
        private Button btnClearSearch;
        private Label lblResultCount;
    }
}
