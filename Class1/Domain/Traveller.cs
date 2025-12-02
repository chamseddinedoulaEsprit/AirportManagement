using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.applicationCore.Domain
{
    public class Traveller:Passenger
    {
        public string HealthInformation { get; set; }
        public string Nationality {  get; set; }

        public override string ToString()
        {
            return base.ToString()+ "nationality"+ this.Nationality;
        }
        public override void PassengerType()
        {
            base.PassengerType();
            Console.WriteLine("i am traveller");
        }
    }
}
