using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using Web_TheThao.Models;

namespace Web_TheThao.Controllers
{
    public class QLTTController : Controller
    {
        SportEntities1 db = new SportEntities1();

        [HttpPost]
        public ActionResult ThemTheThao(string TenTheThao, HttpPostedFileBase AnhTheThao, int? NoiBat)
        {
            if (String.IsNullOrEmpty(TenTheThao) || AnhTheThao == null)
            {
                TempData["ErrorTT"] = "Vui lòng nhập đầy đủ thông tin!";
                return RedirectToAction("QuanLyTheThao", "Admin");
            }
            else
            {
                TheThao theThao = new TheThao();
                theThao.TenTheThao = TenTheThao;
                string fileName = Path.GetFileName(AnhTheThao.FileName);
                string path = Path.Combine(Server.MapPath("~/IMG/TheThao/"), fileName);
                AnhTheThao.SaveAs(path);
                theThao.AnhTheThao = fileName;
                theThao.NoiBat = NoiBat;
                db.TheThaos.Add(theThao);
                db.SaveChanges();
                TempData["SuccessTT"] = "Thêm thể thao thành công!";
                return RedirectToAction("QuanLyTheThao", "Admin");

            }
        }

        [HttpGet]
        public ActionResult SuaTheThao(int MaTheThao)
        {
            var theThao = db.TheThaos.FirstOrDefault(x => x.MaTheThao == MaTheThao);
            return View(theThao);
        }
        [HttpPost]
        public ActionResult SuaTheThao(int MaTheThao, string TenTheThao, HttpPostedFileBase AnhTheThao, int? NoiBat)
        {
            var theThao = db.TheThaos.FirstOrDefault(x => x.MaTheThao == MaTheThao);
            if (String.IsNullOrEmpty(TenTheThao))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin!";
                return View(theThao);
            }
            else
            {
                theThao.TenTheThao = TenTheThao;
                if (AnhTheThao != null)
                {
                    string fileName = Path.GetFileName(AnhTheThao.FileName);
                    string path = Path.Combine(Server.MapPath("~/IMG/TheThao/"), fileName);
                    AnhTheThao.SaveAs(path);
                    theThao.AnhTheThao = fileName;
                }
                theThao.NoiBat = NoiBat;
                theThao.An = 0;
                db.SaveChanges();
                ViewBag.Success = "Sửa thể thao thành công!";
                return View(theThao);
            }
        }

        public ActionResult AnTheThao(int MaTheThao)
        {
            var thethao = db.TheThaos.FirstOrDefault(x => x.MaTheThao == MaTheThao);
            var sanpham = db.SanPhams.Where(x => x.MaTheThao == MaTheThao).ToList();
            foreach (var item in sanpham)
            {
                item.An = 1;
            }
            thethao.An = 1;
            thethao.NoiBat = 0;
            db.SaveChanges();
            TempData["AnTT"] = "Ẩn thể thao thành công! Sản phẩm của môn thể thao này cũng sẽ được ẩn.";
            return RedirectToAction("QuanLyTheThao", "Admin");
        }

        public ActionResult HienTheThao(int MaTheThao)
        {
            var thethao = db.TheThaos.FirstOrDefault(x => x.MaTheThao == MaTheThao);
            var sanpham = db.SanPhams.Where(x => x.MaTheThao == MaTheThao).ToList();
            foreach (var item in sanpham)
            {
                item.An = 0;
            }
            thethao.An = 0;
            thethao.NoiBat = 1;
            db.SaveChanges();
            TempData["HienTT"] = "Hiện thể thao thành công! Sản phẩm của môn thể thao này cũng sẽ được hiển thị trên trang web.";
            return RedirectToAction("QuanLyTheThao", "Admin");
        }

        public ActionResult XoaTheThao(int MaTheThao)
        {
            var thethao = db.TheThaos.FirstOrDefault(x => x.MaTheThao == MaTheThao);
            var sanpham = db.SanPhams.Where(x => x.MaTheThao == MaTheThao).ToList();
            if (sanpham.Any())
            {
                foreach (var item in sanpham)
                {
                    item.An = 1;
                }
                thethao.An = 1;
                thethao.NoiBat = 0;
                db.SaveChanges();
                TempData["XoaTT"] = "Không thể xóa vì còn sản phẩm. Đã chuyển sang ẩn!";
                return RedirectToAction("QuanLyTheThao", "Admin");
            }
            else
            {
                db.TheThaos.Remove(thethao);
                db.SaveChanges();
                TempData["XoaTT"] = "Đã xóa thể thao!";
                return RedirectToAction("QuanLyTheThao", "Admin");
            }
        }
    }
}