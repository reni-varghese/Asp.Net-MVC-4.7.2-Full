using EmployeeService.Web.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EmployeeService.Web.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeApiService _service;

        public EmployeeController(IEmployeeApiService service)
        {
            _service = service;

        }
        // GET: Employee
        public ActionResult Index()
        {
            var result= _service.GetAll();
            return View();
        }
    }
}