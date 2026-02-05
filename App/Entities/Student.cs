using System.ComponentModel.DataAnnotations;

namespace App
{
    public class Student
    {
        public int Id { get; set; }

        [MaxLength(50)]
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public DateTime BirthDate { get; set; }
        public DateTime RegistrationDT { get; set; }
        public AttendanceForm AttendanceForm { get; set; }
        public decimal? Scholarship { get; set; }

        public int GroupId { get; set; }
        public Group Group { get; set; }

        public StudentPassport Passport { get; set; }

        public override string ToString()
        {
            return $"{Id}. {LastName} {FirstName}. {Email}. {BirthDate:d}";
        }
    }
    public enum AttendanceForm 
    {
        Offline, Online, Hybrid
    }
}
