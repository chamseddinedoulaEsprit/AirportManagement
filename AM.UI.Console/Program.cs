// See https://aka.ms/new-console-template for more information
using AM.applicationCore.Domain;
using AM.applicationCore.Services;

Console.WriteLine("Hello, Madame!");
Plane plane1 = new Plane();
plane1.Capacity = 10;
//plane1.ManfactureDate= DateTime.Now;
plane1.ManfactureDate = new DateTime(2025, 11, 11);
plane1.PlaneType = PlaneType.Boeing;
plane1.planeId = 1;
Console.WriteLine(plane1.ToString());

Plane plane2 = new Plane
{
    Capacity = 10,
    planeId = 2,
    
};
Console.WriteLine(plane2.ToString());
Passenger passenger1 = new Passenger
{
    FirstName = "imen",
    LastName = "dridi",
    EmailAddress = "imen@esprit.tn"
};

Console.WriteLine("Avant :" + passenger1.ToString());
passenger1.UpperFullName();
Console.WriteLine("Aprés :" + passenger1.ToString());
//Console.WriteLine(passenger1.CheckProfile("Imen", "Dridi"));
//Console.WriteLine(passenger1.CheckProfile("Imen", "Dridi", "imen@esprit.tn"));



Staff staff1 = new Staff { };
Traveller traveller1 = new Traveller { };
Console.WriteLine("passenger");
passenger1.PassengerType();
Console.WriteLine("traveller");
traveller1.PassengerType();

FlightMethods fm = new FlightMethods { Flights = TestData.listFlights };
Console.WriteLine("***method GetFlightDates***");
foreach (var item in fm.GetFlightDates("Paris"))
{
    Console.WriteLine("date" +item.ToString());
}

Console.WriteLine("***methode GetFlights***");
fm.GetFlights("Destination", "Paris");

Console.WriteLine("*******methode Flights details *********");
fm.ShowFlightDetails(TestData.Airbusplane);

Console.WriteLine("*******Delegué Flights details *********");
fm.FlightDetailsDel(TestData.Airbusplane);

Console.WriteLine("******methode ShowFlightDetails*********");
int count = fm.ProgrammedFlightNumber(new DateTime(2022, 1, 1));
Console.WriteLine(count);


Console.WriteLine("*********methode AverageDuratio**********");
Console.WriteLine(fm.DurationAverage("Paris"));
Console.WriteLine("*********delegué AverageDuratio**********");
Console.WriteLine(fm.DurationAverageDel("Paris"));

Console.WriteLine("******methode OrderDurationFlights********");
var ordered = fm.OrderDurationFlights();
foreach (var item in ordered)
    { Console.WriteLine(item.ToString()); }

Console.WriteLine("******methode Senior Travellers ********");
var seniors = fm.SeniorTravellers(TestData.flight1);
foreach (var item in seniors)
{ Console.WriteLine(item.ToString()); }

Console.WriteLine("******methode DestinationGroupedFlights ********");
foreach (var item in fm.DestinationGroupedFlights())
    { Console.WriteLine("Destination " + item.Key);
        foreach (var g in item)
        { Console.WriteLine("decollage"+g.FlightDate); }
     }


