using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Route
    {
        public long RouteId { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public bool IsActive { get; set; }
        public int TravelTime { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
        public Route()
        {
        }
        public Route(long routeId, string origin, string destination)
        {
            RouteId = routeId;
            Origin = origin;
            Destination = destination;
        }
    }
}
