using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Campus_Guide_Menu
{
    internal class ParkingService
    {
        private string filePath = "parking_data.csv";

        public List<ParkingSpace> Load()
        {
            var list = new List<ParkingSpace>();

            if (!File.Exists(filePath))
                return list;

            var lines = File.ReadAllLines(filePath);

            foreach (var line in lines)
            {
                var parts = line.Split(',');

                list.Add(new ParkingSpace
                {
                    Id = int.Parse(parts[0]),
                    Location = parts[1],
                    Status = parts[2]
                });
            }

            return list;
        }

        public void Save(List<ParkingSpace> spaces)
        {
            var lines = spaces.Select(s =>
                $"{s.Id},{s.Location},{s.Status}");

            File.WriteAllLines(filePath, lines);
        }

        public void Reserve(int id)
        {
            var spaces = Load();
            var space = spaces.FirstOrDefault(s => s.Id == id);

            if (space != null && space.Status == "Available")
                space.Status = "Occupied";

            Save(spaces);
        }

        public void Release(int id)
        {
            var spaces = Load();
            var space = spaces.FirstOrDefault(s => s.Id == id);

            if (space != null && space.Status == "Occupied")
                space.Status = "Available";

            Save(spaces);
        }
    }
}
