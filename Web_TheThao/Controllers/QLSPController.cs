using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_TheThao.Models;
using System.IO;

namespace Web_TheThao.Controllers
{
    public class QLSPController : Controller
    {
        SportEntities1 db = new SportEntities1();
        // GET: QLSP
        public ActionResult ThemSanPham()
        {
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            ViewBag.GioiTinh = db.GioiTinhs.ToList();
            ViewBag.TheThao = db.TheThaos.ToList();
            return View();
        }

        [HttpPost]
        public ActionResult ThemSanPham(string TenSanPham, double? GiaBan, int? GioiTinh, int? DanhMuc, int? TheThao, string MoTa, HttpPostedFileBase AnhBia)
        {
            if (String.IsNullOrEmpty(TenSanPham) || String.IsNullOrEmpty(MoTa) || AnhBia == null || GioiTinh == null || DanhMuc == null || TheThao == null || GiaBan == null)
            {
                ViewBag.Error = "Vui lòng điền đầy đủ thông tin!";
                ViewBag.DanhMuc = db.DanhMucs.ToList();
                ViewBag.GioiTinh = db.GioiTinhs.ToList();
                ViewBag.TheThao = db.TheThaos.ToList();
                return View();
            }
            else
            {
                SanPham sp = new SanPham();
                sp.TenSanPham = TenSanPham;
                sp.GiaBan = (decimal?)GiaBan;
                sp.MaGioiTinh = GioiTinh;
                sp.MaDanhMuc = DanhMuc;
                sp.MaTheThao = TheThao;
                sp.MoTaSanPham = MoTa;
                string fileName = Path.GetFileName(AnhBia.FileName);
                string path = Path.Combine(Server.MapPath("~/IMG/SanPham/"), fileName);
                AnhBia.SaveAs(path);
                sp.AnhBia = fileName;
                sp.An = 0;
                sp.LuotBan = 0;
                db.SanPhams.Add(sp);
                db.SaveChanges();

                int MaSanPhamMoi = sp.MaSanPham;
                return RedirectToAction("ThemBienTheSanPham", new { MaSanPham = MaSanPhamMoi });
            }
        }
        [HttpGet]
        public ActionResult ThemBienTheSanPham(int MaSanPham)
        {
            var sanpham = db.SanPhams.FirstOrDefault(sp => sp.MaSanPham == MaSanPham);
            ViewBag.MauSac = db.MauSacs.ToList();
            ViewBag.Size = db.Sizes.ToList();
            ViewBag.BienTheSanPham = db.BienTheSanPhams.Where(bt => bt.MaSanPham == MaSanPham).ToList();
            return View(sanpham);
        }
        [HttpPost]
        public ActionResult ThemBienTheSanPham(int? MaSanPham, int? MauSac, int? Size, int? SoLuongTonKho)
        {
            var sanpham = db.SanPhams.FirstOrDefault(sp => sp.MaSanPham == MaSanPham);
            ViewBag.MauSac = db.MauSacs.ToList();
            ViewBag.Size = db.Sizes.ToList();

            if (MauSac == null || Size == null)
            {
                ViewBag.Error = "Vui lòng điền đầy đủ thông tin!";
                ViewBag.BienTheSanPham = db.BienTheSanPhams.Where(bt => bt.MaSanPham == MaSanPham).ToList();
                return View(sanpham);
            }
            else if (db.BienTheSanPhams.FirstOrDefault(x => x.MaSanPham == MaSanPham && x.MaMau == MauSac && x.MaSize == Size) != null)
            {
                ViewBag.Error = "Biến thể đã tồn tại!";
                ViewBag.BienTheSanPham = db.BienTheSanPhams.Where(bt => bt.MaSanPham == MaSanPham).ToList();
                return View(sanpham);
            }
            else
            {
                BienTheSanPham btsp = new BienTheSanPham();
                btsp.MaSanPham = MaSanPham;
                btsp.MaMau = MauSac;
                btsp.MaSize = Size;
                btsp.SoLuongTonKho = SoLuongTonKho;
                btsp.An = 0;
                db.BienTheSanPhams.Add(btsp);
                db.SaveChanges();
                ViewBag.BienTheSanPham = db.BienTheSanPhams.Where(bt => bt.MaSanPham == MaSanPham).ToList();
                ViewBag.Success = "Đã thêm biến thể sản phẩm!";
                return View(sanpham);
            }
        }

        public ActionResult AnBienTheSanPham(int MaBienThe, int MaSanPham)
        {
            var bienthe = db.BienTheSanPhams.FirstOrDefault(bt => bt.MaBienThe == MaBienThe);
            if (bienthe.An == 0)
            {
                bienthe.An = 1;
                TempData["AnBienThe"] = "Đã ẩn biến thể sản phẩm!";
            }
            else
            {
                bienthe.An = 0;
                TempData["AnBienThe"] = "Biến thể sản phẩm đã được hiển thị!";
            }
            db.SaveChanges();
            return RedirectToAction("ThemBienTheSanPham", new { MaSanPham = MaSanPham });
        }

        [HttpPost]
        public ActionResult SuaBienTheSanPham(int MaSanPham, int MaBienThe, int MauSac, int Size, int SoLuongTonKho)
        {
            var bienthe = db.BienTheSanPhams.FirstOrDefault(bt => bt.MaBienThe == MaBienThe);
            var bienthe_trung = db.BienTheSanPhams.FirstOrDefault(x => x.MaSanPham == MaSanPham && x.MaMau == MauSac && x.MaSize == Size && x.MaBienThe != MaBienThe);
            if (bienthe_trung != null)
            {
                TempData["SuaBienThe"] = "Biến thể đã tồn tại!";
                return RedirectToAction("ThemBienTheSanPham", new { MaSanPham = MaSanPham });
            }
            bienthe.MaMau = MauSac;
            bienthe.MaSize = Size;
            bienthe.SoLuongTonKho = SoLuongTonKho;
            db.SaveChanges();
            TempData["SuaBienThe"] = "Đã sửa biến thể sản phẩm!";
            return RedirectToAction("ThemBienTheSanPham", new { MaSanPham = MaSanPham });
        }

        [HttpGet]
        public ActionResult SuaSanPham(int MaSanPham)
        {
            var sanpham = db.SanPhams.FirstOrDefault(sp => sp.MaSanPham == MaSanPham);
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            ViewBag.GioiTinh = db.GioiTinhs.ToList();
            ViewBag.TheThao = db.TheThaos.ToList();
            return View(sanpham);
        }
        [HttpPost]
        public ActionResult SuaSanPham(int MaSanPham, string TenSanPham, double? GiaBan, int? GioiTinh, int? DanhMuc, int? TheThao, string MoTa, HttpPostedFileBase AnhBia)
        {
            var sanpham = db.SanPhams.FirstOrDefault(sp => sp.MaSanPham == MaSanPham);
            if (String.IsNullOrEmpty(TenSanPham) || String.IsNullOrEmpty(MoTa) || GioiTinh == null || DanhMuc == null || TheThao == null || GiaBan == null)
            {
                ViewBag.Error = "Vui lòng điền đầy đủ thông tin!";
                ViewBag.DanhMuc = db.DanhMucs.ToList();
                ViewBag.GioiTinh = db.GioiTinhs.ToList();
                ViewBag.TheThao = db.TheThaos.ToList();
                return View(sanpham);
            }
            else
            {
                sanpham.TenSanPham = TenSanPham;
                sanpham.GiaBan = (decimal?)GiaBan;
                sanpham.MaGioiTinh = GioiTinh;
                sanpham.MaDanhMuc = DanhMuc;
                sanpham.MaTheThao = TheThao;
                sanpham.MoTaSanPham = MoTa;
                if (AnhBia != null)
                {
                    string fileName = Path.GetFileName(AnhBia.FileName);
                    string path = Path.Combine(Server.MapPath("~/IMG/SanPham/"), fileName);
                    AnhBia.SaveAs(path);
                    sanpham.AnhBia = fileName;
                }
                db.SaveChanges();
                TempData["SuaSanPham"] = "Đã sửa sản phẩm!";
                return RedirectToAction("QuanLySanPham", "Admin");
            }
        }
        public ActionResult XoaSanPham(int MaSanPham)
        {
            var sanpham = db.SanPhams.FirstOrDefault(sp => sp.MaSanPham == MaSanPham);
            var bienthesanpham = db.BienTheSanPhams.Where(bt => bt.MaSanPham == MaSanPham).ToList();
            var danhgiasanpham = db.DanhGias.Where(dg => dg.MaSanPham == MaSanPham).ToList();
            var sanpham_sale = db.SanPham_Sale.Where(ss => ss.MaSanPham == MaSanPham).ToList();

            db.DanhGias.RemoveRange(danhgiasanpham);
            db.SanPham_Sale.RemoveRange(sanpham_sale);
            db.BienTheSanPhams.RemoveRange(bienthesanpham);
            db.SanPhams.Remove(sanpham);
            db.SaveChanges();
            TempData["XoaSanPham"] = "Đã xóa sản phẩm!";
            return RedirectToAction("QuanLySanPham", "Admin");
        }
        public ActionResult DoiTTSanPham(int MaSanPham)
        {
            var sanpham = db.SanPhams.FirstOrDefault(sp => sp.MaSanPham == MaSanPham);
            if (sanpham.An == 0)
            {
                sanpham.An = 1;
                TempData["DoiTTSanPham"] = "Đã ẩn sản phẩm!";
            }
            else
            {
                sanpham.An = 0;
                TempData["DoiTTSanPham"] = "Sản phẩm đã được hiển thị!";
            }
            db.SaveChanges();
            return RedirectToAction("QuanLySanPham", "Admin");
        }

        public ActionResult SuaAnhSP(int MaAnhSP, int MaSanPham, HttpPostedFileBase TenFileAnh)
        {
            var anhsp = db.AnhSanPhams.FirstOrDefault(a => a.MaAnh == MaAnhSP && a.MaSanPham == MaSanPham);
            string fileName = Path.GetFileName(TenFileAnh.FileName);
            string path = Path.Combine(Server.MapPath("~/IMG/SanPham/"), fileName);
            TenFileAnh.SaveAs(path);
            anhsp.TenFileAnh = fileName;
            TempData["SuaAnh"] = "Đã sửa ảnh sản phẩm!";
            db.SaveChanges();
            return RedirectToAction("AnhSP","Admin", new { MaSanPham = MaSanPham });
        }

        public ActionResult XoaAnhSP(int MaAnh, int MaSanPham)
        {
            var anhsp = db.AnhSanPhams.FirstOrDefault(a => a.MaAnh == MaAnh);

            db.AnhSanPhams.Remove(anhsp);
            db.SaveChanges();
            TempData["XoaAnh"] = "Đã xóa ảnh sản phẩm!";
            return RedirectToAction("AnhSP", "Admin", new { MaSanPham = MaSanPham });
        }
    }
}