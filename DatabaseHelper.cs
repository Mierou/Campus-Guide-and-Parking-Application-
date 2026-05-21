using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Campus_Guide_Menu
{
    internal static class DatabaseHelper
    {
        private static readonly string DbPath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CampusGuide.accdb");

        public static string ConnectionString =>
            $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={DbPath};Persist Security Info=False;OLE DB Services=-4;";

        public static OleDbConnection GetConnection() => new OleDbConnection(ConnectionString);

        // Cached once on first use — avoids probing inside an open connection
        private static bool? _hasReservedLabel = null;
        private static bool HasReservedLabelColumn()
        {
            if (_hasReservedLabel.HasValue) return _hasReservedLabel.Value;
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand("SELECT TOP 1 ReservedLabel FROM ParkingSpots", conn);
                cmd.ExecuteScalar();
                _hasReservedLabel = true;
            }
            catch { _hasReservedLabel = false; }
            return _hasReservedLabel.Value;
        }

        //  PASSWORD HASHING  (SHA-256, hex-encoded)
        public static string HashPassword(string plainText)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(plainText));
            var sb = new StringBuilder(bytes.Length * 2);
            foreach (byte b in bytes) sb.Append(b.ToString("x2"));
            return sb.ToString();   // 64-char lowercase hex string
        }

        //  USERS
        public static User ValidateLogin(string username, string password)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                const string sql =
                    "SELECT UserID, Username, FullName, Role FROM Users " +
                    "WHERE Username = @u AND [Password] = @p";
                using var cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", HashPassword(password));   // compare hashes
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                    return new User { UserID=reader.GetInt32(0), Username=reader.GetString(1),
                                      FullName=reader.GetString(2), Role=reader.GetString(3) };
                return null;
            }
            catch (Exception ex) { MessageBox.Show("DB error (ValidateLogin): " + ex.Message); return null; }
        }

        public static bool AddUser(string username, string password, string fullName, string role)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand(
                    "INSERT INTO Users (Username, [Password], FullName, Role) VALUES (@u,@p,@f,@r)", conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", HashPassword(password));   // store hash, not plain text
                cmd.Parameters.AddWithValue("@f", fullName);
                cmd.Parameters.AddWithValue("@r", role);
                cmd.ExecuteNonQuery(); return true;
            }
            catch (Exception ex) { MessageBox.Show("DB error (AddUser): " + ex.Message); return false; }
        }

        public static DataTable GetAllUsers()
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var adapter = new OleDbDataAdapter(
                    "SELECT UserID, Username, FullName, Role FROM Users ORDER BY Username", conn);
                var dt = new DataTable(); adapter.Fill(dt); return dt;
            }
            catch (Exception ex) { MessageBox.Show("DB error (GetAllUsers): " + ex.Message); return new DataTable(); }
        }

        public static bool DeleteUser(int userId)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand("DELETE FROM Users WHERE UserID = @id", conn);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery(); return true;
            }
            catch (Exception ex) { MessageBox.Show("DB error (DeleteUser): " + ex.Message); return false; }
        }

        //  PARKING LOTS
        public static DataTable GetAllLots()
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var adapter = new OleDbDataAdapter(
                    "SELECT LotID, LotName, Departments, Hours, Latitude, Longitude FROM ParkingLots ORDER BY LotName", conn);
                var dt = new DataTable(); adapter.Fill(dt); return dt;
            }
            catch (Exception ex) { MessageBox.Show("DB error (GetAllLots): " + ex.Message); return new DataTable(); }
        }

        public static bool AddLot(string lotName, string departments, string hours, double lat, double lng)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand(
                    "INSERT INTO ParkingLots (LotName, Departments, Hours, Latitude, Longitude) VALUES (@n,@d,@h,@la,@lo)", conn);
                cmd.Parameters.AddWithValue("@n",  lotName);
                cmd.Parameters.AddWithValue("@d",  departments);
                cmd.Parameters.AddWithValue("@h",  hours);
                cmd.Parameters.AddWithValue("@la", lat);
                cmd.Parameters.AddWithValue("@lo", lng);
                cmd.ExecuteNonQuery(); return true;
            }
            catch (Exception ex) { MessageBox.Show("DB error (AddLot): " + ex.Message); return false; }
        }

        public static bool UpdateLot(int lotId, string lotName, string departments, string hours, double lat, double lng)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand(
                    "UPDATE ParkingLots SET LotName=@n, Departments=@d, Hours=@h, Latitude=@la, Longitude=@lo WHERE LotID=@id", conn);
                cmd.Parameters.AddWithValue("@n",  lotName);
                cmd.Parameters.AddWithValue("@d",  departments);
                cmd.Parameters.AddWithValue("@h",  hours);
                cmd.Parameters.AddWithValue("@la", lat);
                cmd.Parameters.AddWithValue("@lo", lng);
                cmd.Parameters.AddWithValue("@id", lotId);
                cmd.ExecuteNonQuery(); return true;
            }
            catch (Exception ex) { MessageBox.Show("DB error (UpdateLot): " + ex.Message); return false; }
        }

        public static bool DeleteLot(int lotId)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var c1 = new OleDbCommand(
                    "DELETE FROM ReservationHistory WHERE SpotID IN (SELECT SpotID FROM ParkingSpots WHERE LotID=@id)", conn);
                c1.Parameters.AddWithValue("@id", lotId); c1.ExecuteNonQuery();
                using var c2 = new OleDbCommand("DELETE FROM ParkingSpots WHERE LotID=@id", conn);
                c2.Parameters.AddWithValue("@id", lotId); c2.ExecuteNonQuery();
                using var c3 = new OleDbCommand("DELETE FROM ParkingLots WHERE LotID=@id", conn);
                c3.Parameters.AddWithValue("@id", lotId); c3.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex) { MessageBox.Show("DB error (DeleteLot): " + ex.Message); return false; }
        }

        //  PARKING SPOTS
        public static DataTable GetSpotsByLot(int lotId)
        {
            try
            {
                // Use the cached column-existence check — never probe inside an open connection,
                // as a failed command on an ACE OLEDB connection corrupts its internal state.
                string sql = HasReservedLabelColumn()
                    ? "SELECT SpotID, SpotCode, RowNum, ColNum, Status, ReservedLabel " +
                      "FROM ParkingSpots WHERE LotID=@id ORDER BY RowNum, ColNum"
                    : "SELECT SpotID, SpotCode, RowNum, ColNum, Status, '' AS ReservedLabel " +
                      "FROM ParkingSpots WHERE LotID=@id ORDER BY RowNum, ColNum";

                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", lotId);
                using var adapter = new OleDbDataAdapter(cmd);
                var dt = new DataTable(); adapter.Fill(dt); return dt;
            }
            catch (Exception ex) { MessageBox.Show("DB error (GetSpotsByLot): " + ex.Message); return new DataTable(); }
        }

        public static bool SetSpotReserved(int spotId, string label)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand(
                    "UPDATE ParkingSpots SET Status='Reserved', ReservedLabel=@lbl WHERE SpotID=@id", conn);
                cmd.Parameters.AddWithValue("@lbl", label);
                cmd.Parameters.AddWithValue("@id",  spotId);
                cmd.ExecuteNonQuery(); return true;
            }
            catch (Exception ex) { MessageBox.Show("DB error (SetSpotReserved): " + ex.Message); return false; }
        }

        public static bool ClearSpotReserved(int spotId)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand(
                    "UPDATE ParkingSpots SET Status='Available', ReservedLabel='' WHERE SpotID=@id", conn);
                cmd.Parameters.AddWithValue("@id", spotId);
                cmd.ExecuteNonQuery(); return true;
            }
            catch (Exception ex) { MessageBox.Show("DB error (ClearSpotReserved): " + ex.Message); return false; }
        }

        public static bool MarkOccupied(int spotId)
            => MarkOccupied(spotId, "");

        public static bool MarkOccupied(int spotId, string vehicleType)
        {
            if (!UpdateSpotStatus(spotId, "Occupied")) return false;
            UpdateLatestReservationForSpot(spotId, "Occupied", vehicleType);
            return true;
        }

        public static bool MarkAvailable(int spotId)
            => UpdateSpotStatus(spotId, "Available");

        public static void SeedSpotsIfEmpty(int lotId, int rows, int cols)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var countCmd = new OleDbCommand("SELECT COUNT(*) FROM ParkingSpots WHERE LotID=@id", conn);
                countCmd.Parameters.AddWithValue("@id", lotId);
                if ((int)countCmd.ExecuteScalar() > 0) return;
                for (int r = 0; r < rows; r++)
                    for (int c = 0; c < cols; c++)
                    {
                        string code = $"{(char)('A'+r)}{c+1:D2}";
                        using var ins = new OleDbCommand(
                            "INSERT INTO ParkingSpots (LotID, SpotCode, RowNum, ColNum, Status) VALUES (@lid,@code,@r,@c,'Available')", conn);
                        ins.Parameters.AddWithValue("@lid",  lotId);
                        ins.Parameters.AddWithValue("@code", code);
                        ins.Parameters.AddWithValue("@r",    r);
                        ins.Parameters.AddWithValue("@c",    c);
                        ins.ExecuteNonQuery();
                    }
            }
            catch (Exception ex) { MessageBox.Show("DB error (SeedSpots): " + ex.Message); }
        }

        public static bool AddSpot(int lotId, int rowNum, int colNum, string spotCode)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand(
                    "INSERT INTO ParkingSpots (LotID, SpotCode, RowNum, ColNum, Status) VALUES (@lid,@code,@r,@c,'Available')", conn);
                cmd.Parameters.AddWithValue("@lid",  lotId);
                cmd.Parameters.AddWithValue("@code", spotCode);
                cmd.Parameters.AddWithValue("@r",    rowNum);
                cmd.Parameters.AddWithValue("@c",    colNum);
                cmd.ExecuteNonQuery(); return true;
            }
            catch (Exception ex) { MessageBox.Show("DB error (AddSpot): " + ex.Message); return false; }
        }

        public static bool UpdateSpot(int spotId, string spotCode, string status)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand(
                    "UPDATE ParkingSpots SET SpotCode=@code, Status=@s WHERE SpotID=@id", conn);
                cmd.Parameters.AddWithValue("@code", spotCode);
                cmd.Parameters.AddWithValue("@s",    status);
                cmd.Parameters.AddWithValue("@id",   spotId);
                cmd.ExecuteNonQuery(); return true;
            }
            catch (Exception ex) { MessageBox.Show("DB error (UpdateSpot): " + ex.Message); return false; }
        }

        public static bool DeleteSpot(int spotId)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var c1 = new OleDbCommand("DELETE FROM ReservationHistory WHERE SpotID=@id", conn);
                c1.Parameters.AddWithValue("@id", spotId); c1.ExecuteNonQuery();
                using var c2 = new OleDbCommand("DELETE FROM ParkingSpots WHERE SpotID=@id", conn);
                c2.Parameters.AddWithValue("@id", spotId); c2.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex) { MessageBox.Show("DB error (DeleteSpot): " + ex.Message); return false; }
        }

        public static bool UpdateSpotStatus(int spotId, string status)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand("UPDATE ParkingSpots SET Status=@s WHERE SpotID=@id", conn);
                cmd.Parameters.AddWithValue("@s",  status);
                cmd.Parameters.AddWithValue("@id", spotId);
                cmd.ExecuteNonQuery(); return true;
            }
            catch (Exception ex) { MessageBox.Show("DB error (UpdateSpotStatus): " + ex.Message); return false; }
        }

        private static void UpdateLatestReservationForSpot(int spotId, string status, string vehicleType)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();

                using var findCmd = new OleDbCommand(
                    "SELECT TOP 1 ReservationID FROM ReservationHistory " +
                    "WHERE SpotID=@sid AND Status<>'Cancelled' AND Status<>'Completed' " +
                    "ORDER BY ReservationID DESC", conn);
                findCmd.Parameters.AddWithValue("@sid", spotId);

                object idObj = findCmd.ExecuteScalar();
                if (idObj == null || idObj == DBNull.Value)
                {
                    InsertOccupiedHistoryRow(conn, spotId, vehicleType);
                    return;
                }

                int reservationId = Convert.ToInt32(idObj);
                using var upCmd = new OleDbCommand(
                    "UPDATE ReservationHistory SET Status=@st, VehicleType=@vt WHERE ReservationID=@id", conn);
                upCmd.Parameters.AddWithValue("@st", status);
                upCmd.Parameters.AddWithValue("@vt", vehicleType ?? "");
                upCmd.Parameters.AddWithValue("@id", reservationId);
                upCmd.ExecuteNonQuery();
            }
            catch
            {
                // Keep parking flow working even if history sync fails.
            }
        }

        private static void InsertOccupiedHistoryRow(OleDbConnection conn, int spotId, string vehicleType)
        {
            int userId = Session.UserID > 0 ? Session.UserID : 1;
            string nowTime = DateTime.Now.ToString("HH:mm");

            using var insCmd = new OleDbCommand(
                "INSERT INTO ReservationHistory (SpotID, UserID, VehicleType, TimeStart, TimeEnd, ReservationDate, Status) " +
                "VALUES (@sid,@uid,@vt,@ts,@te,@rd,'Occupied')", conn);
            insCmd.Parameters.AddWithValue("@sid", spotId);
            insCmd.Parameters.AddWithValue("@uid", userId);
            insCmd.Parameters.AddWithValue("@vt", string.IsNullOrWhiteSpace(vehicleType) ? "Unknown" : vehicleType.Trim());
            insCmd.Parameters.AddWithValue("@ts", nowTime);
            insCmd.Parameters.AddWithValue("@te", "");
            insCmd.Parameters.AddWithValue("@rd", DateTime.Now.ToString("yyyy-MM-dd"));
            insCmd.ExecuteNonQuery();
        }

        //  BUILDINGS  (stored in Buildings table)
        public static DataTable GetAllBuildings()
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var adapter = new OleDbDataAdapter(
                    "SELECT BuildingID, Name, Abbreviation, Departments, Hours, ImageFile, " +
                    "Latitude, Longitude, BadgeBgColor, BadgeFgColor, FilterCategory, IsOpen " +
                    "FROM Buildings ORDER BY Name", conn);
                var dt = new DataTable(); adapter.Fill(dt); return dt;
            }
            catch (Exception ex) { MessageBox.Show("DB error (GetAllBuildings): " + ex.Message); return new DataTable(); }
        }

        public static bool AddBuilding(string name, string abbr, string departments, string hours,
                                       string imageFile, double lat, double lng,
                                       string filterCategory, bool isOpen)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand(
                    "INSERT INTO Buildings (Name, Abbreviation, Departments, Hours, ImageFile, " +
                    "Latitude, Longitude, FilterCategory, IsOpen) " +
                    "VALUES (@n,@a,@d,@h,@img,@la,@lo,@fc,@io)", conn);
                cmd.Parameters.AddWithValue("@n",   name);
                cmd.Parameters.AddWithValue("@a",   abbr);
                cmd.Parameters.AddWithValue("@d",   departments);
                cmd.Parameters.AddWithValue("@h",   hours);
                cmd.Parameters.AddWithValue("@img", imageFile);
                cmd.Parameters.AddWithValue("@la",  lat);
                cmd.Parameters.AddWithValue("@lo",  lng);
                cmd.Parameters.AddWithValue("@fc",  filterCategory);
                cmd.Parameters.AddWithValue("@io",  isOpen ? 1 : 0);
                cmd.ExecuteNonQuery(); return true;
            }
            catch (Exception ex) { MessageBox.Show("DB error (AddBuilding): " + ex.Message); return false; }
        }

        public static bool UpdateBuilding(int id, string name, string abbr, string departments,
                                          string hours, string imageFile, double lat, double lng,
                                          string filterCategory, bool isOpen)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand(
                    "UPDATE Buildings SET Name=@n, Abbreviation=@a, Departments=@d, Hours=@h, " +
                    "ImageFile=@img, Latitude=@la, Longitude=@lo, FilterCategory=@fc, IsOpen=@io " +
                    "WHERE BuildingID=@id", conn);
                cmd.Parameters.AddWithValue("@n",   name);
                cmd.Parameters.AddWithValue("@a",   abbr);
                cmd.Parameters.AddWithValue("@d",   departments);
                cmd.Parameters.AddWithValue("@h",   hours);
                cmd.Parameters.AddWithValue("@img", imageFile);
                cmd.Parameters.AddWithValue("@la",  lat);
                cmd.Parameters.AddWithValue("@lo",  lng);
                cmd.Parameters.AddWithValue("@fc",  filterCategory);
                cmd.Parameters.AddWithValue("@io",  isOpen ? 1 : 0);
                cmd.Parameters.AddWithValue("@id",  id);
                cmd.ExecuteNonQuery(); return true;
            }
            catch (Exception ex) { MessageBox.Show("DB error (UpdateBuilding): " + ex.Message); return false; }
        }

        public static bool DeleteBuilding(int id)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand("DELETE FROM Buildings WHERE BuildingID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery(); return true;
            }
            catch (Exception ex) { MessageBox.Show("DB error (DeleteBuilding): " + ex.Message); return false; }
        }

        //  FACILITIES  (stored in Facilities table)
        public static DataTable GetAllFacilities()
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var adapter = new OleDbDataAdapter(
                    "SELECT FacilityID, Name, Emoji, Category, Services, Hours, ImageFile, " +
                    "Latitude, Longitude, IsOpen FROM Facilities ORDER BY Name", conn);
                var dt = new DataTable(); adapter.Fill(dt); return dt;
            }
            catch (Exception ex) { MessageBox.Show("DB error (GetAllFacilities): " + ex.Message); return new DataTable(); }
        }

        public static bool AddFacility(string name, string emoji, string category, string services,
                                       string hours, string imageFile, double lat, double lng, bool isOpen)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand(
                    "INSERT INTO Facilities (Name, Emoji, Category, Services, Hours, ImageFile, " +
                    "Latitude, Longitude, IsOpen) VALUES (@n,@e,@c,@s,@h,@img,@la,@lo,@io)", conn);
                cmd.Parameters.AddWithValue("@n",   name);
                cmd.Parameters.AddWithValue("@e",   emoji);
                cmd.Parameters.AddWithValue("@c",   category);
                cmd.Parameters.AddWithValue("@s",   services);
                cmd.Parameters.AddWithValue("@h",   hours);
                cmd.Parameters.AddWithValue("@img", imageFile);
                cmd.Parameters.AddWithValue("@la",  lat);
                cmd.Parameters.AddWithValue("@lo",  lng);
                cmd.Parameters.AddWithValue("@io",  isOpen ? 1 : 0);
                cmd.ExecuteNonQuery(); return true;
            }
            catch (Exception ex) { MessageBox.Show("DB error (AddFacility): " + ex.Message); return false; }
        }

        public static bool UpdateFacility(int id, string name, string emoji, string category,
                                          string services, string hours, string imageFile,
                                          double lat, double lng, bool isOpen)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand(
                    "UPDATE Facilities SET Name=@n, Emoji=@e, Category=@c, Services=@s, Hours=@h, " +
                    "ImageFile=@img, Latitude=@la, Longitude=@lo, IsOpen=@io WHERE FacilityID=@id", conn);
                cmd.Parameters.AddWithValue("@n",   name);
                cmd.Parameters.AddWithValue("@e",   emoji);
                cmd.Parameters.AddWithValue("@c",   category);
                cmd.Parameters.AddWithValue("@s",   services);
                cmd.Parameters.AddWithValue("@h",   hours);
                cmd.Parameters.AddWithValue("@img", imageFile);
                cmd.Parameters.AddWithValue("@la",  lat);
                cmd.Parameters.AddWithValue("@lo",  lng);
                cmd.Parameters.AddWithValue("@io",  isOpen ? 1 : 0);
                cmd.Parameters.AddWithValue("@id",  id);
                cmd.ExecuteNonQuery(); return true;
            }
            catch (Exception ex) { MessageBox.Show("DB error (UpdateFacility): " + ex.Message); return false; }
        }

        public static bool DeleteFacility(int id)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand("DELETE FROM Facilities WHERE FacilityID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery(); return true;
            }
            catch (Exception ex) { MessageBox.Show("DB error (DeleteFacility): " + ex.Message); return false; }
        }

        //  RESERVATIONS
        public static bool AddReservation(int spotId, int userId, string vehicleType,
                                          string timeStart, string timeEnd)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand(
                    "INSERT INTO ReservationHistory (SpotID, UserID, VehicleType, TimeStart, TimeEnd, ReservationDate, Status) " +
                    "VALUES (@sid,@uid,@vt,@ts,@te,@rd,'Reserved')", conn);
                cmd.Parameters.AddWithValue("@sid", spotId);
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.Parameters.AddWithValue("@vt",  vehicleType);
                cmd.Parameters.AddWithValue("@ts",  timeStart);
                cmd.Parameters.AddWithValue("@te",  timeEnd);
                cmd.Parameters.AddWithValue("@rd",  DateTime.Now.ToString("yyyy-MM-dd"));
                cmd.ExecuteNonQuery();
                UpdateSpotStatus(spotId, "Reserved");
                return true;
            }
            catch (Exception ex) { MessageBox.Show("DB error (AddReservation): " + ex.Message); return false; }
        }

        public static DataTable GetReservationHistory()
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                const string sql =
                    "SELECT rh.ReservationID, u.FullName, pl.LotName, ps.SpotCode, " +
                    "       rh.VehicleType, rh.TimeStart, rh.TimeEnd, rh.ReservationDate, rh.Status " +
                    "FROM ((ReservationHistory rh " +
                    "  INNER JOIN Users u ON rh.UserID = u.UserID) " +
                    "  INNER JOIN ParkingSpots ps ON rh.SpotID = ps.SpotID) " +
                    "  INNER JOIN ParkingLots pl ON ps.LotID = pl.LotID " +
                    "ORDER BY rh.ReservationDate DESC, rh.ReservationID DESC";
                using var adapter = new OleDbDataAdapter(sql, conn);
                var dt = new DataTable(); adapter.Fill(dt); return dt;
            }
            catch (Exception ex) { MessageBox.Show("DB error (GetReservationHistory): " + ex.Message); return new DataTable(); }
        }

        public static bool EnsureDemoAnalyticsHistory(int minimumRows = 220, int rowsToAdd = 280)
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();

                using var countCmd = new OleDbCommand("SELECT COUNT(*) FROM ReservationHistory", conn);
                int existing = Convert.ToInt32(countCmd.ExecuteScalar() ?? 0);
                if (existing >= minimumRows) return false;

                var spotIds = new List<int>();
                using (var spotsCmd = new OleDbCommand("SELECT SpotID FROM ParkingSpots", conn))
                using (var rdr = spotsCmd.ExecuteReader())
                {
                    while (rdr != null && rdr.Read())
                        spotIds.Add(Convert.ToInt32(rdr["SpotID"]));
                }
                if (spotIds.Count == 0) return false;

                var userIds = new List<int>();
                using (var usersCmd = new OleDbCommand("SELECT UserID FROM Users", conn))
                using (var rdr = usersCmd.ExecuteReader())
                {
                    while (rdr != null && rdr.Read())
                        userIds.Add(Convert.ToInt32(rdr["UserID"]));
                }
                if (userIds.Count == 0) return false;

                string[] vehicles = { "Car", "Motorcycle", "SUV / Van", "Truck", "Bicycle", "Other" };
                var rng = new Random();

                int toCreate = rowsToAdd;
                for (int i = 0; i < toCreate; i++)
                {
                    int spotId = spotIds[rng.Next(spotIds.Count)];
                    int userId = userIds[rng.Next(userIds.Count)];
                    string vehicle = vehicles[rng.Next(vehicles.Length)];

                    int dayOffset = rng.Next(1, 91); // last 90 days
                    DateTime date = DateTime.Today.AddDays(-dayOffset);

                    int startHour = rng.Next(6, 20); // 6:00 to 19:59
                    int startMinute = rng.Next(0, 2) == 0 ? 0 : 30;
                    int durationMinutes = (rng.Next(1, 5)) * 30; // 30/60/90/120 mins
                    var start = new DateTime(date.Year, date.Month, date.Day, startHour, startMinute, 0);
                    var end = start.AddMinutes(durationMinutes);

                    using var ins = new OleDbCommand(
                        "INSERT INTO ReservationHistory (SpotID, UserID, VehicleType, TimeStart, TimeEnd, ReservationDate, Status) " +
                        "VALUES (@sid,@uid,@vt,@ts,@te,@rd,'Occupied')", conn);
                    ins.Parameters.AddWithValue("@sid", spotId);
                    ins.Parameters.AddWithValue("@uid", userId);
                    ins.Parameters.AddWithValue("@vt", vehicle);
                    ins.Parameters.AddWithValue("@ts", start.ToString("HH:mm"));
                    ins.Parameters.AddWithValue("@te", end.ToString("HH:mm"));
                    ins.Parameters.AddWithValue("@rd", date.ToString("yyyy-MM-dd"));
                    ins.ExecuteNonQuery();
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB error (EnsureDemoAnalyticsHistory): " + ex.Message);
                return false;
            }
        }

        public static DataTable GetReservationsByUser(int userId)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                const string sql =
                    "SELECT rh.ReservationID, pl.LotName, ps.SpotCode, " +
                    "       rh.VehicleType, rh.TimeStart, rh.TimeEnd, rh.ReservationDate, rh.Status " +
                    "FROM ((ReservationHistory rh " +
                    "  INNER JOIN ParkingSpots ps ON rh.SpotID = ps.SpotID) " +
                    "  INNER JOIN ParkingLots pl ON ps.LotID = pl.LotID) " +
                    "WHERE rh.UserID = @uid ORDER BY rh.ReservationDate DESC";
                using var cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@uid", userId);
                using var adapter = new OleDbDataAdapter(cmd);
                var dt = new DataTable(); adapter.Fill(dt); return dt;
            }
            catch (Exception ex) { MessageBox.Show("DB error (GetReservationsByUser): " + ex.Message); return new DataTable(); }
        }

        public static bool CancelReservation(int reservationId, int spotId)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand(
                    "UPDATE ReservationHistory SET Status='Cancelled' WHERE ReservationID=@id", conn);
                cmd.Parameters.AddWithValue("@id", reservationId);
                cmd.ExecuteNonQuery();
                UpdateSpotStatus(spotId, "Available");
                return true;
            }
            catch (Exception ex) { MessageBox.Show("DB error (CancelReservation): " + ex.Message); return false; }
        }

        // RELEASE HELPERS
        public static DataRow GetActiveReservationByUser(int userId)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                const string sql =
                    "SELECT TOP 1 rh.ReservationID, rh.SpotID, ps.SpotCode, pl.LotName, rh.TimeStart, rh.TimeEnd " +
                    "FROM ((ReservationHistory rh " +
                    "  INNER JOIN ParkingSpots ps ON rh.SpotID = ps.SpotID) " +
                    "  INNER JOIN ParkingLots pl ON ps.LotID = pl.LotID) " +
                    "WHERE rh.UserID=@uid AND rh.Status='Reserved' AND rh.ReservationDate=@today " +
                    "ORDER BY rh.ReservationID DESC";
                using var cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@uid",   userId);
                cmd.Parameters.AddWithValue("@today", DateTime.Now.ToString("yyyy-MM-dd"));
                using var adapter = new OleDbDataAdapter(cmd);
                var dt = new DataTable(); adapter.Fill(dt);
                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
            catch (Exception ex) { MessageBox.Show("DB error (GetActiveReservationByUser): " + ex.Message); return null; }
        }

        public static DataTable GetExpiredActiveReservations()
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand(
                    "SELECT rh.ReservationID, rh.SpotID, rh.TimeEnd FROM ReservationHistory rh " +
                    "WHERE rh.Status='Reserved' AND rh.ReservationDate=@today", conn);
                cmd.Parameters.AddWithValue("@today", DateTime.Now.ToString("yyyy-MM-dd"));
                using var adapter = new OleDbDataAdapter(cmd);
                var all = new DataTable(); adapter.Fill(all);

                var expired = new DataTable();
                expired.Columns.Add("ReservationID", typeof(int));
                expired.Columns.Add("SpotID",        typeof(int));

                var now = DateTime.Now;
                foreach (DataRow row in all.Rows)
                {
                    string endStr = row["TimeEnd"].ToString().Trim();
                    if (DateTime.TryParse(endStr, out DateTime endTime))
                    {
                        var endToday = new DateTime(now.Year, now.Month, now.Day, endTime.Hour, endTime.Minute, 0);
                        if (now >= endToday)
                            expired.Rows.Add(Convert.ToInt32(row["ReservationID"]), Convert.ToInt32(row["SpotID"]));
                    }
                }
                return expired;
            }
            catch (Exception ex) { MessageBox.Show("DB error (GetExpiredActiveReservations): " + ex.Message); return new DataTable(); }
        }

        public static DataRow GetActiveReservationForSpot(int spotId)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand(
                    "SELECT TOP 1 rh.ReservationID, rh.SpotID FROM ReservationHistory rh " +
                    "WHERE rh.SpotID=@sid AND rh.Status='Reserved' ORDER BY rh.ReservationID DESC", conn);
                cmd.Parameters.AddWithValue("@sid", spotId);
                using var adapter = new OleDbDataAdapter(cmd);
                var dt = new DataTable(); adapter.Fill(dt);
                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
            catch (Exception ex) { MessageBox.Show("DB error (GetActiveReservationForSpot): " + ex.Message); return null; }
        }

        public static bool ReleaseReservation(int reservationId, int spotId)
        {
            try
            {
                using var conn = GetConnection(); conn.Open();
                using var cmd = new OleDbCommand(
                    "UPDATE ReservationHistory SET Status='Completed' WHERE ReservationID=@id", conn);
                cmd.Parameters.AddWithValue("@id", reservationId);
                cmd.ExecuteNonQuery();
                UpdateSpotStatus(spotId, "Available");
                return true;
            }
            catch (Exception ex) { MessageBox.Show("DB error (ReleaseReservation): " + ex.Message); return false; }
        }
    }
}
