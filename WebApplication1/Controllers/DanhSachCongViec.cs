using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class DanhSachCongViec : Controller
    {

        private static List<CongViec> _todos = new List<CongViec>
        {
            new CongViec { MaCongViec = 1, TenCongViec = "Đi chợ", TrangThaiHoanThanh = false },
            new CongViec { MaCongViec = 2, TenCongViec = "Chơi thể thao", TrangThaiHoanThanh = false },
            new CongViec { MaCongViec = 3, TenCongViec = "Học bài", TrangThaiHoanThanh = true }
        };

        // Hiển thị danh sách công việc
        public IActionResult Index()
        {
            return View(_todos);
        }

        // Hiển thị form thêm mới
        public IActionResult Create()
        {
            return View();
        }

        // Xử lý thêm mới
        [HttpPost]
        public IActionResult Create(CongViec item)
        { // Kiểm tra trùng mã công việc
            if (_todos.Any(x => x.MaCongViec == item.MaCongViec))
            {
                ModelState.AddModelError("MaCongViec", $"Mã công việc {item.MaCongViec} đã tồn tại!");
                return View(item);
            }

            if (ModelState.IsValid)
            {
                _todos.Add(item);
                return RedirectToAction(nameof(Index));
            }
            return View(item);
        }

        // Hiển thị form sửa
        public IActionResult Edit(int id)
        {
            var item = _todos.FirstOrDefault(x => x.MaCongViec == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // Xử lý sửa
        [HttpPost]
        public IActionResult Edit(CongViec item)
        {
            if (ModelState.IsValid)
            {
                var existing = _todos.FirstOrDefault(x => x.MaCongViec == item.MaCongViec);
                if (existing != null)
                {
                    existing.TenCongViec = item.TenCongViec;
                    existing.TrangThaiHoanThanh = item.TrangThaiHoanThanh;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(item);
        }

        // Xác nhận xóa
        public IActionResult Delete(int id)
        {
            var item = _todos.FirstOrDefault(x => x.MaCongViec == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // Xử lý xóa
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = _todos.FirstOrDefault(x => x.MaCongViec == id);
            if (item != null)
            {
                _todos.Remove(item);
            }
            return RedirectToAction(nameof(Index));
        }

        // Hiển thị chi tiết
        public IActionResult Details(int id)
        {
            var item = _todos.FirstOrDefault(x => x.MaCongViec == id);
            if (item == null) return NotFound();
            return View(item);
        }
    }
}
