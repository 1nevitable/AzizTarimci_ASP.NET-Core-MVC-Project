using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebAppCoreMVCCodeFirst._24._03._2023_22.Models;

namespace WebAppCoreMVCCodeFirst._24._03._2023_22.Controllers
{
    public class StudentController : Controller
    {
        Context c = new Context();

        public IActionResult Index()
        {
            var values = c.Students.Include(x => x.Department).ToList();
            return View(values);
        }

        public List<SelectListItem> GetDepartments()
        {
            return c.Departments
                .Select(x => new SelectListItem
                {
                    Text = x.DeptName,
                    Value = x.DeptID.ToString()
                }).ToList();
        }

        [HttpGet]
        public IActionResult newStudent()
        {
            ViewBag.Departments = GetDepartments();
            return View();
        }

        [HttpPost]
        public IActionResult newStudent(Student student)
        {
            if (student.DeptID == 0)
            {
                ViewBag.Departments = GetDepartments();
                return View(student);
            }

            student.Department = null;

            c.Students.Add(student);
            c.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult deleteStudent(int id)
        {
            var student = c.Students.Find(id);

            if (student != null)
            {
                c.Students.Remove(student);
                c.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult updateStudent(int id)
        {
            var student = c.Students.Find(id);

            ViewBag.Departments = GetDepartments();

            return View(student);
        }

        [HttpPost]
        public IActionResult updateStudent(Student student)
        {
            var existingStudent = c.Students.Find(student.StudentdsID);

            if (existingStudent != null)
            {
                existingStudent.StudentdsNo = student.StudentdsNo;
                existingStudent.StudentdsName = student.StudentdsName;
                existingStudent.StudentdsSurname = student.StudentdsSurname;
                existingStudent.EMail = student.EMail;
                existingStudent.DeptID = student.DeptID;

                c.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}