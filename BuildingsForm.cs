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
    public partial class BuildingsForm : Form
    {
        private class BuildingInfo
        {
            public int      Id;
            public string   Name;
            public string   Abbr;
            public string[] Departments;
            public string   Hours;
            public string   ImageFile;
            public double   Lat, Lng;
            public Color    BadgeBg, BadgeFg;
            public string   FilterCategory;
            public bool     IsOpen;
        }

        // Hardcoded fallback list used when Buildings table doesn't exist yet
        private static readonly List<BuildingInfo> _defaults = new()
        {
            new BuildingInfo { Id=-1, Name="RTL Building",        Abbr="RTL",  Departments=new[]{"Computer Science","Information Technology"},      Hours="8:00 AM – 5:00 PM", ImageFile="rtl.png",        Lat=10.29474, Lng=123.88059, BadgeBg=Color.FromArgb(232,244,253), BadgeFg=Color.FromArgb(26,109,181),  FilterCategory="Engineering", IsOpen=true  },
            new BuildingInfo { Id=-1, Name="GLE Building",        Abbr="GLE",  Departments=new[]{"Computer Engineering","Electronics Engineering"}, Hours="8:00 AM – 5:00 PM", ImageFile="gle.jpg",        Lat=10.29526, Lng=123.88125, BadgeBg=Color.FromArgb(252,232,232), BadgeFg=Color.FromArgb(181,26,26),   FilterCategory="Engineering", IsOpen=true  },
            new BuildingInfo { Id=-1, Name="Acad Building",       Abbr="ACAD", Departments=new[]{"Allied Health","Education"},                      Hours="8:00 AM – 5:00 PM", ImageFile="acad.png",       Lat=10.29576, Lng=123.88109, BadgeBg=Color.FromArgb(232,252,232), BadgeFg=Color.FromArgb(26,122,26),   FilterCategory="Health",      IsOpen=true  },
            new BuildingInfo { Id=-1, Name="SAL Building",        Abbr="SAL",  Departments=new[]{"Social Sciences","Liberal Arts"},                 Hours="8:00 AM – 5:00 PM", ImageFile="sal.jpg",        Lat=10.29563, Lng=123.87980, BadgeBg=Color.FromArgb(253,245,232), BadgeFg=Color.FromArgb(139,105,20),  FilterCategory="Education",   IsOpen=false },
            new BuildingInfo { Id=-1, Name="NGE Building",        Abbr="NGE",  Departments=new[]{"Nursing","Graduate Education"},                   Hours="8:00 AM – 5:00 PM", ImageFile="nge.jpg",        Lat=10.29436, Lng=123.88107, BadgeBg=Color.FromArgb(240,232,253), BadgeFg=Color.FromArgb(107,26,181),  FilterCategory="Health",      IsOpen=true  },
            new BuildingInfo { Id=-1, Name="ALLIED Building",     Abbr="ALY",  Departments=new[]{"Allied Health","Education"},                      Hours="8:00 AM – 5:00 PM", ImageFile="allied.jpg",     Lat=10.29449, Lng=123.87991, BadgeBg=Color.FromArgb(232,253,245), BadgeFg=Color.FromArgb(20,122,80),   FilterCategory="Health",      IsOpen=true  },
            new BuildingInfo { Id=-1, Name="Elementary Building", Abbr="ELEM", Departments=new[]{"Elementary Education"},                           Hours="7:00 AM – 5:00 PM", ImageFile="elementary.jpg", Lat=10.29646, Lng=123.88039, BadgeBg=Color.FromArgb(253,232,245), BadgeFg=Color.FromArgb(181,26,122),  FilterCategory="Education",   IsOpen=true  },
            new BuildingInfo { Id=-1, Name="GLEC Building",       Abbr="GLEC", Departments=new[]{"Graduate Education","Continuing Education"},      Hours="8:00 AM – 5:00 PM", ImageFile="glec.jpg",       Lat=10.29546, Lng=123.88021, BadgeBg=Color.FromArgb(232,240,253), BadgeFg=Color.FromArgb(26,61,181),   FilterCategory="Education",   IsOpen=false },
        };

        private List<BuildingInfo> _buildings = new();
        private GMapOverlay        _markersOverlay;
        private string             _activeFilter = "All";
        private string             _searchText   = "";
        private Panel              _selectedCard = null;
        private BuildingInfo       _selectedBuilding = null;

        public BuildingsForm()
        {
            InitializeComponent();
        }

        private void BuildingsForm_Load(object sender, EventArgs e)
        {
            // Show admin buttons only for admin
            btnAdd.Visible    = Session.Role == "Admin";
            btnEdit.Visible   = Session.Role == "Admin";
            btnDelete.Visible = Session.Role == "Admin";

            ClockHelper.Attach(panelHeader);
            InitMap();
            LoadBuildings();
            BuildFilterChips();
            RefreshCardList();
        }

        // ── Data loading ──────────────────────────────────────────────────────
        private void LoadBuildings()
        {
            _buildings.Clear();
            _markersOverlay?.Markers.Clear();

            try
            {
                var dt = DatabaseHelper.GetAllBuildings();
                if (dt.Rows.Count > 0)
                {
                    foreach (System.Data.DataRow row in dt.Rows)
                        _buildings.Add(RowToBuilding(row));
                }
                else
                {
                    // DB table empty — seed from defaults
                    _buildings.AddRange(_defaults);
                }
            }
            catch
            {
                // Buildings table may not exist yet — use defaults
                _buildings.AddRange(_defaults);
            }

            // Add map markers
            foreach (var b in _buildings)
            {
                var m = new GMarkerGoogle(new PointLatLng(b.Lat, b.Lng), GMarkerGoogleType.blue_dot);
                m.Tag = b.Name; m.ToolTipText = b.Name; m.ToolTipMode = MarkerTooltipMode.OnMouseOver;
                _markersOverlay.Markers.Add(m);
            }
        }

        private static BuildingInfo RowToBuilding(System.Data.DataRow row)
        {
            return new BuildingInfo
            {
                Id             = Convert.ToInt32(row["BuildingID"]),
                Name           = row["Name"].ToString(),
                Abbr           = row["Abbreviation"].ToString(),
                Departments    = row["Departments"].ToString().Split(','),
                Hours          = row["Hours"].ToString(),
                ImageFile      = row["ImageFile"].ToString(),
                Lat            = Convert.ToDouble(row["Latitude"]),
                Lng            = Convert.ToDouble(row["Longitude"]),
                FilterCategory = row["FilterCategory"].ToString(),
                IsOpen         = Convert.ToInt32(row["IsOpen"]) != 0,
                BadgeBg        = Color.FromArgb(232, 244, 253),
                BadgeFg        = Color.FromArgb(26, 109, 181),
            };
        }

        // ── Map ───────────────────────────────────────────────────────────────
        private void InitMap()
        {
            gMapControl1.MapProvider        = GMapProviders.GoogleSatelliteMap;
            GMaps.Instance.Mode             = AccessMode.ServerAndCache;
            gMapControl1.CacheLocation      = "MapCache";
            gMapControl1.Position           = new PointLatLng(10.2945, 123.8811);
            gMapControl1.MinZoom            = 17; gMapControl1.MaxZoom = 20; gMapControl1.Zoom = 19;
            gMapControl1.DragButton         = MouseButtons.Left;
            gMapControl1.ShowCenter         = false; gMapControl1.CanDragMap = true;
            gMapControl1.MouseWheelZoomType = MouseWheelZoomType.MousePositionAndCenter;
            _markersOverlay = new GMapOverlay("markers");
            gMapControl1.Overlays.Add(_markersOverlay);
            gMapControl1.OnMarkerClick += GMapControl1_OnMarkerClick;
        }

        private void GMapControl1_OnMarkerClick(GMapMarker item, System.Windows.Forms.MouseEventArgs e)
        {
            if (item?.Tag == null) return;
            var bld = _buildings.Find(b => b.Name == item.Tag.ToString());
            if (bld != null) ShowDetail(bld);
        }

        // ── Admin CRUD ────────────────────────────────────────────────────────
        private void btnAdd_Click(object sender, EventArgs e)
        {
            var values = ShowBuildingDialog("Add Building", null);
            if (values == null) return;

            bool ok = DatabaseHelper.AddBuilding(
                values["name"], values["abbr"], values["departments"],
                values["hours"], values["image"],
                double.TryParse(values["lat"], out double la) ? la : 10.2945,
                double.TryParse(values["lng"], out double lo) ? lo : 123.8811,
                values["category"],
                values["isopen"] == "1");

            if (ok) { LoadBuildings(); RefreshCardList(); MessageBox.Show("Building added.", "Success"); }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_selectedBuilding == null)
            { MessageBox.Show("Select a building first.", "Edit"); return; }

            var values = ShowBuildingDialog("Edit Building", _selectedBuilding);
            if (values == null) return;

            if (_selectedBuilding.Id == -1)
            {
                MessageBox.Show("This building is from the built-in list and cannot be edited via the database yet.\n" +
                                "Add a Buildings table to your .accdb to enable full editing.", "Info");
                return;
            }

            bool ok = DatabaseHelper.UpdateBuilding(
                _selectedBuilding.Id,
                values["name"], values["abbr"], values["departments"],
                values["hours"], values["image"],
                double.TryParse(values["lat"], out double la) ? la : _selectedBuilding.Lat,
                double.TryParse(values["lng"], out double lo) ? lo : _selectedBuilding.Lng,
                values["category"],
                values["isopen"] == "1");

            if (ok) { LoadBuildings(); RefreshCardList(); MessageBox.Show("Building updated.", "Success"); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedBuilding == null)
            { MessageBox.Show("Select a building first.", "Delete"); return; }

            if (_selectedBuilding.Id == -1)
            {
                MessageBox.Show("This building is from the built-in list. Add a Buildings table to enable deletion.", "Info");
                return;
            }

            if (MessageBox.Show($"Delete \"{_selectedBuilding.Name}\"?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            if (DatabaseHelper.DeleteBuilding(_selectedBuilding.Id))
            {
                _selectedBuilding = null;
                LoadBuildings();
                RefreshCardList();
                MessageBox.Show("Building deleted.", "Deleted");
            }
        }

        //Shows a building add/edit dialog. Returns a dict of values, or null if cancelled
        private Dictionary<string, string> ShowBuildingDialog(string title, BuildingInfo existing)
        {
            using var dlg = new Form
            {
                Text = title, Size = new Size(420, 420),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false
            };

            int y = 12;
            TextBox MakeRow(string label, string val)
            {
                dlg.Controls.Add(new Label { Text = label, Location = new Point(12, y + 3), AutoSize = true });
                var tb = new TextBox { Text = val ?? "", Location = new Point(140, y), Width = 240 };
                dlg.Controls.Add(tb); y += 34; return tb;
            }

            var txtName   = MakeRow("Name:",        existing?.Name           ?? "");
            var txtAbbr   = MakeRow("Abbreviation:", existing?.Abbr          ?? "");
            var txtDepts  = MakeRow("Departments:",  existing != null ? string.Join(", ", existing.Departments) : "");
            var txtHours  = MakeRow("Hours:",        existing?.Hours          ?? "8:00 AM – 5:00 PM");
            var txtImage  = MakeRow("Image File:",   existing?.ImageFile      ?? "");
            var txtLat    = MakeRow("Latitude:",     existing?.Lat.ToString() ?? "10.2945");
            var txtLng    = MakeRow("Longitude:",    existing?.Lng.ToString() ?? "123.8811");
            var txtCat    = MakeRow("Category:",     existing?.FilterCategory ?? "Engineering");

            dlg.Controls.Add(new Label { Text = "Is Open:", Location = new Point(12, y + 3), AutoSize = true });
            var chkOpen = new CheckBox { Text = "", Checked = existing?.IsOpen ?? true, Location = new Point(140, y) };
            dlg.Controls.Add(chkOpen); y += 34;

            var btnOK  = new Button { Text = "Save",   DialogResult = DialogResult.OK,     Location = new Point(140, y), Width = 90 };
            var btnCnl = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(238, y), Width = 90 };
            dlg.Controls.Add(btnOK); dlg.Controls.Add(btnCnl);
            dlg.AcceptButton = btnOK; dlg.CancelButton = btnCnl;

            if (dlg.ShowDialog(this) != DialogResult.OK) return null;

            return new Dictionary<string, string>
            {
                ["name"]        = txtName.Text.Trim(),
                ["abbr"]        = txtAbbr.Text.Trim(),
                ["departments"] = txtDepts.Text.Trim(),
                ["hours"]       = txtHours.Text.Trim(),
                ["image"]       = txtImage.Text.Trim(),
                ["lat"]         = txtLat.Text.Trim(),
                ["lng"]         = txtLng.Text.Trim(),
                ["category"]    = txtCat.Text.Trim(),
                ["isopen"]      = chkOpen.Checked ? "1" : "0",
            };
        }

        // ── Filter chips ──────────────────────────────────────────────────────
        private void BuildFilterChips()
        {
            panelFilters.Controls.Clear();
            var cats = new[] { "All", "Engineering", "Health", "Education" };
            int x = 0;
            foreach (string cat in cats)
            {
                var chip = new Button
                {
                    Text = cat, Tag = cat, AutoSize = false, Height = 26,
                    Width = TextRenderer.MeasureText(cat, new Font("Segoe UI", 8.5f)).Width + 22,
                    Location = new Point(x, 3), FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 8.5f), Cursor = Cursors.Hand, UseVisualStyleBackColor = false
                };
                chip.FlatAppearance.BorderSize = 1;
                ApplyChipStyle(chip, cat == _activeFilter);
                chip.Click += FilterChip_Click;
                panelFilters.Controls.Add(chip);
                x += chip.Width + 6;
            }
        }

        private static void ApplyChipStyle(Button chip, bool active)
        {
            chip.BackColor = active ? Color.Maroon : Color.White;
            chip.ForeColor = active ? Color.White  : Color.FromArgb(90, 90, 90);
            chip.FlatAppearance.BorderColor = active ? Color.Maroon : Color.FromArgb(200, 200, 200);
        }

        private void FilterChip_Click(object sender, EventArgs e)
        {
            _activeFilter = ((Button)sender).Tag.ToString();
            foreach (Control c in panelFilters.Controls)
                if (c is Button b) ApplyChipStyle(b, b.Tag.ToString() == _activeFilter);
            RefreshCardList();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _searchText = txtSearch.Text.Trim().ToLower();
            RefreshCardList();
        }

        // ── Card list ─────────────────────────────────────────────────────────
        private void RefreshCardList()
        {
            panelCardList.Controls.Clear();
            panelCardList.AutoScroll = true;
            int y = 4;
            foreach (var b in _buildings)
            {
                if (_activeFilter != "All" && b.FilterCategory != _activeFilter) continue;
                if (!string.IsNullOrEmpty(_searchText) && !b.Name.ToLower().Contains(_searchText)) continue;
                var card = BuildCard(b);
                card.Location = new Point(4, y);
                panelCardList.Controls.Add(card);
                y += card.Height + 5;
            }
        }

        private Panel BuildCard(BuildingInfo b)
        {
            int cardW = panelCardList.ClientSize.Width - 14;
            var card = new Panel { Size = new Size(cardW, 52), BackColor = Color.White, Cursor = Cursors.Hand, Tag = b };
            card.Paint += (s, e) => { using var pen = new Pen(Color.FromArgb(220,220,220)); e.Graphics.DrawRectangle(pen, 0, 0, card.Width-1, card.Height-1); };

            var badge = new Label { Text = b.Abbr, Size = new Size(44,36), Location = new Point(8,8), BackColor = b.BadgeBg, ForeColor = b.BadgeFg, Font = new Font("Segoe UI", 7.5f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };
            var lblName = new Label { Text = b.Name, AutoSize = false, Size = new Size(cardW-80,18), Location = new Point(60,7), Font = new Font("Segoe UI",9f,FontStyle.Bold), ForeColor = Color.FromArgb(30,30,30) };
            var lblSub  = new Label { Text = string.Join(" · ", b.Departments), AutoSize = false, Size = new Size(cardW-80,16), Location = new Point(60,28), Font = new Font("Segoe UI",7.5f), ForeColor = Color.Gray };
            var dot     = new Panel { Size = new Size(10,10), Location = new Point(cardW-20,21), BackColor = b.IsOpen ? Color.FromArgb(40,167,69) : Color.FromArgb(220,53,69) };

            card.Controls.AddRange(new Control[] { badge, lblName, lblSub, dot });

            EventHandler onClick = (s, ev) => { HighlightCard(card); _selectedBuilding = b; ShowDetail(b); };
            card.Click += onClick; badge.Click += onClick; lblName.Click += onClick; lblSub.Click += onClick; dot.Click += onClick;
            return card;
        }

        private void HighlightCard(Panel card)
        {
            if (_selectedCard != null) _selectedCard.BackColor = Color.White;
            _selectedCard = card; card.BackColor = Color.FromArgb(248, 242, 242);
        }

        // ── Detail panel ──────────────────────────────────────────────────────
        private void ShowDetail(BuildingInfo b)
        {
            string imgPath = Path.Combine(Application.StartupPath, "Images", b.ImageFile);
            picBuilding.Image = File.Exists(imgPath) ? Image.FromFile(imgPath) : null;

            lblBuildingName.Text     = b.Name;
            lblHours.Text            = "Hours: " + b.Hours;
            lblStatusBadge.Text      = b.IsOpen ? "● Open" : "● Closed";
            lblStatusBadge.ForeColor = b.IsOpen ? Color.FromArgb(21,87,36)  : Color.FromArgb(114,28,36);
            lblStatusBadge.BackColor = b.IsOpen ? Color.FromArgb(212,237,218) : Color.FromArgb(248,215,218);

            panelDeptTags.Controls.Clear();
            int px = 0, py = 0;
            foreach (string dept in b.Departments)
            {
                var tag = new Label
                {
                    Text = dept.Trim(), AutoSize = true, Padding = new Padding(5,2,5,2),
                    Font = new Font("Segoe UI",7.5f), BackColor = Color.FromArgb(240,240,240),
                    ForeColor = Color.FromArgb(60,60,60), Location = new Point(px,py)
                };
                panelDeptTags.Controls.Add(tag);
                int tw = TextRenderer.MeasureText(dept.Trim(), tag.Font).Width + 14;
                px += tw;
                if (px > panelDeptTags.Width - 50) { px = 0; py += 24; }
            }

            gMapControl1.Position = new PointLatLng(b.Lat, b.Lng);
            gMapControl1.Zoom = 19;
            btnGetDirections.Tag = b;
        }

        private void btnGetDirections_Click(object sender, EventArgs e)
        {
            if (btnGetDirections.Tag is BuildingInfo b)
                MessageBox.Show($"Navigate to {b.Name}\nLat: {b.Lat}  Lng: {b.Lng}",
                                "Get Directions", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void gMapControl1_Load(object sender, EventArgs e) { }
        private void btnFacilities_Click(object sender, EventArgs e) => this.Close();
        private void btn_MouseEnter(object sender, EventArgs e) => ((Button)sender).BackColor = Color.FromArgb(255, 215, 0);
        private void btn_MouseLeave(object sender, EventArgs e) => ((Button)sender).BackColor = Color.Transparent;
    }
}
