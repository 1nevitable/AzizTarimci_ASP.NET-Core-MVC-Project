using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppCoreMVCCodeFirst._24._03._2023_22.Models;

namespace WebAppCoreMVCCodeFirst._24._03._2023_22.Controllers
{
    public class DepartmentController : Controller
    {
        Context c = new Context();

        public IActionResult Index()
        {
            var values = c.Departments.ToList();

            return View(values);
        }
        [HttpGet]
        public IActionResult newDepartment()
        {
            return View();
        }
        
        [HttpPost]
        public IActionResult newDepartment(Department d)
        {
            c.Departments.Add(d);
            c.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult removeDepartment(int id)
        {
            var dept = c.Departments.Find(id);
            if (dept == null)
            {
                return RedirectToAction("Index");
            }
            else {
                
                c.Departments.Remove(dept);
                c.SaveChanges();
                return RedirectToAction("Index");
            }
            
        }
        public IActionResult updateDepartment(int id)
        {
            var dept = c.Departments.Find(id);
            return View("updateDepartment", dept);
        }
           public IActionResult updateSaveDepartment(Department d)
        {
            var dept = c.Departments.Find(d.DeptID);
            dept.DeptName = d.DeptName;
            c.SaveChanges();

            return RedirectToAction("Index");
        }
        public IActionResult departmentDetails(int id)
        {
            var department = c.Departments.Find(id);

            if (department != null)
            {
                ViewBag.DepartmentName = department.DeptName;
            }

            var students = c.Students
                .Include(x => x.Department)
                .Where(x => x.DeptID == id)
                .ToList();

            return View(students);
        }
    }
}
