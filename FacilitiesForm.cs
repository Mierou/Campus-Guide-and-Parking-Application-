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
    public partial class FacilitiesForm : Form
    {
        private class FacilityInfo
        {
            public int    Id;
            public string Name;
            public string Emoji;
            public string Category;
            public string Services;
            public string Hours;
            public string ImageFile;
            public double Lat, Lng;
            public Color  IconBg;
            public bool   IsOpen;
            public GMarkerGoogleType MarkerType;
        }

        private static readonly List<FacilityInfo> _defaults = new()
        {
            new FacilityInfo { Id=-1, Name="Canteen",        Emoji="🍽",  Category="Food",     Services="Food Services, Student Dining",      Hours="7:00 AM – 7:00 PM",  ImageFile="canteen.png",      Lat=10.29608, Lng=123.88052, IconBg=Color.FromArgb(255,243,205), IsOpen=true,  MarkerType=GMarkerGoogleType.orange_dot },
            new FacilityInfo { Id=-1, Name="Covered Court",  Emoji="🏀",  Category="Sports",   Services="Sports Events, Intramurals",         Hours="6:00 AM – 10:00 PM", ImageFile="coveredcourt.jpg", Lat=10.29605, Lng=123.88019, IconBg=Color.FromArgb(212,237,218), IsOpen=true,  MarkerType=GMarkerGoogleType.green_dot  },
            new FacilityInfo { Id=-1, Name="GYM",            Emoji="💪",  Category="Sports",   Services="Fitness Center, Weight Training",    Hours="5:00 AM – 11:00 PM", ImageFile="gym.jpg",          Lat=10.29628, Lng=123.87951, IconBg=Color.FromArgb(248,215,218), IsOpen=true,  MarkerType=GMarkerGoogleType.red_dot    },
            new FacilityInfo { Id=-1, Name="College Library", Emoji="📚", Category="Academic", Services="Library Services, Research",         Hours="8:00 AM – 9:00 PM",  ImageFile="library.jpg",      Lat=10.29524, Lng=123.88083, IconBg=Color.FromArgb(204,229,255), IsOpen=true,  MarkerType=GMarkerGoogleType.blue_dot   },
            new FacilityInfo { Id=-1, Name="Espacio",        Emoji="☕",  Category="Leisure",  Services="Student Lounge, Study Area, Café",   Hours="7:30 AM – 9:00 PM",  ImageFile="espacio.png",      Lat=10.29563, Lng=123.88070, IconBg=Color.FromArgb(226,218,243), IsOpen=true,  MarkerType=GMarkerGoogleType.purple_dot },
        };

        private List<FacilityInfo> _facilities = new();
        private GMapOverlay        _markersOverlay;
        private string             _activeFilter    = "All";
        private string             _searchText      = "";
        private Panel              _selectedCard    = null;
        private FacilityInfo       _selectedFacility = null;

        public FacilitiesForm()
        {
            InitializeComponent();
        }

        private void FacilitiesForm_Load(object sender, EventArgs e)
        {
            btnAdd.Visible    = Session.Role == "Admin";
            btnEdit.Visible   = Session.Role == "Admin";
            btnDelete.Visible = Session.Role == "Admin";

            ClockHelper.Attach(panelHeader);
            InitMap();
            LoadFacilities();
            BuildFilterChips();
            RefreshCardList();
        }

        // ── Data loading ──────────────────────────────────────────────────────
        private void LoadFacilities()
        {
            _facilities.Clear();
            _markersOverlay?.Markers.Clear();

            try
            {
                var dt = DatabaseHelper.GetAllFacilities();
                if (dt.Rows.Count > 0)
                    foreach (System.Data.DataRow row in dt.Rows)
                        _facilities.Add(RowToFacility(row));
                else
                    _facilities.AddRange(_defaults);
            }
            catch
            {
                _facilities.AddRange(_defaults);
            }

            foreach (var f in _facilities)
            {
                var m = new GMarkerGoogle(new PointLatLng(f.Lat, f.Lng), f.MarkerType);
                m.Tag = f.Name; m.ToolTipText = f.Name; m.ToolTipMode = MarkerTooltipMode.OnMouseOver;
                _markersOverlay.Markers.Add(m);
            }
        }

        private static FacilityInfo RowToFacility(System.Data.DataRow row)
        {
            return new FacilityInfo
            {
                Id        = Convert.ToInt32(row["FacilityID"]),
                Name      = row["Name"].ToString(),
                Emoji     = row["Emoji"].ToString(),
                Category  = row["Category"].ToString(),
                Services  = row["Services"].ToString(),
                Hours     = row["Hours"].ToString(),
                ImageFile = row["ImageFile"].ToString(),
                Lat       = Convert.ToDouble(row["Latitude"]),
                Lng       = Convert.ToDouble(row["Longitude"]),
                IsOpen    = Convert.ToInt32(row["IsOpen"]) != 0,
                IconBg    = Color.FromArgb(226, 218, 243),
                MarkerType = GMarkerGoogleType.blue_dot,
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
            var fac = _facilities.Find(f => f.Name == item.Tag.ToString());
            if (fac != null) ShowDetail(fac);
        }

        // ── Admin CRUD ────────────────────────────────────────────────────────
        private void btnAdd_Click(object sender, EventArgs e)
        {
            var values = ShowFacilityDialog("Add Facility", null);
            if (values == null) return;

            bool ok = DatabaseHelper.AddFacility(
                values["name"], values["emoji"], values["category"], values["services"],
                values["hours"], values["image"],
                double.TryParse(values["lat"], out double la) ? la : 10.2945,
                double.TryParse(values["lng"], out double lo) ? lo : 123.8811,
                values["isopen"] == "1");

            if (ok) { LoadFacilities(); RefreshCardList(); MessageBox.Show("Facility added.", "Success"); }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_selectedFacility == null)
            { MessageBox.Show("Select a facility first.", "Edit"); return; }

            if (_selectedFacility.Id == -1)
            {
                MessageBox.Show("This facility is from the built-in list. Add a Facilities table to your .accdb to enable editing.", "Info");
                return;
            }

            var values = ShowFacilityDialog("Edit Facility", _selectedFacility);
            if (values == null) return;

            bool ok = DatabaseHelper.UpdateFacility(
                _selectedFacility.Id,
                values["name"], values["emoji"], values["category"], values["services"],
                values["hours"], values["image"],
                double.TryParse(values["lat"], out double la) ? la : _selectedFacility.Lat,
                double.TryParse(values["lng"], out double lo) ? lo : _selectedFacility.Lng,
                values["isopen"] == "1");

            if (ok) { LoadFacilities(); RefreshCardList(); MessageBox.Show("Facility updated.", "Success"); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedFacility == null)
            { MessageBox.Show("Select a facility first.", "Delete"); return; }

            if (_selectedFacility.Id == -1)
            {
                MessageBox.Show("This facility is from the built-in list. Add a Facilities table to enable deletion.", "Info");
                return;
            }

            if (MessageBox.Show($"Delete \"{_selectedFacility.Name}\"?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            if (DatabaseHelper.DeleteFacility(_selectedFacility.Id))
            {
                _selectedFacility = null;
                LoadFacilities();
                RefreshCardList();
                MessageBox.Show("Facility deleted.", "Deleted");
            }
        }

        private Dictionary<string, string> ShowFacilityDialog(string title, FacilityInfo existing)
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

            var txtName     = MakeRow("Name:",      existing?.Name     ?? "");
            var txtEmoji    = MakeRow("Emoji:",      existing?.Emoji    ?? "📍");
            var txtCategory = MakeRow("Category:",   existing?.Category ?? "Academic");
            var txtServices = MakeRow("Services:",   existing?.Services ?? "");
            var txtHours    = MakeRow("Hours:",      existing?.Hours    ?? "8:00 AM – 5:00 PM");
            var txtImage    = MakeRow("Image File:", existing?.ImageFile ?? "");
            var txtLat      = MakeRow("Latitude:",   existing?.Lat.ToString() ?? "10.2945");
            var txtLng      = MakeRow("Longitude:",  existing?.Lng.ToString() ?? "123.8811");

            dlg.Controls.Add(new Label { Text = "Is Open:", Location = new Point(12, y + 3), AutoSize = true });
            var chkOpen = new CheckBox { Checked = existing?.IsOpen ?? true, Location = new Point(140, y) };
            dlg.Controls.Add(chkOpen); y += 34;

            var btnOK  = new Button { Text = "Save",   DialogResult = DialogResult.OK,     Location = new Point(140, y), Width = 90 };
            var btnCnl = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(238, y), Width = 90 };
            dlg.Controls.Add(btnOK); dlg.Controls.Add(btnCnl);
            dlg.AcceptButton = btnOK; dlg.CancelButton = btnCnl;

            if (dlg.ShowDialog(this) != DialogResult.OK) return null;

            return new Dictionary<string, string>
            {
                ["name"]     = txtName.Text.Trim(),
                ["emoji"]    = txtEmoji.Text.Trim(),
                ["category"] = txtCategory.Text.Trim(),
                ["services"] = txtServices.Text.Trim(),
                ["hours"]    = txtHours.Text.Trim(),
                ["image"]    = txtImage.Text.Trim(),
                ["lat"]      = txtLat.Text.Trim(),
                ["lng"]      = txtLng.Text.Trim(),
                ["isopen"]   = chkOpen.Checked ? "1" : "0",
            };
        }

        // ── Filter chips ──────────────────────────────────────────────────────
        private void BuildFilterChips()
        {
            panelFilters.Controls.Clear();
            var cats = new[] { "All", "Food", "Sports", "Academic", "Leisure" };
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
            foreach (var f in _facilities)
            {
                if (_activeFilter != "All" && f.Category != _activeFilter) continue;
                if (!string.IsNullOrEmpty(_searchText) && !f.Name.ToLower().Contains(_searchText)) continue;
                var card = BuildCard(f);
                card.Location = new Point(4, y);
                panelCardList.Controls.Add(card);
                y += card.Height + 5;
            }
        }

        private Panel BuildCard(FacilityInfo f)
        {
            int cardW = panelCardList.ClientSize.Width - 14;
            var card = new Panel { Size = new Size(cardW, 52), BackColor = Color.White, Cursor = Cursors.Hand, Tag = f };
            card.Paint += (s, e) => { using var pen = new Pen(Color.FromArgb(220,220,220)); e.Graphics.DrawRectangle(pen, 0, 0, card.Width-1, card.Height-1); };

            var iconBox = new Label { Text = f.Emoji, Size = new Size(40,36), Location = new Point(8,8), BackColor = f.IconBg, Font = new Font("Segoe UI",16f), TextAlign = ContentAlignment.MiddleCenter };
            var lblName = new Label { Text = f.Name, AutoSize = false, Size = new Size(cardW-80,18), Location = new Point(56,7), Font = new Font("Segoe UI",9f,FontStyle.Bold), ForeColor = Color.FromArgb(30,30,30) };
            var lblSub  = new Label { Text = f.Category + "  ·  " + f.Hours, AutoSize = false, Size = new Size(cardW-80,16), Location = new Point(56,28), Font = new Font("Segoe UI",7.5f), ForeColor = Color.Gray };
            var dot     = new Panel { Size = new Size(10,10), Location = new Point(cardW-20,21), BackColor = f.IsOpen ? Color.FromArgb(40,167,69) : Color.FromArgb(220,53,69) };

            card.Controls.AddRange(new Control[] { iconBox, lblName, lblSub, dot });

            EventHandler onClick = (s, ev) => { HighlightCard(card); _selectedFacility = f; ShowDetail(f); };
            card.Click += onClick; iconBox.Click += onClick; lblName.Click += onClick; lblSub.Click += onClick; dot.Click += onClick;
            return card;
        }

        private void HighlightCard(Panel card)
        {
            if (_selectedCard != null) _selectedCard.BackColor = Color.White;
            _selectedCard = card; card.BackColor = Color.FromArgb(248, 242, 242);
        }

        // ── Detail panel ──────────────────────────────────────────────────────
        private void ShowDetail(FacilityInfo f)
        {
            string imgPath = Path.Combine(Application.StartupPath, "Images", f.ImageFile);
            picBuilding.Image = File.Exists(imgPath) ? Image.FromFile(imgPath) : null;

            lblBuildingName.Text     = f.Name;
            lblCategoryVal.Text      = f.Emoji + "  " + f.Category;
            lblHours.Text            = "Hours: " + f.Hours;
            lblStatusBadge.Text      = f.IsOpen ? "● Open" : "● Closed";
            lblStatusBadge.ForeColor = f.IsOpen ? Color.FromArgb(21,87,36)  : Color.FromArgb(114,28,36);
            lblStatusBadge.BackColor = f.IsOpen ? Color.FromArgb(212,237,218) : Color.FromArgb(248,215,218);

            panelServiceTags.Controls.Clear();
            int px = 0, py = 0;
            foreach (string svc in f.Services.Split(','))
            {
                string s = svc.Trim();
                var tag = new Label
                {
                    Text = s, AutoSize = true, Padding = new Padding(5,2,5,2),
                    Font = new Font("Segoe UI",7.5f), BackColor = Color.FromArgb(240,240,240),
                    ForeColor = Color.FromArgb(60,60,60), Location = new Point(px,py)
                };
                panelServiceTags.Controls.Add(tag);
                int tw = TextRenderer.MeasureText(s, tag.Font).Width + 14;
                px += tw;
                if (px > panelServiceTags.Width - 50) { px = 0; py += 24; }
            }

            gMapControl1.Position = new PointLatLng(f.Lat, f.Lng);
            gMapControl1.Zoom = 19;
            btnGetDirections.Tag = f;
        }

        private void btnGetDirections_Click(object sender, EventArgs e)
        {
            if (btnGetDirections.Tag is FacilityInfo f)
                MessageBox.Show($"Navigate to {f.Name}\nLat: {f.Lat}  Lng: {f.Lng}",
                                "Get Directions", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnFacilities_Click(object sender, EventArgs e) => this.Close();
        private void btn_MouseEnter(object sender, EventArgs e) => ((Button)sender).BackColor = Color.FromArgb(255, 215, 0);
        private void btn_MouseLeave(object sender, EventArgs e) => ((Button)sender).BackColor = Color.Transparent;
    }
}
