using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AM.applicationCore.Domain
{
    public class Passenger
    {
        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date, ErrorMessage = "Veuillez entrer une date valide.")]
        public DateTime BirthDate { get; set; }

        [EmailAddress(ErrorMessage = "L'adresse email n'est pas valide.")]
        public string EmailAddress { get; set; }

        [MinLength(3, ErrorMessage = "Le prénom doit contenir au moins 3 caractères.")]
        [MaxLength(25, ErrorMessage = "Le prénom ne doit pas dépasser 25 caractères.")]
        public string FirstName { get; set; }

        public int Id { get; set; }

        public string LastName { get; set; }

        [StringLength(7, ErrorMessage = "Le numéro de passeport doit contenir exactement 7 caractères.")]
        public string PassportNumber { get; set; }

        [RegularExpression(@"^\d{8}$", ErrorMessage = "Le numéro de téléphone doit contenir exactement 8 chiffres.")]
        public string TelNumber { get; set; }

        public override string ToString()
        {
            return "passenger name: " + this.FirstName + " last name: " + this.LastName
                + " passenger passport number: " + this.PassportNumber;
        }

        public bool CheckProfile(string firstname, string lastname, string email = null)
        {
            if (email == null)
                return this.FirstName == firstname && this.LastName == lastname;
            else
                return this.FirstName == firstname && this.LastName == lastname && this.EmailAddress == email;
        }

        public virtual void PassengerType()
        {
            Console.WriteLine("I am a passenger");
        }
    }
}
