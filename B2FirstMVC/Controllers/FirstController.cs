using B2FirstMVC.DBContext;
using B2FirstMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace B2FirstMVC.Controllers
{
    public class FirstController : Controller
    {

        private readonly ApplicationDbContext _context;


        public FirstController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {

            var data = _context.Employees.ToList();

            return View(data);

        }
        public IActionResult Insert()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Insert(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
            return RedirectToAction("Index");

        }
        public IActionResult Edit(int id)
        {
            var data=_context.Employees.Find(id);
            return View(data);
        }
        [HttpPost]
        public IActionResult Edit(Employee emp)//null
        {
           _context.Employees.Update(emp);
            _context.SaveChanges();
            return RedirectToAction("Index");   

        }
        public IActionResult Delete(int id)
        {
            var data=_context.Employees.Find(id);

            if (data ==null)
            {
                return NotFound();
            }

            _context.Employees.Remove(data);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }


        
    }
}

