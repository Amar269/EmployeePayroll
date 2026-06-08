using DataBaseLayer.Context;
using DataBaseLayer.Interface;
using ModelLayer.DTO;
using ModelLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseLayer.Repository
{
    public class EmployeeDAL : IEmployeeDAL
    {
        private readonly EmployeeDbcontext _dbContext;

        public EmployeeDAL(EmployeeDbcontext dbContext)
        {
            _dbContext = dbContext;
        }



        public EmployeeResponse AddEmployee(Employee employee)
        {
            _dbContext.Employees.Add(employee);
            _dbContext.SaveChanges();
            return new EmployeeResponse
            {
                EmpId = employee.EmpId,
                EmpName = employee.EmpName,
                DeptName = employee.DeptName,
                Salary = employee.Salary,
                Email = employee.Email,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };



        }

        public bool DeleteEmployee(int empId)
        {
            var employee = _dbContext.Employees.FirstOrDefault(e => e.EmpId == empId);

            if (employee == null)
            {
                return false;
            }

            _dbContext.Employees.Remove(employee);
            _dbContext.SaveChanges();

            return true;
        }

        public EmployeeResponse GetEmployeeById(int empId)
        {
            var employee = _dbContext.Employees
        .FirstOrDefault(e => e.EmpId == empId);

            if (employee == null)
            {
                return null;
            }

            return new EmployeeResponse
            {
                EmpId = employee.EmpId,
                EmpName = employee.EmpName,
                DeptName = employee.DeptName,
                Salary = employee.Salary,
                Email = employee.Email,
                CreatedAt = employee.CreatedAt,
                UpdatedAt = employee.UpdatedAt
            };
        }

        public EmployeeResponse UpdateEmployee(int empId, Employee employee)
        {
            var existingEmployee = _dbContext.Employees
        .FirstOrDefault(e => e.EmpId == empId);

            if (existingEmployee == null)
            {
                return null;
            }

            existingEmployee.EmpName = employee.EmpName;
            existingEmployee.DeptName = employee.DeptName;
            existingEmployee.Salary = employee.Salary;
            existingEmployee.Email = employee.Email;
            existingEmployee.UpdatedAt = DateTime.Now;

            _dbContext.SaveChanges();

            return new EmployeeResponse
            {
                EmpId = existingEmployee.EmpId,
                EmpName = existingEmployee.EmpName,
                DeptName = existingEmployee.DeptName,
                Salary = existingEmployee.Salary,
                Email = existingEmployee.Email,
                CreatedAt = existingEmployee.CreatedAt,
                UpdatedAt = existingEmployee.UpdatedAt
            };
        }

        List<EmployeeResponse> IEmployeeDAL.GetAllEmployees()
        {

            return _dbContext.Employees.Select
            (e => new EmployeeResponse
            {
                EmpId = e.EmpId,
                EmpName = e.EmpName,
                DeptName = e.DeptName,
                Salary = e.Salary,
                Email = e.Email
            }).ToList();
        }
    }
}
