using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;

namespace Campus_Guide_Menu
{
    public partial class ParkingForm : Form
    {
        private GMapOverlay _markersOverlay;
        private DataTable   _lotsTable;
        private int         _currentLotId    = -1;
        private int         _currentSpotId   = -1;
        private string      _currentSpotCode = "";
        private string      _currentStatus   = "";
        private Button      _selectedSpotBtn = null;

        private static readonly Dictionary<string, (int Rows, int Cols)> LotDimensions = new()
        {
            ["Backgate Parking"] = (3, 8),
            ["RTL Parking"]      = (2, 6),
            ["South Lot"]        = (4, 10),
            ["Espacio Parking"]  = (2, 5),
        };

        public ParkingForm()
        {
            InitializeComponent();
        }

        //  LOAD
        private void ParkingForm_Load(object sender, EventArgs e)
        {
            InitMap();
            ClockHelper.Attach(panelHeader);
            LoadLots();

            bool isAdmin = Session.Role == "Admin";

            // Sidebar admin buttons
            btnAdd.Visible    = isAdmin;
            btnEdit.Visible   = isAdmin;
            btnDelete.Visible = isAdmin;

            // Right-panel action buttons — admin only
            btnMarkOccupied.Visible  = isAdmin;
            btnMarkAvailable.Visible = isAdmin;
            btnMarkReserved.Visible  = isAdmin;
            btnClearReserved.Visible = isAdmin;

            lblInfoTitle.Text   = isAdmin ? "Spot Actions (Security)" : "Find Parking";
            lblUserHint.Visible = !isAdmin;

            ClearSpotDetail();
        }

        //  MAP
        private void InitMap()
        {
            gMapControl1.MapProvider        = GMapProviders.GoogleSatelliteMap;
            GMaps.Instance.Mode             = AccessMode.ServerAndCache;
            gMapControl1.CacheLocation      = "MapCache";
            gMapControl1.Position           = new PointLatLng(10.2945, 123.8811);
            gMapControl1.MinZoom            = 17;
            gMapControl1.MaxZoom            = 20;
            gMapControl1.Zoom               = 19;
            gMapControl1.DragButton         = MouseButtons.Left;
            gMapControl1.ShowCenter         = false;
            gMapControl1.CanDragMap         = true;
            gMapControl1.MouseWheelZoomType = MouseWheelZoomType.MousePositionAndCenter;

            _markersOverlay = new GMapOverlay("markers");
            gMapControl1.Overlays.Add(_markersOverlay);
            gMapControl1.OnMarkerClick += GMapControl1_OnMarkerClick;
        }

        //  LOT LIST
        private void LoadLots()
        {
            _markersOverlay.Markers.Clear();
            lstParking.Items.Clear();
            _lotsTable = DatabaseHelper.GetAllLots();

            foreach (DataRow row in _lotsTable.Rows)
            {
                string name = row["LotName"].ToString();
                int    id   = Convert.ToInt32(row["LotID"]);
                double lat  = Convert.ToDouble(row["Latitude"]);
                double lng  = Convert.ToDouble(row["Longitude"]);

                if (LotDimensions.TryGetValue(name, out var dim))
                    DatabaseHelper.SeedSpotsIfEmpty(id, dim.Rows, dim.Cols);

                var marker = new GMarkerGoogle(new PointLatLng(lat, lng),
                    CountAvailable(id) > 0 ? GMarkerGoogleType.green_dot : GMarkerGoogleType.red_dot);
                marker.Tag         = id.ToString();
                marker.ToolTipText = name;
                marker.ToolTipMode = MarkerTooltipMode.OnMouseOver;
                _markersOverlay.Markers.Add(marker);

                lstParking.Items.Add(new ListViewItem(name) { Tag = id });
            }
        }

        private int CountAvailable(int lotId)
        {
            int n = 0;
            foreach (DataRow r in DatabaseHelper.GetSpotsByLot(lotId).Rows)
                if (r["Status"].ToString() == "Available") n++;
            return n;
        }

        private void lstParking_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstParking.SelectedItems.Count == 0) return;
            SelectLot((int)lstParking.SelectedItems[0].Tag);
        }

        private void GMapControl1_OnMarkerClick(GMapMarker item, System.Windows.Forms.MouseEventArgs e)
        {
            if (item?.Tag == null) return;
            if (int.TryParse(item.Tag.ToString(), out int id)) SelectLot(id);
        }

        private void SelectLot(int lotId)
        {
            _currentLotId    = lotId;
            _currentSpotId   = -1;
            _currentSpotCode = "";
            _currentStatus   = "";
            _selectedSpotBtn = null;

            DataRow lot = FindLot(lotId);
            if (lot == null) return;

            lblBuildingName.Text = lot["LotName"].ToString();
            lblDepartments.Text  = "Departments: " + lot["Departments"];
            lblHours.Text        = "Hours: "       + lot["Hours"];
            lblSpotMapTitle.Text = "Spot Map — "   + lot["LotName"];

            gMapControl1.Position = new PointLatLng(
                Convert.ToDouble(lot["Latitude"]),
                Convert.ToDouble(lot["Longitude"]));
            gMapControl1.Zoom = 19;

            RebuildSpotMap(lotId);
            UpdateStats(lotId);
            ClearSpotDetail();
        }

        private DataRow FindLot(int lotId)
        {
            foreach (DataRow row in _lotsTable.Rows)
                if (Convert.ToInt32(row["LotID"]) == lotId) return row;
            return null;
        }

        //  SPOT MAP

        // Single ToolTip instance reused for all spot buttons — disposed with the form.
        private readonly ToolTip _spotToolTip = new ToolTip();

        private void RebuildSpotMap(int lotId)
        {
            panelSpotMap.Controls.Clear();

            var spots = DatabaseHelper.GetSpotsByLot(lotId);
            if (spots.Rows.Count == 0) return;

            int maxRow = 0;
            foreach (DataRow r in spots.Rows)
            {
                int rn = Convert.ToInt32(r["RowNum"]);
                if (rn > maxRow) maxRow = rn;
            }

            int rows     = maxRow + 1;
            int aisleRow = rows / 2;
            int btnW = 44, btnH = 36, gap = 5, labelW = 18;
            int yOff = 0;

            for (int r = 0; r < rows; r++)
            {
                // No Font assigned — inherits from panelSpotMap (Segoe UI 8pt set on the panel).
                panelSpotMap.Controls.Add(new Label
                {
                    Text = ((char)('A' + r)).ToString(), Size = new Size(labelW, btnH),
                    Location = new Point(0, yOff), TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.Gray
                });

                foreach (DataRow spotRow in spots.Rows)
                {
                    if (Convert.ToInt32(spotRow["RowNum"]) != r) continue;

                    int    col    = Convert.ToInt32(spotRow["ColNum"]);
                    int    spotId = Convert.ToInt32(spotRow["SpotID"]);
                    string code   = spotRow["SpotCode"].ToString();
                    string status = spotRow["Status"].ToString();
                    string resLbl = spotRow["ReservedLabel"].ToString();
                    string btnTxt = System.Text.RegularExpressions.Regex.Replace(code, "[A-Za-z]", "");

                    var btn = new Button
                    {
                        Text = btnTxt, Tag = spotId,
                        Size = new Size(btnW, btnH),
                        Location = new Point(labelW + col * (btnW + gap), yOff),
                        FlatStyle = FlatStyle.Flat,
                        // Bold is the only font deviation — use FontStyle on top of inherited family/size.
                        Font = new Font(panelSpotMap.Font, FontStyle.Bold),
                        Cursor = Cursors.Hand,
                        Name = "spot_" + spotId
                    };
                    btn.FlatAppearance.BorderSize = 1;
                    ApplySpotColor(btn, status);

                    if (status == "Reserved" && !string.IsNullOrWhiteSpace(resLbl))
                        _spotToolTip.SetToolTip(btn, "Reserved: " + resLbl);

                    btn.Click += SpotBtn_Click;
                    panelSpotMap.Controls.Add(btn);
                }

                yOff += btnH + gap;

                if (r == aisleRow - 1)
                {
                    panelSpotMap.Controls.Add(new Label
                    {
                        Text = "─── DRIVE AISLE ───", AutoSize = false,
                        Size = new Size(panelSpotMap.Width - 10, 16),
                        Location = new Point(0, yOff), TextAlign = ContentAlignment.MiddleCenter,
                        ForeColor = Color.Silver
                    });
                    yOff += 20;
                }
            }
        }

        //  SPOT CLICK
        private void SpotBtn_Click(object sender, EventArgs e)
        {
            if (sender is not Button btn) return;

            if (_selectedSpotBtn != null && _selectedSpotBtn != btn)
                _selectedSpotBtn.FlatAppearance.BorderSize = 1;

            _selectedSpotBtn = btn;
            btn.FlatAppearance.BorderColor = Color.Maroon;
            btn.FlatAppearance.BorderSize  = 2;
            _currentSpotId = (int)btn.Tag;

            var spots = DatabaseHelper.GetSpotsByLot(_currentLotId);
            foreach (DataRow row in spots.Rows)
            {
                if (Convert.ToInt32(row["SpotID"]) != _currentSpotId) continue;
                _currentSpotCode = row["SpotCode"].ToString();
                _currentStatus   = row["Status"].ToString();
                ShowSpotDetail(_currentSpotCode, _currentStatus, row["ReservedLabel"].ToString());
                break;
            }
        }

        private void ShowSpotDetail(string code, string status, string reservedLabel)
        {
            lblSelectedSpot.Text = "Spot  " + code;
            lblSpotLot.Text      = lblBuildingName.Text;
            lblSpotStatus.Text   = status;
            lblSpotStatus.ForeColor = status switch
            {
                "Available" => Color.ForestGreen,
                "Occupied"  => Color.Crimson,
                "Reserved"  => Color.DarkGoldenrod,
                _           => Color.Gray
            };

            bool hasLabel = status == "Reserved" && !string.IsNullOrWhiteSpace(reservedLabel);
            lblReservedFor.Visible = hasLabel;
            lblReservedFor.Text    = hasLabel ? "Reserved for: " + reservedLabel : "";

            if (Session.Role == "Admin")
            {
                btnMarkOccupied.Enabled  = status == "Available";
                btnMarkAvailable.Enabled = status == "Occupied";
                btnMarkReserved.Enabled  = status != "Reserved";
                btnClearReserved.Enabled = status == "Reserved";
            }
        }

        private void ClearSpotDetail()
        {
            lblSelectedSpot.Text   = "-";
            lblSpotLot.Text        = "";
            lblSpotStatus.Text     = "";
            lblReservedFor.Text    = "";
            lblReservedFor.Visible = false;

            btnMarkOccupied.Enabled  = false;
            btnMarkAvailable.Enabled = false;
            btnMarkReserved.Enabled  = false;
            btnClearReserved.Enabled = false;

            _currentSpotId   = -1;
            _currentSpotCode = "";
            _currentStatus   = "";
            _selectedSpotBtn = null;
        }

        //  ADMIN SPOT ACTIONS
        private void btnMarkOccupied_Click(object sender, EventArgs e)
        {
            if (!CheckSpotSelected()) return;
            string vehicleType = PromptVehicleType();
            if (string.IsNullOrWhiteSpace(vehicleType)) return;

            if (DatabaseHelper.MarkOccupied(_currentSpotId, vehicleType))
                RefreshAfterAction();
        }

        private void btnMarkAvailable_Click(object sender, EventArgs e)
        {
            if (!CheckSpotSelected()) return;
            if (DatabaseHelper.MarkAvailable(_currentSpotId))
                RefreshAfterAction();
        }

        private void btnMarkReserved_Click(object sender, EventArgs e)
        {
            if (!CheckSpotSelected()) return;

            string label = Microsoft.VisualBasic.Interaction.InputBox(
                $"Enter the name this spot ({_currentSpotCode}) is reserved for:\n(e.g. Dean Santos, VP Office)",
                "Reserve Spot for Person", "");

            if (string.IsNullOrWhiteSpace(label)) return;

            if (DatabaseHelper.SetSpotReserved(_currentSpotId, label.Trim()))
            {
                RefreshAfterAction();
                MessageBox.Show($"Spot {_currentSpotCode} is now reserved for \"{label.Trim()}\".",
                                "Reserved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClearReserved_Click(object sender, EventArgs e)
        {
            if (!CheckSpotSelected()) return;
            if (MessageBox.Show($"Clear the reservation on spot {_currentSpotCode}?\nIt will become Available.",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            if (DatabaseHelper.ClearSpotReserved(_currentSpotId))
                RefreshAfterAction();
        }

        private bool CheckSpotSelected()
        {
            if (_currentSpotId != -1) return true;
            MessageBox.Show("Click a spot on the map first.", "No Spot Selected",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void RefreshAfterAction()
        {
            var spots = DatabaseHelper.GetSpotsByLot(_currentLotId);
            foreach (DataRow row in spots.Rows)
            {
                if (Convert.ToInt32(row["SpotID"]) != _currentSpotId) continue;
                _currentStatus = row["Status"].ToString();
                if (_selectedSpotBtn != null)
                    ApplySpotColor(_selectedSpotBtn, _currentStatus);
                ShowSpotDetail(row["SpotCode"].ToString(), _currentStatus, row["ReservedLabel"].ToString());
                break;
            }
            UpdateStats(_currentLotId);
        }

        private string PromptVehicleType()
        {
            using var dlg = new Form
            {
                Text = "Vehicle Type",
                Size = new Size(340, 170),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lbl = new Label
            {
                Text = $"Select vehicle type for spot {_currentSpotCode}:",
                Location = new Point(14, 16),
                AutoSize = true
            };

            var cmb = new ComboBox
            {
                Location = new Point(17, 42),
                Width = 290,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmb.Items.AddRange(new object[] { "Car", "Motorcycle", "SUV / Van", "Truck", "Bicycle", "Other" });
            cmb.SelectedIndex = 0;

            var ok = new Button
            {
                Text = "Confirm",
                DialogResult = DialogResult.OK,
                Location = new Point(146, 84),
                Width = 76
            };
            var cancel = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(231, 84),
                Width = 76
            };

            dlg.Controls.AddRange(new Control[] { lbl, cmb, ok, cancel });
            dlg.AcceptButton = ok;
            dlg.CancelButton = cancel;

            return dlg.ShowDialog(this) == DialogResult.OK
                ? (cmb.SelectedItem?.ToString() ?? "")
                : "";
        }

        //  ADMIN — ADD / EDIT / DELETE
        private void btnAdd_Click(object sender, EventArgs e)
        {
            var c = MessageBox.Show("YES — Add a new Parking Lot\nNO  — Add a new Spot to the current lot",
                "Add", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if      (c == DialogResult.Yes) AddLotDialog();
            else if (c == DialogResult.No)  AddSpotDialog();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_currentLotId == -1) { MessageBox.Show("Select a lot first."); return; }
            var c = MessageBox.Show("YES — Edit Lot details\nNO  — Edit selected Spot",
                "Edit", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if      (c == DialogResult.Yes) EditLotDialog();
            else if (c == DialogResult.No)  EditSpotDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_currentLotId == -1) { MessageBox.Show("Select a lot first."); return; }
            var c = MessageBox.Show("YES — Delete entire Lot\nNO  — Delete selected Spot",
                "Delete", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
            if      (c == DialogResult.Yes) DeleteLotConfirm();
            else if (c == DialogResult.No)  DeleteSpotConfirm();
        }

        private void AddLotDialog()
        {
            var v = LotDialog("Add Lot", "", "", "", "10.2945", "123.8811");
            if (v == null) return;
            if (DatabaseHelper.AddLot(v[0], v[1], v[2],
                double.TryParse(v[3], out double la) ? la : 10.2945,
                double.TryParse(v[4], out double lo) ? lo : 123.8811))
            { LoadLots(); MessageBox.Show("Lot added.", "Success"); }
        }

        private void EditLotDialog()
        {
            var lot = FindLot(_currentLotId);
            if (lot == null) return;
            var v = LotDialog("Edit Lot", lot["LotName"].ToString(), lot["Departments"].ToString(),
                lot["Hours"].ToString(), lot["Latitude"].ToString(), lot["Longitude"].ToString());
            if (v == null) return;
            if (DatabaseHelper.UpdateLot(_currentLotId, v[0], v[1], v[2],
                double.TryParse(v[3], out double la) ? la : Convert.ToDouble(lot["Latitude"]),
                double.TryParse(v[4], out double lo) ? lo : Convert.ToDouble(lot["Longitude"])))
            { LoadLots(); SelectLot(_currentLotId); MessageBox.Show("Lot updated.", "Success"); }
        }

        private void DeleteLotConfirm()
        {
            var lot = FindLot(_currentLotId);
            string n = lot?["LotName"]?.ToString() ?? "this lot";
            if (MessageBox.Show($"Delete \"{n}\" and ALL its spots?\nThis cannot be undone.",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            if (DatabaseHelper.DeleteLot(_currentLotId))
            {
                _currentLotId = -1; panelSpotMap.Controls.Clear();
                lblBuildingName.Text = ""; lblDepartments.Text = ""; lblHours.Text = "";
                lblSpotMapTitle.Text = "Spot Map — select a lot above";
                ClearSpotDetail(); UpdateStats(-1); LoadLots();
                MessageBox.Show("Lot deleted.", "Deleted");
            }
        }

        private string[] LotDialog(string title, string name, string depts, string hours, string lat, string lng)
        {
            using var dlg = new Form { Text = title, Size = new Size(380, 270),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false };
            int y = 12;
            TextBox Row(string lbl, string val)
            {
                dlg.Controls.Add(new Label { Text = lbl, Location = new Point(12, y + 3), AutoSize = true });
                var tb = new TextBox { Text = val, Location = new Point(130, y), Width = 210 };
                dlg.Controls.Add(tb); y += 34; return tb;
            }
            var tN = Row("Lot Name:", name); var tD = Row("Departments:", depts);
            var tH = Row("Hours:", hours);   var tLa = Row("Latitude:", lat); var tLo = Row("Longitude:", lng);
            var ok  = new Button { Text = "Save",   DialogResult = DialogResult.OK,     Location = new Point(130, y), Width = 80 };
            var cnl = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(218, y), Width = 80 };
            dlg.Controls.Add(ok); dlg.Controls.Add(cnl);
            dlg.AcceptButton = ok; dlg.CancelButton = cnl;
            return dlg.ShowDialog(this) == DialogResult.OK
                ? new[] { tN.Text.Trim(), tD.Text.Trim(), tH.Text.Trim(), tLa.Text.Trim(), tLo.Text.Trim() }
                : null;
        }

        private void AddSpotDialog()
        {
            if (_currentLotId == -1) { MessageBox.Show("Select a lot first."); return; }
            var spots = DatabaseHelper.GetSpotsByLot(_currentLotId);
            int maxRow = 0, maxCol = -1;
            foreach (DataRow r in spots.Rows)
            {
                int rn = Convert.ToInt32(r["RowNum"]), cn = Convert.ToInt32(r["ColNum"]);
                if (rn > maxRow) { maxRow = rn; maxCol = -1; }
                if (rn == maxRow && cn > maxCol) maxCol = cn;
            }
            int nr = maxRow, nc = maxCol + 1;
            string suggested = $"{(char)('A' + nr)}{nc + 1:D2}";

            using var dlg = new Form { Text = "Add Spot", Size = new Size(320, 180),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false };
            var lblC = new Label { Text = "Spot Code:",    Location = new Point(14, 18), AutoSize = true };
            var tC   = new TextBox { Text = suggested,     Location = new Point(110, 15), Width = 170 };
            var lblR = new Label { Text = "Row (0-based):", Location = new Point(14, 48), AutoSize = true };
            var tR   = new TextBox { Text = nr.ToString(), Location = new Point(110, 45), Width = 170 };
            var lblL = new Label { Text = "Col (0-based):", Location = new Point(14, 78), AutoSize = true };
            var tL   = new TextBox { Text = nc.ToString(), Location = new Point(110, 75), Width = 170 };
            var ok   = new Button { Text = "Add",    DialogResult = DialogResult.OK,     Location = new Point(110, 108), Width = 80 };
            var cnl  = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(198, 108), Width = 80 };
            dlg.Controls.AddRange(new Control[] { lblC, tC, lblR, tR, lblL, tL, ok, cnl });
            dlg.AcceptButton = ok; dlg.CancelButton = cnl;
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            if (!int.TryParse(tR.Text, out int rowN) || !int.TryParse(tL.Text, out int colN))
            { MessageBox.Show("Row and Col must be numbers."); return; }
            if (DatabaseHelper.AddSpot(_currentLotId, rowN, colN, tC.Text.Trim()))
            { RebuildSpotMap(_currentLotId); UpdateStats(_currentLotId); MessageBox.Show("Spot added.", "Success"); }
        }

        private void EditSpotDialog()
        {
            if (_currentSpotId == -1) { MessageBox.Show("Click a spot on the map first."); return; }
            DataRow sr = null;
            foreach (DataRow r in DatabaseHelper.GetSpotsByLot(_currentLotId).Rows)
                if (Convert.ToInt32(r["SpotID"]) == _currentSpotId) { sr = r; break; }
            if (sr == null) return;

            using var dlg = new Form { Text = "Edit Spot", Size = new Size(320, 170),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false };
            var lblC = new Label { Text = "Spot Code:", Location = new Point(14, 18), AutoSize = true };
            var tC   = new TextBox { Text = sr["SpotCode"].ToString(), Location = new Point(110, 15), Width = 170 };
            var lblS = new Label { Text = "Status:", Location = new Point(14, 50), AutoSize = true };
            var cS   = new ComboBox { Location = new Point(110, 47), Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };
            cS.Items.AddRange(new object[] { "Available", "Occupied", "Reserved" });
            cS.SelectedItem = sr["Status"].ToString();
            var ok  = new Button { Text = "Save",   DialogResult = DialogResult.OK,     Location = new Point(110, 84), Width = 80 };
            var cnl = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(198, 84), Width = 80 };
            dlg.Controls.AddRange(new Control[] { lblC, tC, lblS, cS, ok, cnl });
            dlg.AcceptButton = ok; dlg.CancelButton = cnl;
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            if (DatabaseHelper.UpdateSpot(_currentSpotId, tC.Text.Trim(), cS.SelectedItem?.ToString() ?? "Available"))
            { RebuildSpotMap(_currentLotId); UpdateStats(_currentLotId); ClearSpotDetail(); MessageBox.Show("Spot updated."); }
        }

        private void DeleteSpotConfirm()
        {
            if (_currentSpotId == -1) { MessageBox.Show("Click a spot on the map first."); return; }
            if (MessageBox.Show($"Delete spot {_currentSpotCode}?",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            if (DatabaseHelper.DeleteSpot(_currentSpotId))
            { ClearSpotDetail(); RebuildSpotMap(_currentLotId); UpdateStats(_currentLotId); MessageBox.Show("Spot deleted."); }
        }

        //  STATS + COLOURS
        private void UpdateStats(int lotId)
        {
            if (lotId == -1) { lblStatAvail.Text = "-"; lblStatOccupied.Text = "-"; lblStatTotal.Text = "-"; return; }
            var spots = DatabaseHelper.GetSpotsByLot(lotId);
            int avail = 0, occ = 0;
            foreach (DataRow r in spots.Rows)
                if (r["Status"].ToString() == "Available") avail++; else occ++;
            lblStatAvail.Text    = avail.ToString();
            lblStatOccupied.Text = occ.ToString();
            lblStatTotal.Text    = spots.Rows.Count.ToString();
        }

        private static void ApplySpotColor(Button btn, string status)
        {
            switch (status)
            {
                case "Available":
                    btn.BackColor = Color.FromArgb(212, 237, 218); btn.ForeColor = Color.FromArgb(21, 87, 36);
                    btn.FlatAppearance.BorderColor = Color.FromArgb(40, 167, 69); break;
                case "Occupied":
                    btn.BackColor = Color.FromArgb(248, 215, 218); btn.ForeColor = Color.FromArgb(114, 28, 36);
                    btn.FlatAppearance.BorderColor = Color.FromArgb(220, 53, 69); break;
                case "Reserved":
                    btn.BackColor = Color.FromArgb(255, 243, 205); btn.ForeColor = Color.FromArgb(133, 100, 4);
                    btn.FlatAppearance.BorderColor = Color.FromArgb(255, 193, 7); break;
                default:
                    btn.BackColor = Color.LightBlue; btn.ForeColor = Color.DarkBlue;
                    btn.FlatAppearance.BorderColor = Color.SteelBlue; break;
            }
        }

        private void btnFacilities_Click(object sender, EventArgs e) => this.Close();
        private void btn_MouseEnter(object sender, EventArgs e) => ((Button)sender).BackColor = Color.FromArgb(255, 215, 0);
        private void btn_MouseLeave(object sender, EventArgs e) => ((Button)sender).BackColor = Color.Transparent;

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                gMapControl1.OnMarkerClick -= GMapControl1_OnMarkerClick;
                _markersOverlay?.Markers.Clear();
                gMapControl1.Overlays.Clear();
            }
            catch { /* swallow — form is closing regardless */ }

            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            _spotToolTip.Dispose();
        }
    }
}
