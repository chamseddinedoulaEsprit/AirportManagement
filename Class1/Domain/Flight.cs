using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace AM.applicationCore.Domain
{
    public class Flight
    {
        public string airlin { get; set; }
        public string Departure { get; set; }
        public string Destination { get; set; }
        public DateTime EffectiveArrival { get; set; }
        public int EstimationDuration { get; set; }
        public DateTime FlightDate { get; set; }

        public int FlightId { get; set; }

        [ForeignKey("MyPlane")]
        public int PlaneId { get; set; }

        public Plane MyPlane { get; set; }

        public ICollection<Passenger> Passengers { get; set; }

        public override string ToString()
        {
            return "flight destination : " + this.Destination
                + " estimated duration : " + this.EstimationDuration;
        }
    }
}
