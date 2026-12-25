using Fleet.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet.Application.DTOs.Vehicles
{
    public class VehicleQueryParameters
    {
        public string? Search { get; set; }

        public VehicleType? Type { get; set; }

        public VehicleStatus? Status { get; set; }

        public string? Brand { get; set; }

        public int? ProductionYear { get; set; }

        public string SortBy { get; set; } = "registrationNumber";

        public bool Descending { get; set; } = false;

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
