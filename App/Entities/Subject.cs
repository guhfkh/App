using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App
{
    public class Subject
    {
        public int Id { get; set; }
        [MaxLength(50)]
        public string Name { get; set; }
        public string? Description { get; set; }

        [ForeignKey(nameof(App.Teacher))]
        public List<Teacher> Teachers { get; set; }

        [ForeignKey(nameof(App.Department))]
        public List<Department> Departments { get; set; }
    }
}