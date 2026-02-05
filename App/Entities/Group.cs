using System.ComponentModel.DataAnnotations;

namespace App
{
    public class Group
    {
        public int Id { get; set; }

        [MaxLength(10)]
        public string Name { get; set; }

        public List<Student> Students { get; set; }
    }
}