using BusinessLayer.Interface;
using Microsoft.AspNetCore.Mvc;
using ModelLayer.DTO;

namespace EmployeePayroll.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeControllers : ControllerBase
    {
        private readonly IEmployeeBLL _employeeBLL;


        public EmployeeControllers(IEmployeeBLL employeeBLL)
        {
            _employeeBLL = employeeBLL;
        }

       
        
        [HttpPost("Create")]
        public IActionResult CreateEmployee(CreateEmployeeRequest request)
        {
            try
            {
                var result = _employeeBLL.AddEmployee(request);
                return Ok(new
                {
                    Success = true,
                    Message = "Employee Created Successfully",
                    Data = result
                });
            
            }
            catch(Exception ex)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = ex.Message
                });

            }


           

        }

        [HttpGet("GetAll")]
        public IActionResult GetAllEmployees()
        {
            var result = _employeeBLL.GetAllEmployees();

            return Ok(new
            {
                Success = true,
                Message = "Employees Fetched Successfully",
                Data = result
            });
        }



        [HttpGet("GetById")]
        public IActionResult GetEmployeeById(int empId)
        {
            try
            {
                var result = _employeeBLL.GetEmployeeById(empId);

                return Ok(new
                {
                    Success = true,
                    Message = "Employee Found",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Success = false
                    
                });
            }
        }


        [HttpPut("Update")]
        public IActionResult UpdateEmployee(int empId, UpdateEmployeeRequest request)
        {
            try
            {
                var result = _employeeBLL.UpdateEmployee(empId, request);

                return Ok(new
                {
                    Success = true,
                    Message = "Employee Updated Successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Success = false
       
                });
            }
        }

        [HttpDelete("Delete")]
        public IActionResult DeleteEmployee(int empId)
        {
            try
            {
                var result = _employeeBLL.DeleteEmployee(empId);

                return Ok(new
                {
                    Success = true,
                    Message = "Employee Deleted Successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Success = false
             
                });
            }
        }

    }
}


