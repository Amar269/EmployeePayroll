using BusinessLayer.Interface;
using DataBaseLayer.Interface;
using ModelLayer.DTO;
using ModelLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services
{
    public class EmployeeBLL : IEmployeeBLL
    {

        private readonly IEmployeeDAL _employeeDAL;

        public EmployeeBLL(IEmployeeDAL employeeDAL)
        {
            _employeeDAL = employeeDAL;
        }

        public EmployeeResponse AddEmployee(CreateEmployeeRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.EmpName))
            {
                throw new Exception("Employee Name cannot be empty");
            }

            Employee employee = new Employee()
            {
                EmpName = request.EmpName,
                DeptName = request.DeptName,
                Salary = request.Salary,
                Email = request.Email,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
            };

            return _employeeDAL.AddEmployee(employee);

        }

        public bool DeleteEmployee(int empId)
        {
            if (empId <= 0)
            {
                throw new Exception("Invalid Employee Id");
            }

            bool result = _employeeDAL.DeleteEmployee(empId);

            if (!result)
            {
                throw new Exception("Employee Not Found");
            }

            return result;
        }

        public List<EmployeeResponse> GetAllEmployees()
        {
            return _employeeDAL.GetAllEmployees();
        }

        public EmployeeResponse GetEmployeeById(int empId)
        {
            if (empId <= 0)
            {
                throw new Exception("Invalid Employee Id");
            }

            var employee = _employeeDAL.GetEmployeeById(empId);

            if (employee == null)
            {
                throw new Exception("Employee Not Found");
            }

            return employee;
        }

        public EmployeeResponse UpdateEmployee(int empId, UpdateEmployeeRequest request)
        {
            if (empId <= 0)
            {
                throw new Exception("Invalid Employee Id");
            }

            Employee employee = new Employee()
            {
                EmpName = request.EmpName,
                DeptName = request.DeptName,
                Salary = request.Salary,
                Email = request.Email
            };

            var result = _employeeDAL.UpdateEmployee(empId, employee);

            if (result == null)
            {
                throw new Exception("Employee Not Found");
            }

            return result;
        }
    }
}
