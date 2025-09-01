using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;



namespace MVCCRUD.Controllers
{
    public class HomeController : Controller
    {
        MVCCRUDDBContext1 _context = new MVCCRUDDBContext1();
        public ActionResult Index()
        {
            var listofData = _context.Students.ToList();
            return View(listofData);
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(Student model)
        { 
             _context.Students.Add(model);
            _context.SaveChanges();
            ViewBag.Message = "Data Inserted Successfully";
            return View();

        }

        [HttpGet]

        public ActionResult  Edit(int id)
        {
            var data = _context.Students.Where(x => x.StudentId == id).FirstOrDefault();
            return View(data);
        }

        [HttpPost]

        public ActionResult Edit(Student model)
        {
            var data = _context.Students.Where(x => x.StudentId == model.StudentId).FirstOrDefault();
            if (data != null)
            {
                data.StudentName = model.StudentName;
                data.StudentFess = model.StudentFess;
                data.StudentCity = model.StudentCity;
                _context.SaveChanges();
                
            }
            return RedirectToAction("Index");
        }

        public ActionResult Detail(int id) //Information of the id
        {
            var data = _context.Students.Where(x => x.StudentId == id).FirstOrDefault();
            return View(data);
        }


        public ActionResult Delete(int id)
        {
            var data = _context.Students.Where(x => x.StudentId == id).FirstOrDefault();
            _context.Students.Remove(data);
            _context.SaveChanges();
            ViewBag .Message = "Data Deleted Successfully";
            return RedirectToAction("Index");
        }

    }
}