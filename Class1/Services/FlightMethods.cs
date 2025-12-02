using AM.applicationCore.Domain;
using AM.applicationCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.applicationCore.Services
{
    public class FlightMethods : IFlightMethods
    {
        public List<Flight> Flights { get; set; }
        = new List<Flight> { };

        public IList<IGrouping <string, Flight>> DestinationGroupedFlights()
        {
            var req = from f in Flights
                      group f by f.Destination;
            return req.ToList();
        }
        public Action<Plane> FlightDetailsDel;
        public Func<string, double> DurationAverageDel;
        public FlightMethods() 
        {
            FlightDetailsDel = p => {  
                var req = from f in Flights
                          where f.MyPlane == p
                          select f;
                foreach (var f in req)
                    Console.WriteLine("destination" + f.Destination + "date" + f.FlightDate);
            };
            DurationAverageDel = d=> {
                return (from f in Flights
                        where f.Destination == d
                        select f.EstimationDuration).Average();
            };
        }
        public double DurationAverage(string destination)
        {
            return (from f in Flights
                    where f.Destination == destination
                    select f.EstimationDuration).Average();
        }

        public List<DateTime> GetFlightDates(string destination)
        {
            List<DateTime> dates = new List<DateTime>();
            //for (int i =0; i <Flights.Count; i++)
            //{
            //    if (Flights[i].Destination == destination)
            //        dates.Add(Flights[i].FlightDate);
            //}

            //foreach (var flight in Flights)
            //{
            //    if (flight.Destination == destination)
            //        dates.Add(flight.FlightDate);
            //}
            //return dates;ù
            var reqLambda = Flights.Where(f => f.Destination == destination).Select(f => f.FlightDate);
            return reqLambda.ToList();
        }

        public void GetFlights(string filterType, string filterValue)
        {
            switch (filterType)
            {
                case "Destination":
                    foreach (var flight in Flights)
                    {
                        if (flight.Destination == filterValue)
                        {
                            Console.WriteLine(flight.ToString());
                        }
                    }
                    break;
                case "EstimationDuration":
                    foreach (var flight in Flights)
                    {
                        if (flight.EstimationDuration == double.Parse(filterValue))
                            Console.WriteLine(flight.ToString());
                    }
                    break;
            }
        }

        public List<Flight> OrderDurationFlights()
        {
            //return (from f in Flights orderby f.EstimationDuration descending
            //        select f).ToList();
            return (Flights.OrderByDescending(f=>f.EstimationDuration).ToList());
        }

        public int ProgrammedFlightNumber(DateTime startDate)
        {
            //var req= from f in Flights
            //         where f.FlightDate>startDate &&
            //         f.FlightDate < startDate.AddDays(7)
            //         select f;
            //return req.Count();
            return (Flights.Where(f => f.FlightDate >= startDate && f.FlightDate<= startDate.AddDays(7))).Count();
        }

        public List<Traveller> SeniorTravellers(Flight flight)
        {
            //return ( from p in flight.Passengers
            //         where p is Traveller
            //         orderby p.BirthDate ascending
            //         select (Traveller)p)
            //         .Take(3).ToList();
            return (flight.Passengers.OfType<Traveller>().OrderBy(p => p.BirthDate).Take(3)).ToList();
        }

        public void ShowFlightDetails(Plane plane)
        {
            //var req = from f in Flights
            //          where f.MyPlane==plane
            //          select f;
            //foreach (var f in req)
            //    Console.WriteLine("destination"+f.Destination + "date"+ f.FlightDate);
            var reqLambda = Flights.Where(f => f.MyPlane == plane);
            foreach (var f in reqLambda)
                Console.WriteLine("destination" + f.Destination + "date" + f.FlightDate);
        }

    }
}
