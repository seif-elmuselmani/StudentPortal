using System.ComponentModel.DataAnnotations.Schema;

namespace StudentPortal.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public string? Name { get; set; }

    
        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }
        public string? Address { get; set; }

        [ForeignKey("Course")]
        public int CourseId { get; set; }

        [ForeignKey("Department")]
        public int DepartmentId { get; set; }

        public virtual Course? Course { get; set; }
        public virtual Department? Department { get; set; }
    }
}
