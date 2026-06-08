using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer.DTO
{
    public class EmployeeResponse
    {

        [Key]
        public int EmpId { get; set; }

        public string EmpName { get; set; }

        public string DeptName { get; set; }

        public decimal Salary { get; set; }

        public string Email { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
