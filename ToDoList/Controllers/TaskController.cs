using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoList.Data;
using ToDoList.Models;
using ToDoList.ViewModel;
using static System.Net.WebRequestMethods;

namespace ToDoList.Controllers
{
    public class TaskController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();
        public IActionResult Index()
        {
            var tasks = context.Tasks.OrderBy(t=>t.Deadline).ToList();
            
            return View(tasks);
        }

        
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ToDoTask task, IFormFile file11)
        {
            if (file11 != null)
            {
                var filename = Guid.NewGuid().ToString() + Path.GetExtension(file11.FileName);
                var filepath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot//assets", filename);
                using (var stream = System.IO.File.Create(filepath))
                {
                    file11.CopyTo(stream);
                }
                task.File = filename;
                
            }
            context.Tasks.Add(task);
            context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var task = context.Tasks.FirstOrDefault(t=> t.Id == id);
            if (task == null)
            {
                return NotFound();
            }
            context.Tasks.Remove(task);
            context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var task = context.Tasks.FirstOrDefault(t => t.Id == id);
            if (task == null)
            {
                return NotFound();
            }
            return View(task);
        }
        [HttpPost]
        public IActionResult Edit(int id, ToDoTask task, IFormFile? UploadedFile)
        {
            if (UploadedFile != null && UploadedFile.Length > 0)
            {
                var filename = Guid.NewGuid().ToString() + Path.GetExtension(UploadedFile.FileName);
                var filepath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot//assets", filename);
                using (var stream = System.IO.File.Create(filepath))
                {
                    UploadedFile.CopyTo(stream);
                }
                task.File = filename;
            }
            context.Update(task);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
