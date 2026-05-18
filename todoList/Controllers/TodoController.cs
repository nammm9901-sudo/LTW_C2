using Microsoft.AspNetCore.Mvc;
using todoList.Models;

namespace todoList.Controllers
{
    public class TodoController : Controller
    {
        private static List<todoItem> _todoList = new List<todoItem>
        {
            new todoItem { Id = 1, Title = "Đi chợ", IsCompleted = true },
            new todoItem { Id = 2, Title = "Chơi thể thao", IsCompleted = false },
            new todoItem { Id = 3, Title = "Chơi game", IsCompleted = false },
            new todoItem { Id = 4, Title = "Học bài", IsCompleted = true }
        };

        // 1. Chức năng XEM DANH SÁCH
        public IActionResult Index()
        {
            return View(_todoList);
        }

        // 2. Chức năng XEM CHI TIẾT
        public IActionResult Details(int id)
        {
            var item = _todoList.FirstOrDefault(t => t.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // 3. Chức năng THÊM MỚI (Giao diện)
        public IActionResult Create()
        {
            return View();
        }

        // Chức năng THÊM MỚI (Xử lý dữ liệu gửi lên)
        [HttpPost]
        public IActionResult Create(todoItem newItem)
        {
            if (ModelState.IsValid)
            {
                // Tự động sinh Mã công việc tiếp theo
                newItem.Id = _todoList.Any() ? _todoList.Max(t => t.Id) + 1 : 1;
                _todoList.Add(newItem);
                return RedirectToAction(nameof(Index)); // Thêm xong quay về danh sách
            }
            return View(newItem);
        }

        // 4. Chức năng SỬA (Giao diện lấy dữ liệu cũ)
        public IActionResult Edit(int id)
        {
            var item = _todoList.FirstOrDefault(t => t.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // Chức năng SỬA (Cập nhật dữ liệu)
        [HttpPost]
        public IActionResult Edit(int id, todoItem updatedItem)
        {
            var item = _todoList.FirstOrDefault(t => t.Id == id);
            if (item == null) return NotFound();

            if (ModelState.IsValid)
            {
                item.Title = updatedItem.Title;
                item.IsCompleted = updatedItem.IsCompleted;
                return RedirectToAction(nameof(Index));
            }
            return View(updatedItem);
        }

        // 5. Chức năng XÓA
        public IActionResult Delete(int id)
        {
            var item = _todoList.FirstOrDefault(t => t.Id == id);
            if (item != null)
            {
                _todoList.Remove(item);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
