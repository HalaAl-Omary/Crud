using AppMVC.Data;
using AppMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace AppMVC.Controllers
{
    public class UsersController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();
        public IActionResult Index()
        {
            var users = context.Users.ToList();
            return View("Index",users);
        }
        public IActionResult Create() 
        {
            return View("Create", new User());
        }
        public IActionResult Store(User request)
        {
            if (ModelState.IsValid)
            {
                context.Users.Add(request);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Create", request);
        }
        public IActionResult Details(int id) 
        {
            var user = context.Users.Find(id);
            return View("Details",user);

        }
        public IActionResult Edit(int id)
        {
            var user = context.Users.Find(id);
            return View("Edit", user);
        }
        public IActionResult Update(User request)
        {

            context.Users.Update(request);
            context.SaveChanges();
            return RedirectToAction("Index");

        }

        public IActionResult Delete(int id)
        {
            var user = context.Users.Find(id);
            context.Users.Remove(user);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
