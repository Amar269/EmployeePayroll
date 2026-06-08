using ModelLayer.DTO;
using ModelLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Interface
{
    public interface IEmployeeBLL
    {
        EmployeeResponse AddEmployee(CreateEmployeeRequest request);
        List<EmployeeResponse> GetAllEmployees();

        EmployeeResponse GetEmployeeById(int empId);

        EmployeeResponse UpdateEmployee(int empId, UpdateEmployeeRequest request);

        bool DeleteEmployee(int empId);
    }


}
