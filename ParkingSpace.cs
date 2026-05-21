using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Campus_Guide_Menu
{
    internal class ParkingSpace
    {
        public int Id { get; set; }
        public string Location { get; set; }
        public string Status { get; set; } // "Available" or "Occupied"
    }
}
