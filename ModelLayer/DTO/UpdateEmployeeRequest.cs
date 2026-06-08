using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer.DTO
{
    public class UpdateEmployeeRequest
    {
        public string EmpName { get; set; }

        public string DeptName { get; set; }

        public decimal Salary { get; set; }

        public string Email { get; set; }



    }
}
