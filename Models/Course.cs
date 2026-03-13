using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentPortal.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int MinDegree { get; set; }

 
        [ForeignKey("Department")]
        public int DepartmentId { get; set; }

        public virtual Department? Department { get; set; }

       
        public virtual List<Teacher>? Teachers { get; set; } = new List<Teacher>();

        public virtual List<StuCrsRes> StuCrsRes { get; set; } = new List<StuCrsRes>();
    }
}
