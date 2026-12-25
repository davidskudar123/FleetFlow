using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet.Application.DTOs.VehicleDocuments
{
    public class ExpiringDocumentQuery
    {
        public int Days { get; set; } = 30;

        public bool IncludeExpired { get; set; } = true;
    }
}
