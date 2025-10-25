using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentAccounting.Core.Entities
{
    public class Location
    {
        public int Id { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<Equipment> Equipment { get; set; } = new();
    }
}
