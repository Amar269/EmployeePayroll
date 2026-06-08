using ModelLayer.DTO;
using ModelLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseLayer.Interface
{
    public interface IEmployeeDAL
    {
        EmployeeResponse AddEmployee(Employee employee);

        List<EmployeeResponse> GetAllEmployees();

        EmployeeResponse GetEmployeeById(int empId);


        EmployeeResponse UpdateEmployee(int empId, Employee employee);

        bool DeleteEmployee(int empId);



    }
}
