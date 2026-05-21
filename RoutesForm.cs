using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Campus_Guide_Menu
{
    public partial class RoutesForm : Form
    {
        private GMapOverlay _routeOverlay;
        private GMapOverlay _markerOverlay;

        // Pre-seeded destination when opened from Home "Get Directions"
        private readonly string _presetDestination;

        // ── Route catalogue (extend as you add more manual paths) ─────────────
        private static readonly Dictionary<string, List<PointLatLng>> Routes = new()
        {
            ["RTL Building|GLE Building"] = new List<PointLatLng>
            {
                new(10.29484, 123.88097),
                new(10.29487, 123.88107),
                new(10.29507, 123.88101),
                new(10.29509, 123.88111),
            },
            ["GLE Building|RTL Building"] = new List<PointLatLng>
            {
                new(10.29509, 123.88111),
                new(10.29507, 123.88101),
                new(10.29487, 123.88107),
                new(10.29484, 123.88097),
            },
            ["GLE Building|College Library"] = new List<PointLatLng>
            {
                new(10.29509, 123.88111),
                new(10.29517, 123.88098),
                new(10.29528, 123.88094),
                new(10.29524, 123.88083),
            },
            ["College Library|GLE Building"] = new List<PointLatLng>
            {
                new(10.29524, 123.88083),
                new(10.29528, 123.88094),
                new(10.29517, 123.88098),
                new(10.29509, 123.88111),
            },
            ["GLE Building|Acad Building"] = new List<PointLatLng>
            {
                new(10.29530, 123.88120),
                new(10.29532, 123.88103),
                new(10.29565, 123.88110),
            },

            ["Acad Building|GLE Building"] = new List<PointLatLng>
            {
                new(10.29565, 123.88110),
                new(10.29532, 123.88103),
                new(10.29530, 123.88120),
            },

        };

        // Building name → coords (for marker placement)
        private static readonly Dictionary<string, PointLatLng> Coords = new()
        {
            ["RTL Building"]        = new PointLatLng(10.29474, 123.88059),
            ["GLE Building"]        = new PointLatLng(10.29526, 123.88125),
            ["Acad Building"]       = new PointLatLng(10.29576, 123.88109),
            ["SAL Building"]        = new PointLatLng(10.29563, 123.87980),
            ["NGE Building"]        = new PointLatLng(10.29436, 123.88107),
            ["ALLIED Building"]     = new PointLatLng(10.29449, 123.87991),
            ["GLEC Building"]       = new PointLatLng(10.29546, 123.88021),
            ["Elementary Building"] = new PointLatLng(10.29646, 123.88039),
            ["College Library"]     = new PointLatLng(10.29524, 123.88083),
            ["GYM"]                 = new PointLatLng(10.29628, 123.87951),
            ["Covered Court"]       = new PointLatLng(10.29605, 123.88019),
            ["Canteen"]             = new PointLatLng(10.29608, 123.88052),
            ["Espacio"]             = new PointLatLng(10.29563, 123.88070),
        };

        // ── Constructors ─────────────────────────────────────────────────────
        public RoutesForm() : this(null) { }

        public RoutesForm(string presetDestination)
        {
            _presetDestination = presetDestination;
            InitializeComponent();
        }

        // ── Load ─────────────────────────────────────────────────────────────
        private void RoutesForm_Load(object sender, EventArgs e)
        {
            ClockHelper.Attach(panelHeader);
            InitMap();
            PopulateDropdowns();
            SetEmptyRouteState();

            // If opened from Home "Get Directions", pre-fill the destination
            if (!string.IsNullOrEmpty(_presetDestination))
            {
                SelectComboItem(cmbEnd, _presetDestination);
                lblRouteSummaryTitle.Text = "Ready — press Get Directions";
            }
        }

        // ── Map ──────────────────────────────────────────────────────────────
        private void InitMap()
        {
            gMapControl1.MapProvider        = GMapProviders.GoogleSatelliteMap;
            GMaps.Instance.Mode             = AccessMode.ServerAndCache;
            gMapControl1.CacheLocation      = "MapCache";
            gMapControl1.Position           = new PointLatLng(10.2945, 123.8811);
            gMapControl1.MinZoom            = 17;
            gMapControl1.MaxZoom            = 20;
            gMapControl1.Zoom               = 18;
            gMapControl1.DragButton         = MouseButtons.Left;
            gMapControl1.ShowCenter         = false;
            gMapControl1.CanDragMap         = true;
            gMapControl1.MouseWheelZoomType = MouseWheelZoomType.MousePositionAndCenter;

            _routeOverlay  = new GMapOverlay("routes");
            _markerOverlay = new GMapOverlay("markers");
            gMapControl1.Overlays.Add(_routeOverlay);
            gMapControl1.Overlays.Add(_markerOverlay);
        }

        // ── Dropdowns ────────────────────────────────────────────────────────
        private void PopulateDropdowns()
        {
            foreach (string name in Coords.Keys)
            {
                cmbStart.Items.Add(name);
                cmbEnd.Items.Add(name);
            }
            if (cmbStart.Items.Count > 0) cmbStart.SelectedIndex = 0;
            if (cmbEnd.Items.Count > 1)   cmbEnd.SelectedIndex   = 1;
        }

        private static void SelectComboItem(ComboBox cmb, string value)
        {
            for (int i = 0; i < cmb.Items.Count; i++)
                if (cmb.Items[i].ToString() == value) { cmb.SelectedIndex = i; return; }
        }

        // ── Swap button ──────────────────────────────────────────────────────
        private void btnSwap_Click(object sender, EventArgs e)
        {
            string s = cmbStart.SelectedItem?.ToString();
            string d = cmbEnd.SelectedItem?.ToString();
            if (s != null) SelectComboItem(cmbEnd,   s);
            if (d != null) SelectComboItem(cmbStart, d);
        }

        // ── Get Directions ───────────────────────────────────────────────────
        private void btnGetRoute_Click(object sender, EventArgs e)
        {
            if (cmbStart.SelectedItem == null || cmbEnd.SelectedItem == null) return;

            string start = cmbStart.SelectedItem.ToString();
            string end   = cmbEnd.SelectedItem.ToString();

            if (start == end)
            {
                MessageBox.Show("Please choose different start and destination locations.",
                                "Invalid Route", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _routeOverlay.Routes.Clear();
            _markerOverlay.Markers.Clear();

            string key = $"{start}|{end}";
            if (Routes.TryGetValue(key, out var points))
            {
                // Draw route line
                var route = new GMapRoute(points, "Campus Route");
                route.Stroke = new Pen(Color.FromArgb(79, 195, 247), 4);
                _routeOverlay.Routes.Add(route);
                gMapControl1.ZoomAndCenterRoute(route);

                // Place start/end markers
                PlaceMarker(points[0],  GMarkerGoogleType.green_dot, start);
                PlaceMarker(points[^1], GMarkerGoogleType.red_dot,   end);

                // Estimate distance (rough sum of waypoint distances)
                double distM = EstimateDistanceMetres(points);
                int walkSec  = (int)(distM / 1.2);  // avg 1.2 m/s walking

                ShowRouteResult(start, end, distM, walkSec, points.Count);
            }
            else
            {
                ShowRouteNotDefined(start, end);
            }
        }

        private void PlaceMarker(PointLatLng pos, GMarkerGoogleType type, string tooltip)
        {
            var m = new GMarkerGoogle(pos, type);
            m.ToolTipText = tooltip;
            m.ToolTipMode = MarkerTooltipMode.OnMouseOver;
            _markerOverlay.Markers.Add(m);
        }

        private static double EstimateDistanceMetres(List<PointLatLng> pts)
        {
            double total = 0;
            for (int i = 1; i < pts.Count; i++)
            {
                double dLat = (pts[i].Lat - pts[i - 1].Lat) * 111320;
                double dLng = (pts[i].Lng - pts[i - 1].Lng) * 111320 * Math.Cos(pts[i].Lat * Math.PI / 180);
                total += Math.Sqrt(dLat * dLat + dLng * dLng);
            }
            return total;
        }

        // ── Route result UI ──────────────────────────────────────────────────
        private void ShowRouteResult(string start, string end, double distM, int walkSec, int waypoints)
        {
            // Stats bar
            panelRouteStats.Visible  = true;
            lblStatDist.Text         = $"~{(int)distM} m";
            lblStatTime.Text         = walkSec < 60 ? $"~{walkSec}s" : $"~{walkSec / 60} min";
            lblStatWaypoints.Text    = waypoints.ToString();

            // Step list
            panelSteps.Controls.Clear();
            var steps = BuildSteps(start, end, waypoints);
            int sy = 0;
            foreach (string step in steps)
            {
                int idx   = steps.IndexOf(step) + 1;
                var row   = new Panel { Size = new Size(panelSteps.Width, 30), Location = new Point(0, sy), BackColor = Color.FromArgb(248, 248, 248) };
                var num   = new Label  { Text = idx.ToString(), Size = new Size(22, 22), Location = new Point(2, 4), BackColor = Color.Maroon, ForeColor = Color.White, Font = new Font("Segoe UI", 8f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };
                var lbl   = new Label  { Text = step, AutoSize = false, Size = new Size(row.Width - 32, 22), Location = new Point(28, 4), Font = new Font("Segoe UI", 8.5f), ForeColor = Color.FromArgb(40, 40, 40) };
                row.Controls.Add(num);
                row.Controls.Add(lbl);
                panelSteps.Controls.Add(row);
                sy += 34;
            }
            panelSteps.Visible = true;

            // Right panel summary card
            lblRouteSummaryTitle.Text = $"{start} → {end}";
            lblRouteSummaryDist.Text  = $"Distance:   ~{(int)distM} m";
            lblRouteSummaryTime.Text  = $"Walk time: {(walkSec < 60 ? walkSec + "s" : (walkSec / 60) + " min")}";
            lblRouteSummaryType.Text  = "Pedestrian path";
            lblRouteNote.Visible      = true;
        }

        private static List<string> BuildSteps(string start, string end, int waypoints)
        {
            return new List<string>
            {
                $"Start at {start}",
                $"Head along the main campus walkway",
                $"Follow the path toward {end}",
                $"Arrive at {end}",
            };
        }

        private void ShowRouteNotDefined(string start, string end)
        {
            panelRouteStats.Visible = false;
            panelSteps.Visible      = false;

            lblRouteSummaryTitle.Text = "Route not available";
            lblRouteSummaryDist.Text  = "";
            lblRouteSummaryTime.Text  = "";
            lblRouteSummaryType.Text  = "";
            lblRouteNote.Visible      = true;
            lblRouteNote.Text         = $"No manual route is defined yet for {start} → {end}. More paths will be added soon.";

            MessageBox.Show($"No route is defined yet for:\n{start}  →  {end}\n\nAdditional campus paths will be added in a future update.",
                            "Route Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SetEmptyRouteState()
        {
            panelRouteStats.Visible      = false;
            panelSteps.Visible           = false;
            lblRouteSummaryTitle.Text    = "Select start and destination";
            lblRouteSummaryDist.Text     = "";
            lblRouteSummaryTime.Text     = "";
            lblRouteSummaryType.Text     = "";
            lblRouteNote.Visible         = false;
        }

        // ── Sidebar ──────────────────────────────────────────────────────────
        private void btnFacilities_Click(object sender, EventArgs e) => this.Close();

        private void btn_MouseEnter(object sender, EventArgs e)
            => ((Button)sender).BackColor = Color.FromArgb(255, 215, 0);

        private void btn_MouseLeave(object sender, EventArgs e)
            => ((Button)sender).BackColor = Color.Transparent;
    }
}
