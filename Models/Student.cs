using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreMigration.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        [Required]
        public string SName { get; set; }=string.Empty;
        [Required]
        public string SEmail { get; set; }=string.Empty;

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
