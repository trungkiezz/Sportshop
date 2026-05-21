using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_TheThao.Models;
using System.IO;

namespace Web_TheThao.Controllers
{
    public class QLDMController : Controller
    {
        SportEntities1 db = new SportEntities1();
        // GET: QLDM
        public ActionResult ThemDanhMuc(string TenDanhMuc, string MoTa, HttpPostedFileBase AnhDanhMuc)
        {
            if (String.IsNullOrEmpty(TenDanhMuc) || String.IsNullOrEmpty(MoTa))
            {
                TempData["ErrorDM"] = "Vui lòng nhập đầy đủ thông tin!";
                return RedirectToAction("QuanLyDanhMuc", "Admin");
            }
            else
            {
                DanhMuc danhMuc = new DanhMuc();
                danhMuc.TenDanhMuc = TenDanhMuc;
                danhMuc.MoTa = MoTa;
                if (AnhDanhMuc != null)
                {
                    string fileName = Path.GetFileName(AnhDanhMuc.FileName);
                    string path = Path.Combine(Server.MapPath("~/IMG/DanhMuc/"), fileName);
                    AnhDanhMuc.SaveAs(path);
                    danhMuc.AnhDanhMuc = fileName;
                }
                danhMuc.An = 0;
                db.DanhMucs.Add(danhMuc);
                db.SaveChanges();
                TempData["SuccessDM"] = "Thêm danh mục thành công!";
                return RedirectToAction("QuanLyDanhMuc", "Admin");
            }
        }

        [HttpGet]
        public ActionResult SuaDanhMuc(int MaDanhMuc)
        {
            var danhMuc = db.DanhMucs.FirstOrDefault(x => x.MaDanhMuc == MaDanhMuc);
            return View(danhMuc);
        }
        [HttpPost]
        public ActionResult SuaDanhMuc(int MaDanhMuc, string TenDanhMuc, string MoTa, HttpPostedFileBase AnhDanhMuc)
        {
            var danhMuc = db.DanhMucs.FirstOrDefault(x => x.MaDanhMuc == MaDanhMuc);
            if (String.IsNullOrEmpty(TenDanhMuc) || String.IsNullOrEmpty(MoTa))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin!";
                return View(danhMuc);
            }
            else
            {
                danhMuc.TenDanhMuc = TenDanhMuc;
                danhMuc.MoTa = MoTa;
                if (AnhDanhMuc != null)
                {
                    string fileName = Path.GetFileName(AnhDanhMuc.FileName);
                    string path = Path.Combine(Server.MapPath("~/IMG/DanhMuc/"), fileName);
                    AnhDanhMuc.SaveAs(path);
                    danhMuc.AnhDanhMuc = fileName;
                }
                db.SaveChanges();
                ViewBag.Success = "Cập nhật danh mục thành công!";
                return View(danhMuc);
            }
        }

        public ActionResult AnDanhMuc(int MaDanhMuc)
        {
            var danhMuc = db.DanhMucs.FirstOrDefault(x => x.MaDanhMuc == MaDanhMuc);
            var sanPham = db.SanPhams.Where(x => x.MaDanhMuc == MaDanhMuc).ToList();
            foreach (var sp in sanPham)
            {
                sp.An = 1;
            }
            danhMuc.An = 1;
            db.SaveChanges();
            TempData["AnDM"] = "Đã ẩn danh mục! Sản phẩm thuộc danh mục này sẽ được ẩn theo.";
            return RedirectToAction("QuanLyDanhMuc", "Admin");
        }

        public ActionResult HienDanhMuc(int MaDanhMuc)
        {
            var danhMuc = db.DanhMucs.FirstOrDefault(x => x.MaDanhMuc == MaDanhMuc);
            var sanPham = db.SanPhams.Where(x => x.MaDanhMuc == MaDanhMuc).ToList();
            foreach (var sp in sanPham)
            {
                sp.An = 0;
            }
            danhMuc.An = 0;
            db.SaveChanges();
            TempData["HienDM"] = "Đã hiển thị danh mục! Sản phẩm thuộc danh mục này sẽ được hiển thị.";
            return RedirectToAction("QuanLyDanhMuc", "Admin");
        }

        public ActionResult XoaDanhMuc(int MaDanhMuc)
        {
            var danhMuc = db.DanhMucs.FirstOrDefault(x => x.MaDanhMuc == MaDanhMuc);
            var sanPham = db.SanPhams.Where(x => x.MaDanhMuc == MaDanhMuc).ToList();
            if(!sanPham.Any())
            {
                db.DanhMucs.Remove(danhMuc);
                db.SaveChanges();
                TempData["XoaDM"] = "Đã xóa danh mục!";
                return RedirectToAction("QuanLyDanhMuc", "Admin");
            }
            else
            {
                foreach (var sp in sanPham)
                {
                    sp.An = 1;
                }
                danhMuc.An = 1;
                db.SaveChanges();
                TempData["XoaDM"] = "Không thể xóa vì còn sản phẩm. Đã chuyển sang ẩn!";
                return RedirectToAction("QuanLyDanhMuc", "Admin");
            }
           
        }
    }
}