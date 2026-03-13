
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace StudentPortal.ViewModels 
{
    public class DeptStudentReportViewModel
    {
      
        public string DepartmentName { get; set; }

   
        public string DepartmentState { get; set; }

     
        public List<SelectListItem> OldStudentsDropdown { get; set; }

       
        public DeptStudentReportViewModel()
        {
            DepartmentName = string.Empty;
            DepartmentState = string.Empty;
            OldStudentsDropdown = new List<SelectListItem>();
        }
    }
}
