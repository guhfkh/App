using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App
{
    
    public class Department
    {
        public int Id { get; set; }
        [MaxLength(50)]
        public string Name { get; set; }

        [ForeignKey(nameof(App.Subject))]
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }
    }
}
