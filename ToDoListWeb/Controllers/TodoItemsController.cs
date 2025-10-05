using Microsoft.AspNetCore.Mvc;
using ToDoListWeb.Models;

namespace ToDoListWeb.Controllers
{
    public class TodoItemsController : Controller
    {
        private static List<TodoItem> items = new List<TodoItem>();

        public IActionResult Welcome()
        {
            return View();
        }

        public IActionResult EnterName()
        {
            return View();
        }


        public IActionResult Index()
        {
            return View(items);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(TodoItem model)
        {
            Directory.CreateDirectory(Path.Combine("wwwroot/uploads"));

            if (model.UploadedFile != null)
            {
                var fileName = Path.GetFileName(model.UploadedFile.FileName);
                var filePath = Path.Combine("wwwroot/uploads", fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.UploadedFile.CopyToAsync(stream);
                }
                model.FilePath = "/uploads/" + fileName;
            }

            model.Id = items.Count + 1;
            items.Add(model);
            return RedirectToAction("Index");
        }


        [HttpPost]
        public IActionResult SetName(string username)
        {
            TodoItem.UserName = username;
            return RedirectToAction("Welcome");
        }

        


        public IActionResult Edit(int id)
        {
            var item = items.FirstOrDefault(x => x.Id == id);
            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TodoItem model)
        {
            var item = items.FirstOrDefault(x => x.Id == model.Id);
            if (item != null)
            {
                item.Name = model.Name;
                item.Description = model.Description;
                item.Deadline = model.Deadline;

                if (model.UploadedFile != null)
                {
                    var fileName = Path.GetFileName(model.UploadedFile.FileName);
                    var filePath = Path.Combine("wwwroot/uploads", fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.UploadedFile.CopyToAsync(stream);
                    }
                    item.FilePath = "/uploads/" + fileName;
                }
            }

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var item = items.FirstOrDefault(x => x.Id == id);
            if (item != null)
            {
                items.Remove(item);
            }
            return RedirectToAction("Index");
        }

        public IActionResult Preview(int id)
        {
            var item = items.FirstOrDefault(x => x.Id == id);
            return View(item);
        }
    }
}