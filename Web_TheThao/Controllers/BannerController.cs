using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using Web_TheThao.Models;

namespace Web_TheThao.Controllers
{
    public class BannerController : Controller
    {
        SportEntities1 db = new SportEntities1();
        // GET: Banner
        public ActionResult ThemBanner(HttpPostedFileBase AnhBanner)
        {
            if(AnhBanner == null)
            {
                TempData["Error"] = "Vui lòng chọn ảnh banner";
                return RedirectToAction("QuanLyBanner","Admin");
            }
            else
            {
                Banner banner = new Banner();
                string fileName = Path.GetFileName(AnhBanner.FileName);
                string path = Path.Combine(Server.MapPath("~/IMG/Banner/"), fileName);
                AnhBanner.SaveAs(path);
                banner.TenAnhBanner = fileName;
                banner.An = 0;
                db.Banners.Add(banner);
                db.SaveChanges();
                TempData["ThemBn"] = "Thêm banner thành công!";
                return RedirectToAction("QuanLyBanner", "Admin");
            }
        }

        public ActionResult SuaBanner(int MaBanner, HttpPostedFileBase TenAnhBanner)
        {
            var banner = db.Banners.FirstOrDefault(x => x.MaBanner == MaBanner);
            if (TenAnhBanner == null)
            {
                return RedirectToAction("QuanLyBanner", "Admin");
            }
            else
            {
                string fileName = Path.GetFileName(TenAnhBanner.FileName);
                string path = Path.Combine(Server.MapPath("~/IMG/Banner/"), fileName);
                TenAnhBanner.SaveAs(path);
                banner.TenAnhBanner = fileName;
                db.SaveChanges();
                TempData["SuaBn"] = "Sửa banner thành công!";
                return RedirectToAction("QuanLyBanner", "Admin");
            }
        }

        public ActionResult AnBanner(int MaBanner)
        {
            var banner = db.Banners.FirstOrDefault(x => x.MaBanner == MaBanner);
            banner.An = 1;
            db.SaveChanges();
            TempData["AnBn"] = "Ẩn banner thành công!";
            return RedirectToAction("QuanLyBanner", "Admin");
        }

        public ActionResult HienBanner(int MaBanner)
        {
            var banner = db.Banners.FirstOrDefault(x => x.MaBanner == MaBanner);
            banner.An = 0;
            db.SaveChanges();
            TempData["HienBn"] = "Hiển thị banner thành công!";
            return RedirectToAction("QuanLyBanner", "Admin");
        }

        public ActionResult XoaBanner(int MaBanner)
        {
            var banner = db.Banners.FirstOrDefault(x => x.MaBanner == MaBanner);
            db.Banners.Remove(banner);
            db.SaveChanges();
            TempData["XoaBn"] = "Xóa banner thành công!";
            return RedirectToAction("QuanLyBanner", "Admin");
        }
    }
}