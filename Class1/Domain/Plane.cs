using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AM.applicationCore.Domain
{
    public enum PlaneType
    {
        Boeing,
        Airbus
    }

    public class Plane
    {
        [Range(0, int.MaxValue, ErrorMessage = "La capacité doit être un entier positif.")]
        public int Capacity { get; set; }

        [DataType(DataType.Date)]
        public DateTime ManfactureDate { get; set; }

        public int planeId { get; set; }

        public PlaneType PlaneType { get; set; }

        public ICollection<Flight> Flights { get; set; }

        public override string ToString()
        {
            return "plane n° :" + this.planeId
                + " capacity :" + this.Capacity;
        }
    }
}
