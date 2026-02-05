using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App
{
    public class StudentPassport
    {
        public int Id { get; set; }
        [MaxLength(9)]
        public string Number { get; set; }

        [ForeignKey(nameof(App.Student))]
        public int StudentId { get; set; }
        public Student Student { get; set; }
    }
}
