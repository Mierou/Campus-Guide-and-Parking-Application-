using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Campus_Guide_Menu
{
    public partial class AnalyticsForm : Form
    {
        private DataTable _allHistory = new DataTable();

        private DateTimePicker _dtpFrom   = null!;
        private DateTimePicker _dtpTo     = null!;
        private CheckBox       _chkAllDates = null!;
        private bool           _isRefreshing;

        public AnalyticsForm()
        {
            InitializeComponent();
        }

        private void AnalyticsForm_Load(object sender, EventArgs e)
        {
            if (Session.Role != "Admin")
            {
                MessageBox.Show("Access denied. This page is for administrators only.",
                                "Restricted", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            ClockHelper.Attach(panelHeader);
            BuildPeakHoursDateFilter();
            LoadReservationsTable();   // sets up DGV columns once
            DatabaseHelper.EnsureDemoAnalyticsHistory();
            RefreshAll();

            // Keep data fresh when the form is shown again after actions elsewhere.
            this.Activated += (_, __) => RefreshAll();
        }

        private void BuildPeakHoursDateFilter()
        {

            var toolbar = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 28,
                BackColor = Color.Transparent,
                Name      = "panelPeakHoursFilter",
            };

            // "All dates" checkbox
            _chkAllDates = new CheckBox
            {
                Text      = "All dates",
                Checked   = true,
                AutoSize  = true,
                Location  = new Point(0, 5),
                Font      = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(80, 80, 80),
            };

            // "From" label + picker
            var lblFrom = new Label
            {
                Text      = "From:",
                AutoSize  = true,
                Location  = new Point(80, 7),
                Font      = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(80, 80, 80),
            };

            _dtpFrom = new DateTimePicker
            {
                Format   = DateTimePickerFormat.Short,
                Value    = DateTime.Today.AddMonths(-1),
                Location = new Point(118, 4),
                Width    = 100,
                Font     = new Font("Segoe UI", 8.5f),
                Enabled  = false,
            };

            // "To" label + picker
            var lblTo = new Label
            {
                Text      = "To:",
                AutoSize  = true,
                Location  = new Point(226, 7),
                Font      = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(80, 80, 80),
            };

            _dtpTo = new DateTimePicker
            {
                Format   = DateTimePickerFormat.Short,
                Value    = DateTime.Today,
                Location = new Point(250, 4),
                Width    = 100,
                Font     = new Font("Segoe UI", 8.5f),
                Enabled  = false,
            };

            toolbar.Controls.AddRange(new Control[] { _chkAllDates, lblFrom, _dtpFrom, lblTo, _dtpTo });

            _chkAllDates.CheckedChanged += (s, e) =>
            {
                bool all = _chkAllDates.Checked;
                _dtpFrom.Enabled = !all;
                _dtpTo.Enabled   = !all;
                LoadPeakHoursChart();
            };

            // Refresh chart when either date changes
            _dtpFrom.ValueChanged += (s, e) => LoadPeakHoursChart();
            _dtpTo.ValueChanged   += (s, e) => LoadPeakHoursChart();

            panelPeakOuter.Controls.Add(toolbar);

            panelPeakHours.BringToFront();   
            toolbar.BringToFront();          
            lblPeakHoursTitle.BringToFront();

            panelPeakOuter.Height += toolbar.Height;
        }

        // ── Refresh everything ────────────────────────────────────────────────
        private void RefreshAll()
        {
            if (_isRefreshing) return;
            _isRefreshing = true;
            try
            {
                _allHistory = DatabaseHelper.GetReservationHistory();
                LoadMetrics();
                LoadBarChart();
                LoadDonutChart();
                LoadPeakHoursChart();
                LoadPeakDaysChart();
                ApplyTableFilter(txtSearch.Text.Trim());
                lblTableTitle.Text = "Recent occupied spaces";
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private IEnumerable<DataRow> GetOccupiedHistoryRows()
        {
            return _allHistory.Rows.Cast<DataRow>()
                .Where(r => string.Equals(r["Status"]?.ToString()?.Trim(), "Occupied", StringComparison.OrdinalIgnoreCase));
        }

        //  METRIC CARDS
        private void LoadMetrics()
        {
            try
            {
                var users      = DatabaseHelper.GetAllUsers();
                int totalUsers = users.Rows.Count;

                int available = 0, occupied = 0, reserved = 0, totalSpots = 0;
                var lots = DatabaseHelper.GetAllLots();
                foreach (DataRow lot in lots.Rows)
                {
                    int lotId = Convert.ToInt32(lot["LotID"]);
                    foreach (DataRow spot in DatabaseHelper.GetSpotsByLot(lotId).Rows)
                    {
                        totalSpots++;
                        string status = spot["Status"].ToString();
                        if (string.Equals(status, "Available", StringComparison.OrdinalIgnoreCase)) available++;
                        else if (string.Equals(status, "Occupied", StringComparison.OrdinalIgnoreCase)) occupied++;
                        else if (string.Equals(status, "Reserved", StringComparison.OrdinalIgnoreCase)) reserved++;
                    }
                }
                int occupancyPct = totalSpots > 0 ? (int)((double)occupied / totalSpots * 100) : 0;

                SetMetricCard(panelMetric1, "Currently Occupied Spots", occupied.ToString(), $"of {totalSpots} total spots", null);
                SetMetricCard(panelMetric2, "Registered Users",   totalUsers.ToString(), $"{totalUsers} accounts", null);
                SetMetricCard(panelMetric3, "Avg Occupancy",      $"{occupancyPct}%", occupancyPct > 70 ? "High usage" : "Normal usage", occupancyPct <= 70);
                SetMetricCard(panelMetric4, "Available Spots",    available.ToString(), $"{reserved} reserved across {lots.Rows.Count} lots", null);
            }
            catch
            {
                SetMetricCard(panelMetric1, "Currently Occupied Spots", "—", "DB not connected", null);
                SetMetricCard(panelMetric2, "Registered Users",   "—", "DB not connected", null);
                SetMetricCard(panelMetric3, "Avg Occupancy",      "—", "DB not connected", null);
                SetMetricCard(panelMetric4, "Available Spots",    "—", "DB not connected", null);
            }
        }

        private static void SetMetricCard(Panel card, string label, string value, string sub, bool? subPositive)
        {
            card.Controls.Clear();

            card.Controls.Add(new Label
            {
                Text = label, AutoSize = false, Size = new Size(card.Width - 20, 18),
                Location = new Point(10, 10), Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(100, 100, 100)
            });
            card.Controls.Add(new Label
            {
                Text = value, AutoSize = false, Size = new Size(card.Width - 20, 32),
                Location = new Point(10, 30), Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 30)
            });
            card.Controls.Add(new Label
            {
                Text = sub, AutoSize = false, Size = new Size(card.Width - 20, 16),
                Location = new Point(10, 64), Font = new Font("Segoe UI", 8f),
                ForeColor = subPositive == null
                    ? Color.FromArgb(120, 120, 120)
                    : subPositive.Value ? Color.FromArgb(25, 135, 84) : Color.FromArgb(185, 28, 28)
            });
        }

        //  BAR CHART — Reservations by lot
        private void LoadBarChart()
        {
            var counts = new Dictionary<string, int>();
            foreach (DataRow r in GetOccupiedHistoryRows())
            {
                string lot = r["LotName"].ToString();
                counts[lot] = counts.TryGetValue(lot, out int c) ? c + 1 : 1;
            }
            DrawHorizontalBars(panelBarChart, counts);
        }

        //  DONUT CHART — Vehicle types
        private void LoadDonutChart()
        {
            var counts = new Dictionary<string, int>();
            foreach (DataRow r in GetOccupiedHistoryRows())
            {
                string vt = r["VehicleType"].ToString();
                if (string.IsNullOrWhiteSpace(vt)) vt = "Unknown";
                counts[vt] = counts.TryGetValue(vt, out int c) ? c + 1 : 1;
            }

            panelDonut.Tag = counts;
            panelDonut.Paint -= DonutPanel_Paint;
            panelDonut.Paint += DonutPanel_Paint;
            panelDonut.Invalidate();

            panelDonutLegend.Controls.Clear();
            Color[] palette = { Color.Maroon, Color.FromArgb(192,57,43), Color.FromArgb(232,168,124), Color.FromArgb(180,180,180) };
            int total = counts.Values.Sum(), pi = 0, ly = 0;
            foreach (var kv in counts)
            {
                int pct = total > 0 ? (int)Math.Round((double)kv.Value / total * 100) : 0;
                Color col = pi < palette.Length ? palette[pi] : Color.Gray;
                panelDonutLegend.Controls.Add(new Panel { Size = new Size(10, 10), Location = new Point(0, ly + 3), BackColor = col });
                panelDonutLegend.Controls.Add(new Label { Text = $"{kv.Key}  {pct}%", AutoSize = true, Location = new Point(16, ly), Font = new Font("Segoe UI", 8.5f), ForeColor = Color.FromArgb(70, 70, 70) });
                ly += 22; pi++;
            }
        }

        private void DonutPanel_Paint(object sender, PaintEventArgs e)
        {
            // Don't paint if the form is disposing — GDI+ calls into COM during teardown
            // can hit already-freed native handles and cause AccessViolationException.
            if (IsDisposed || Disposing) return;
            if (panelDonut.Tag is not Dictionary<string, int> counts) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int total = counts.Values.Sum();
            if (total == 0) return;

            Color[] palette = { Color.Maroon, Color.FromArgb(192,57,43), Color.FromArgb(232,168,124), Color.FromArgb(180,180,180) };
            int sz = Math.Min(panelDonut.Width, panelDonut.Height) - 8;
            int ox = (panelDonut.Width - sz) / 2, oy = (panelDonut.Height - sz) / 2;
            int thick = sz / 4, inner = sz - thick * 2;
            float angle = -90f; int pi = 0;

            foreach (var kv in counts)
            {
                float sweep = (float)kv.Value / total * 360f;
                using var brush = new SolidBrush(pi < palette.Length ? palette[pi] : Color.Gray);
                using var path  = new GraphicsPath();
                path.AddPie(ox, oy, sz, sz, angle, sweep);
                path.AddEllipse(ox + thick, oy + thick, inner, inner);
                using var region = new Region(path);
                g.FillRegion(brush, region);
                angle += sweep; pi++;
            }
            using (var holeBrush = new SolidBrush(panelDonut.BackColor))
                g.FillEllipse(holeBrush, ox + thick, oy + thick, inner, inner);
            string ct = total.ToString();
            using var font = new Font("Segoe UI", 12f, FontStyle.Bold);
            SizeF ts = g.MeasureString(ct, font);
            g.DrawString(ct, font, Brushes.DimGray, panelDonut.Width / 2f - ts.Width / 2, panelDonut.Height / 2f - ts.Height / 2);
        }

        //  PEAK HOURS — VERTICAL BAR CHART
        private void LoadPeakHoursChart()
        {
            var hourCounts = new Dictionary<int, int>();
            for (int h = 0; h < 24; h++) hourCounts[h] = 0;

            // Determine the active date filter (null means "all dates")
            DateTime? filterFrom = null;
            DateTime? filterTo   = null;
            if (_chkAllDates != null && !_chkAllDates.Checked)
            {
                filterFrom = _dtpFrom.Value.Date;
                filterTo   = _dtpTo.Value.Date;
                // Swap if user picked them backwards
                if (filterFrom > filterTo)
                    (filterFrom, filterTo) = (filterTo, filterFrom);
            }

            // Update chart title to reflect current filter
            if (filterFrom.HasValue && filterTo.HasValue)
            {
                string fmt = "MMM d, yyyy";
                lblPeakHoursTitle.Text = filterFrom.Value == filterTo.Value
                    ? $"Peak hours — {filterFrom.Value.ToString(fmt)}"
                    : $"Peak hours — {filterFrom.Value.ToString(fmt)} to {filterTo.Value.ToString(fmt)}";
            }
            else
            {
                lblPeakHoursTitle.Text = "Peak hours (by occupied start time)";
            }

            foreach (DataRow r in GetOccupiedHistoryRows())
            {
                // Apply date filter on ReservationDate
                if (filterFrom.HasValue || filterTo.HasValue)
                {
                    string dateStr = r["ReservationDate"].ToString().Trim();
                    if (!DateTime.TryParse(dateStr, out DateTime resDate))
                        continue;
                    resDate = resDate.Date;
                    if (filterFrom.HasValue && resDate < filterFrom.Value) continue;
                    if (filterTo.HasValue   && resDate > filterTo.Value)   continue;
                }

                string timeStart = r["TimeStart"].ToString().Trim();
                if (DateTime.TryParse(timeStart, out DateTime dt))
                    hourCounts[dt.Hour]++;
            }

            // 6 am – 8 pm range
            var display = new Dictionary<string, int>();
            for (int h = 6; h <= 20; h++)
            {
                string label = h == 0   ? "12am"
                             : h < 12  ? $"{h}am"
                             : h == 12 ? "12pm"
                             : $"{h - 12}pm";
                display[label] = hourCounts[h];
            }

            DrawVerticalBars(panelPeakHours, display, Color.FromArgb(70, 130, 180));
        }

        //  PEAK DAYS — VERTICAL BAR CHART
        private void LoadPeakDaysChart()
        {
            var dayCounts = new Dictionary<string, int>
            {
                ["Mon"] = 0, ["Tue"] = 0, ["Wed"] = 0, ["Thu"] = 0,
                ["Fri"] = 0, ["Sat"] = 0, ["Sun"] = 0
            };

            foreach (DataRow r in GetOccupiedHistoryRows())
            {
                string dateStr = r["ReservationDate"].ToString().Trim();
                if (DateTime.TryParse(dateStr, out DateTime dt))
                {
                    string day = dt.DayOfWeek switch
                    {
                        DayOfWeek.Monday    => "Mon",
                        DayOfWeek.Tuesday   => "Tue",
                        DayOfWeek.Wednesday => "Wed",
                        DayOfWeek.Thursday  => "Thu",
                        DayOfWeek.Friday    => "Fri",
                        DayOfWeek.Saturday  => "Sat",
                        _                   => "Sun"
                    };
                    dayCounts[day]++;
                }
            }

            DrawVerticalBars(panelPeakDays, dayCounts, Color.FromArgb(108, 52, 131));
        }

        private static void DrawVerticalBars(Panel target,
                                             Dictionary<string, int> data,
                                             Color barColor)
        {
            target.Controls.Clear();

            // Use a single owner-drawn PictureBox that fills the panel so
            // everything stays sharp when the panel resizes.
            var pb = new PictureBox
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.Transparent,
            };

            pb.Paint += (s, e) =>
            {
                if (pb.IsDisposed || !(pb.Parent?.Visible ?? false)) return;
                var g   = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                int count = data.Count;
                if (count == 0) return;

                int max = data.Values.Max();
                if (max == 0) max = 1;

                int w = pb.Width;
                int h = pb.Height;

                // Layout constants
                const int labelH   = 18;   // height reserved for x-axis labels
                const int countH   = 16;   // height reserved for count text above bar
                const int padLeft  = 6;
                const int padRight = 6;
                const int barGap   = 4;    // gap between bars

                int availW  = w - padLeft - padRight;
                int colW    = availW / count;
                int barW    = Math.Max(colW - barGap, 4);
                int chartH  = h - labelH - countH - 4;  // usable vertical space for bars

                using var fillBrush  = new SolidBrush(barColor);
                using var bgBrush    = new SolidBrush(Color.FromArgb(235, 235, 235));
                using var labelFont  = new Font("Segoe UI", 7.5f);
                using var countFont  = new Font("Segoe UI", 7.5f, FontStyle.Bold);
                using var labelBrush = new SolidBrush(Color.FromArgb(80, 80, 80));

                int i = 0;
                foreach (var kv in data)
                {
                    int x        = padLeft + i * colW + (colW - barW) / 2;
                    int barH     = (int)((double)kv.Value / max * chartH);
                    int barTop   = countH + (chartH - barH);

                    // Background column (grey)
                    g.FillRectangle(bgBrush, x, countH, barW, chartH);

                    // Filled bar
                    if (barH > 0)
                        g.FillRectangle(fillBrush, x, barTop, barW, barH);

                    // Count above bar
                    if (kv.Value > 0)
                    {
                        string countStr = kv.Value.ToString();
                        SizeF  cs       = g.MeasureString(countStr, countFont);
                        float  cx       = x + barW / 2f - cs.Width / 2f;
                        float  cy       = barTop - cs.Height - 1;
                        g.DrawString(countStr, countFont, labelBrush, cx, Math.Max(cy, 0));
                    }

                    // X-axis label below chart
                    SizeF ls = g.MeasureString(kv.Key, labelFont);
                    float lx = x + barW / 2f - ls.Width / 2f;
                    float ly = countH + chartH + 2;
                    g.DrawString(kv.Key, labelFont, labelBrush, lx, ly);

                    i++;
                }

                // Baseline
                using var linePen = new Pen(Color.FromArgb(180, 180, 180));
                g.DrawLine(linePen, padLeft, countH + chartH, w - padRight, countH + chartH);
            };

            target.Controls.Add(pb);
        }

        private static void DrawHorizontalBars(Panel target, Dictionary<string, int> data,
                                               Color? barColor = null)
        {
            target.Controls.Clear();
            if (data.Count == 0) return;

            Color fill = barColor ?? Color.Maroon;
            int max    = data.Values.Max();
            if (max == 0) max = 1;

            int y = 4;
            foreach (var kv in data)
            {
                int barW  = target.Width - 118;
                int filled = (int)((double)kv.Value / max * barW);

                var row = new Panel { Size = new Size(target.Width - 10, 26), Location = new Point(0, y), BackColor = Color.Transparent };

                var lbl = new Label
                {
                    Text = kv.Key, Size = new Size(80, 20), Location = new Point(0, 3),
                    Font = new Font("Segoe UI", 8f), ForeColor = Color.FromArgb(80, 80, 80),
                    TextAlign = ContentAlignment.MiddleRight
                };
                var bg = new Panel { Size = new Size(barW, 13), Location = new Point(86, 6), BackColor = Color.FromArgb(235, 235, 235) };
                bg.Controls.Add(new Panel { Size = new Size(Math.Max(filled, 1), 13), Location = Point.Empty, BackColor = fill });

                var cnt = new Label
                {
                    Text = kv.Value.ToString(), Size = new Size(30, 20), Location = new Point(86 + barW + 4, 3),
                    Font = new Font("Segoe UI", 8f), ForeColor = Color.FromArgb(80, 80, 80)
                };

                row.Controls.Add(lbl); row.Controls.Add(bg); row.Controls.Add(cnt);
                target.Controls.Add(row);
                y += 28;
            }
        }

        //  HISTORY + SEARCH
        private void LoadReservationsTable()
        {
            // Columns set up once
            if (dgvReservations.Columns.Count == 0)
            {
                dgvReservations.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "User",    Name = "colUser",    MinimumWidth = 120 });
                dgvReservations.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Spot",    Name = "colSpot",    Width = 130 });
                dgvReservations.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Vehicle", Name = "colVehicle", Width = 100 });
                dgvReservations.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Date",    Name = "colDate",    Width = 100 });
                dgvReservations.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Status",  Name = "colStatus",  Width = 90  });
                dgvReservations.Columns["colUser"].AutoSizeMode   = DataGridViewAutoSizeColumnMode.Fill;
                dgvReservations.Columns["colStatus"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            }
        }

        private void ApplyTableFilter(string query)
        {
            dgvReservations.Rows.Clear();
            string q = query.ToLower().Trim();
            int shown = 0;

            foreach (DataRow r in _allHistory.Rows)
            {
                if (shown >= 200) break;

                string user    = r["FullName"].ToString();
                string spot    = $"{r["SpotCode"]} · {r["LotName"]}";
                string vehicle = r["VehicleType"].ToString();
                string date    = r["ReservationDate"].ToString();
                string status  = r["Status"].ToString();
                if (!string.Equals(status, "Occupied", StringComparison.OrdinalIgnoreCase))
                    continue;

                // Filter: match any column
                if (!string.IsNullOrEmpty(q) &&
                    !user.ToLower().Contains(q)    &&
                    !spot.ToLower().Contains(q)    &&
                    !vehicle.ToLower().Contains(q) &&
                    !date.ToLower().Contains(q)    &&
                    !status.ToLower().Contains(q))
                    continue;

                int idx = dgvReservations.Rows.Add(user, spot, vehicle, date, status);
                ColourStatusCell(dgvReservations.Rows[idx], status);
                shown++;
            }

            lblResultCount.Text = $"{shown} result{(shown == 1 ? "" : "s")}";
        }

        private static void ColourStatusCell(DataGridViewRow row, string status)
        {
            row.Cells["colStatus"].Style.ForeColor = status switch
            {
                "Reserved"  => Color.FromArgb(133, 100, 4),
                "Occupied"  => Color.FromArgb(114, 28, 36),
                "Cancelled" => Color.FromArgb(100, 100, 100),
                _           => Color.FromArgb(21, 87, 36),
            };
            row.Cells["colStatus"].Style.BackColor = status switch
            {
                "Reserved"  => Color.FromArgb(255, 243, 205),
                "Occupied"  => Color.FromArgb(248, 215, 218),
                "Cancelled" => Color.FromArgb(230, 230, 230),
                _           => Color.FromArgb(212, 237, 218),
            };
        }

        // ── Search event ──────────────────────────────────────────────────────
        private void txtSearch_TextChanged(object sender, EventArgs e)
            => ApplyTableFilter(txtSearch.Text.Trim());

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            txtSearch.Focus();
        }

        // ── Sidebar / toolbar ─────────────────────────────────────────────────
        private void btnBack_Click(object sender, EventArgs e) => this.Close();

        private void btnRefresh_Click(object sender, EventArgs e) => RefreshAll();

        private void btn_MouseEnter(object sender, EventArgs e)
            => ((Button)sender).BackColor = Color.FromArgb(255, 215, 0);

        private void btn_MouseLeave(object sender, EventArgs e)
            => ((Button)sender).BackColor = Color.Transparent;

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            panelDonut.Paint -= DonutPanel_Paint;
            panelDonut.Tag    = null;
            base.OnFormClosing(e);
        }
    }
}
