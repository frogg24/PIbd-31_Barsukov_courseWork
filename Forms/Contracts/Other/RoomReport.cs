using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.Other
{
    public class RoomReport
    {
        public int RoomId { get; set; }
        public List<SignatureDto> signs { get; set; } = new();
        public int RoomNumber { get; set; }
        public int BuildingNumber { get; set; }
        public DateTime date { get; set; }
        public int Type { get; set; }
        public DateTime? dateEnd { get; set; }
        public string? FontStyle { get; set; }
        public string? FontSize { get; set; }
    }

    public class SignatureDto
    {
        public SignatureDto(string position, string name)
        {
            Position=position;
            Name=name;
        }

        public string Position { get; set; }

        public string Name { get; set; }
    }
}
