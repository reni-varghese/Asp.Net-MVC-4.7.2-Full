using EmployeeService.Models.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeService.Web.Service
{
    public interface IEmployeeApiService
    {
        Task<List<EmployeeDto>> GetAll();
        Task<EmployeeDto> GetById(int id);
        Task<EmployeeDto> AddEmployee(EmployeeDto employee);
        Task<EmployeeDto> UpdateEmployee(int id, EmployeeDto employee);
        Task<EmployeeDto> DeleteEmployee(int id);
    }
}
