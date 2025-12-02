using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AM.applicationCore.Domain
{
    public class Staff : Passenger
    {
        public DateTime EmployementDate { get; set; }
        public string Function { get; set; }

        [DataType(DataType.Currency, ErrorMessage = "Le salaire doit être une valeur monétaire.")]
        public double Salary { get; set; }

        public override string ToString()
        {
            return base.ToString() + " employement date " + this.EmployementDate;
        }

        public override void PassengerType()
        {
            base.PassengerType();
            Console.WriteLine("I am staff");
        }
    }
}
