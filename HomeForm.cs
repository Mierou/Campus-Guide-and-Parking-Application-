using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Campus_Guide_Menu
{
    public partial class HomeForm : Form
    {
        // ── Location catalogue ────────────────────────────────────────────────
        private class LocationInfo
        {
            public string   Name;
            public double   Lat, Lng;
            public string   Departments;
            public string   Hours;
            public string   ImageFile;
            public bool     IsOpen;
            public GMarkerGoogleType MarkerType;
        }

        private readonly List<LocationInfo> _locations = new()
        {
            new LocationInfo { Name="RTL Building",        Lat=10.29474, Lng=123.88059, Departments="Computer Science, Information Technology",     Hours="8:00 AM – 5:00 PM",  ImageFile="rtl.png",        IsOpen=true,  MarkerType=GMarkerGoogleType.blue_dot    },
            new LocationInfo { Name="GLE Building",        Lat=10.29526, Lng=123.88125, Departments="Computer Engineering, Electronics Engineering", Hours="8:00 AM – 5:00 PM",  ImageFile="gle.jpg",        IsOpen=true,  MarkerType=GMarkerGoogleType.red_dot     },
            new LocationInfo { Name="Acad Building",       Lat=10.29576, Lng=123.88109, Departments="Civil Engineering, Mechanical Engineering",     Hours="8:00 AM – 5:00 PM",  ImageFile="acad.png",       IsOpen=true,  MarkerType=GMarkerGoogleType.green_dot   },
            new LocationInfo { Name="SAL Building",        Lat=10.29563, Lng=123.87980, Departments="Architecture, Fine Arts",                       Hours="8:00 AM – 5:00 PM",  ImageFile="sal.jpg",        IsOpen=false, MarkerType=GMarkerGoogleType.yellow_dot  },
            new LocationInfo { Name="NGE Building",        Lat=10.29436, Lng=123.88107, Departments="Geodetic Engineering, Environmental Engineering",Hours="8:00 AM – 5:00 PM",  ImageFile="nge.jpg",        IsOpen=true,  MarkerType=GMarkerGoogleType.purple_dot  },
            new LocationInfo { Name="ALLIED Building",     Lat=10.29449, Lng=123.87991, Departments="Allied Health Sciences, Nursing",                Hours="8:00 AM – 5:00 PM",  ImageFile="allied.jpg",     IsOpen=true,  MarkerType=GMarkerGoogleType.orange_dot  },
            new LocationInfo { Name="GLEC Building",       Lat=10.29546, Lng=123.88021, Departments="Graduate School, Law School",                   Hours="8:00 AM – 5:00 PM",  ImageFile="glec.jpg",       IsOpen=false, MarkerType=GMarkerGoogleType.blue_dot    },
            new LocationInfo { Name="Elementary Building", Lat=10.29646, Lng=123.88039, Departments="Elementary Education",                           Hours="7:00 AM – 5:00 PM",  ImageFile="elementary.jpg", IsOpen=true,  MarkerType=GMarkerGoogleType.blue_dot    },
            new LocationInfo { Name="College Library",     Lat=10.29524, Lng=123.88083, Departments="",                                               Hours="8:00 AM – 10:00 PM", ImageFile="library.jpg",    IsOpen=true,  MarkerType=GMarkerGoogleType.yellow_dot  },
            new LocationInfo { Name="GYM",                 Lat=10.29628, Lng=123.87951, Departments="",                                               Hours="5:00 AM – 11:00 PM", ImageFile="gym.jpg",        IsOpen=true,  MarkerType=GMarkerGoogleType.orange_dot  },
            new LocationInfo { Name="Covered Court",       Lat=10.29605, Lng=123.88019, Departments="",                                               Hours="6:00 AM – 10:00 PM", ImageFile="coveredcourt.jpg",IsOpen=true, MarkerType=GMarkerGoogleType.purple_dot  },
            new LocationInfo { Name="Canteen",             Lat=10.29608, Lng=123.88052, Departments="",                                               Hours="7:00 AM – 7:00 PM",  ImageFile="canteen.png",    IsOpen=true,  MarkerType=GMarkerGoogleType.orange_dot  },
            new LocationInfo { Name="Espacio",             Lat=10.29563, Lng=123.88070, Departments="",                                               Hours="7:30 AM – 9:00 PM",  ImageFile="espacio.png",    IsOpen=true,  MarkerType=GMarkerGoogleType.red_dot     },
        };

        private GMapOverlay _markersOverlay;

        // ── Init ─────────────────────────────────────────────────────────────
        public HomeForm()
        {
            InitializeComponent();
        }

        private void HomeForm_Load(object sender, EventArgs e)
        {
            PopulateUserChip();
            ClockHelper.Attach(panelHeader);
            InitMap();
            SetEmptyDetailState();

            // Show Analytics button only to admins
            btnAnalytics.Visible = Session.Role == "Admin";
        }

        // ── User chip ────────────────────────────────────────────────────────
        private void PopulateUserChip()
        {
            string full = Session.FullName.Length > 0 ? Session.FullName : "Guest";
            string role = Session.Role.Length > 0    ? Session.Role     : "User";

            // Initials (up to 2 chars)
            string[] parts   = full.Split(' ');
            string initials  = parts.Length >= 2
                ? $"{parts[0][0]}{parts[^1][0]}"
                : full.Substring(0, Math.Min(2, full.Length));

            lblUserInitials.Text = initials.ToUpper();
            lblUserName.Text     = full;
            lblUserRole.Text     = role;
        }

        // ── Map ──────────────────────────────────────────────────────────────
        private void InitMap()
        {
            gMapControl1.MapProvider        = GMapProviders.GoogleSatelliteMap;
            GMaps.Instance.Mode             = AccessMode.ServerAndCache;
            gMapControl1.CacheLocation      = "MapCache";
            gMapControl1.Position           = new PointLatLng(10.2945, 123.8811);
            gMapControl1.BoundsOfMap        = new RectLatLng(10.2970, 123.8780, 0.01, 0.01);
            gMapControl1.MinZoom            = 17;
            gMapControl1.MaxZoom            = 20;
            gMapControl1.Zoom               = 19;
            gMapControl1.DragButton         = MouseButtons.Left;
            gMapControl1.ShowCenter         = false;
            gMapControl1.CanDragMap         = true;
            gMapControl1.MouseWheelZoomType = MouseWheelZoomType.MousePositionAndCenter;

            _markersOverlay = new GMapOverlay("markers");
            gMapControl1.Overlays.Add(_markersOverlay);
            gMapControl1.OnMarkerClick += GmapControl1_OnMarkerClick;

            foreach (var loc in _locations)
            {
                var m = new GMarkerGoogle(new PointLatLng(loc.Lat, loc.Lng), loc.MarkerType);
                m.Tag         = loc.Name;
                m.ToolTipText = loc.Name;
                m.ToolTipMode = MarkerTooltipMode.OnMouseOver;
                _markersOverlay.Markers.Add(m);
            }
        }

        private void GmapControl1_OnMarkerClick(GMapMarker item, MouseEventArgs e)
        {
            if (item?.Tag == null) return;
            string name = item.Tag.ToString();
            var loc = _locations.Find(l => l.Name == name);
            if (loc != null)
            {
                gMapControl1.Position = item.Position;
                gMapControl1.Zoom     = 19;
                ShowDetail(loc);
            }
        }

        // ── Detail panel ─────────────────────────────────────────────────────
        private void ShowDetail(LocationInfo loc)
        {
            lblInfoTitle.Text = "Location Details";

            // Photo
            string imgPath = Path.Combine(Application.StartupPath, "Images", loc.ImageFile);
            if (File.Exists(imgPath))
                picBuilding.Image = Image.FromFile(imgPath);
            else
                picBuilding.Image = null;

            // Name + status badge
            lblBuildingName.Text     = loc.Name;
            lblStatusBadge.Text      = loc.IsOpen ? "● Open" : "● Closed";
            lblStatusBadge.ForeColor = loc.IsOpen ? Color.FromArgb(21, 87, 36)  : Color.FromArgb(114, 28, 36);
            lblStatusBadge.BackColor = loc.IsOpen ? Color.FromArgb(212,237,218) : Color.FromArgb(248,215,218);

            // Hours
            lblHours.Text = "Hours:  " + loc.Hours;

            // Department tags
            panelDeptTags.Controls.Clear();
            if (!string.IsNullOrWhiteSpace(loc.Departments))
            {
                int px = 0, py = 0;
                foreach (string dept in loc.Departments.Split(','))
                {
                    string d = dept.Trim();
                    var tag = new Label
                    {
                        Text      = d,
                        AutoSize  = true,
                        Padding   = new Padding(5, 2, 5, 2),
                        Font      = new Font("Segoe UI", 7.5f),
                        BackColor = Color.FromArgb(240, 240, 240),
                        ForeColor = Color.FromArgb(60, 60, 60),
                        Location  = new Point(px, py),
                    };
                    panelDeptTags.Controls.Add(tag);
                    int tw = TextRenderer.MeasureText(d, tag.Font).Width + 14;
                    px += tw;
                    if (px > panelDeptTags.Width - 40) { px = 0; py += 24; }
                }
                lblDeptHeader.Visible   = true;
                panelDeptTags.Visible   = true;
            }
            else
            {
                lblDeptHeader.Visible = false;
                panelDeptTags.Visible = false;
            }

            btnGetDirections.Tag     = loc;
            btnGetDirections.Visible = true;
        }

        private void SetEmptyDetailState()
        {
            picBuilding.Image        = null;
            lblBuildingName.Text     = "-";
            lblStatusBadge.Text      = "";
            lblStatusBadge.BackColor = Color.Transparent;
            lblHours.Text            = "Hours:";
            lblDeptHeader.Visible    = false;
            panelDeptTags.Controls.Clear();
            panelDeptTags.Visible    = false;
            lblInfoTitle.Text        = "Selected Location";
            btnGetDirections.Visible = false;
        }

        private void btnGetDirections_Click(object sender, EventArgs e)
        {
            if (btnGetDirections.Tag is LocationInfo loc)
            {
                var rf = new RoutesForm(loc.Name);
                rf.Show();
            }
        }

        // ── Nav buttons ──────────────────────────────────────────────────────
        private void btnBuildings_Click(object sender, EventArgs e)  => new BuildingsForm().Show();
        private void btnFacilities_Click(object sender, EventArgs e) => new FacilitiesForm().Show();
        private void btnRoutes_Click(object sender, EventArgs e)     => new RoutesForm().Show();
        private void btnParking_Click(object sender, EventArgs e)    => new ParkingForm().Show();

        private void btnAnalytics_Click(object sender, EventArgs e)
        {
            if (Session.Role != "Admin")
            {
                MessageBox.Show("This section is restricted to administrators.",
                                "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            new AnalyticsForm().Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                $"Sign out of \"{Session.FullName}\"?",
                "Sign Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            // Clear the session so no user data lingers
            Session.Clear();

            // Open the login screen and close this form
            var login = new LoginForm();
            login.Show();
            this.Close();
        }

        private void btn_MouseEnter(object sender, EventArgs e)
            => ((Button)sender).BackColor = Color.FromArgb(255, 215, 0);

        private void btn_MouseLeave(object sender, EventArgs e)
            => ((Button)sender).BackColor = Color.Transparent;
    }
}
