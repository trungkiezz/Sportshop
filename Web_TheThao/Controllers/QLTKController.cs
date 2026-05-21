using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using Web_TheThao.Models;

namespace Web_TheThao.Controllers
{
    public class QLTKController : Controller
    {
        SportEntities1 db = new SportEntities1();

        public ActionResult TaoTK(string HoTen, string Email, string MatKhau, string DiaChi, string SoDienThoai, DateTime? NgaySinh, int? LoaiTaiKhoan)
        {
            if (string.IsNullOrWhiteSpace(HoTen) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(MatKhau) || string.IsNullOrWhiteSpace(DiaChi) || string.IsNullOrWhiteSpace(SoDienThoai) || !NgaySinh.HasValue)
            {
                TempData["Error"] = "Cần nhập đủ thông tin để tạo tài khoản mới!";
                return RedirectToAction("QuanLyTaiKhoan","Admin");
            }
            else if (MatKhau.Length < 6)
            {
                TempData["Error"] = "Mật khẩu phải có ít nhất 6 kí tự!";
                return RedirectToAction("QuanLyTaiKhoan","Admin");
            }
            else if (!Regex.IsMatch(Email, @"[A-Za-z0-9.%_+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,4}"))
            {
                TempData["Error"] = "Hãy nhập đúng định dạng Email!";
                return RedirectToAction("QuanLyTaiKhoan", "Admin");
            }
            else if (SoDienThoai.Length < 10 || !SoDienThoai.All(char.IsDigit))
            {
                TempData["Error"] = "Số điện thoại không đúng định dạng! Số điện thoại của bạn cần là số và có 10 ký tự!";
                return RedirectToAction("QuanLyTaiKhoan", "Admin");
            }
            else if (LoaiTaiKhoan == null)
            {
                TempData["Error"] = "Chọn vai trò cho tài khoản mới!";
                return RedirectToAction("QuanLyTaiKhoan", "Admin");
            }
            else if (db.TaiKhoans.FirstOrDefault(x => x.Email == Email) != null)
            {
                TempData["Error"] = "Email đã được sử dụng! Vui lòng sử dụng Email khác để tạo tài khoản mới!";
                return RedirectToAction("QuanLyTaiKhoan", "Admin");
            }
            else
            {
                TaiKhoan tk = new TaiKhoan();
                tk.TenNguoiDung = HoTen;
                tk.Email = Email;
                tk.MatKhau = MatKhau;
                tk.DiaChi = DiaChi;
                tk.SoDienThoai = SoDienThoai;
                tk.NgaySinh = NgaySinh;
                tk.LoaiTaiKhoan = LoaiTaiKhoan;
                tk.An = 0;
                tk.AnhDaiDien = "a.jpg";
                db.TaiKhoans.Add(tk);
                db.SaveChanges();
                TempData["TaoTK"] = "Tạo tài khoản thành công!";

            }
            return RedirectToAction("QuanLyTaiKhoan", "Admin");
        }

        [HttpGet]
        public ActionResult SuaTaiKhoan(int MaTaiKhoan)
        {
            var model = db.TaiKhoans.FirstOrDefault(x => x.MaTaiKhoan == MaTaiKhoan);
            return View(model);
        }
        [HttpPost]
        public ActionResult SuaTaiKhoan(int MaTaiKhoan, string HoTen, string Email, string MatKhau, string DiaChi, string SoDienThoai, DateTime? NgaySinh, int LoaiTaiKhoan, HttpPostedFileBase AnhDaiDien)
        {
            var tk = db.TaiKhoans.FirstOrDefault(x => x.MaTaiKhoan == MaTaiKhoan);
            if (string.IsNullOrWhiteSpace(HoTen) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(MatKhau) || string.IsNullOrWhiteSpace(DiaChi) || string.IsNullOrWhiteSpace(SoDienThoai) || !NgaySinh.HasValue)
            {
                ViewBag.Error = "Cần nhập đủ thông tin để sửa tài khoản!";
                return View(tk);
            }
            else if (MatKhau.Count() < 6)
            {
                ViewBag.Error = "Mật khẩu phải có ít nhất 6 kí tự!";
                return View(tk);
            }
            else if (SoDienThoai.Length < 10 || !SoDienThoai.All(char.IsDigit))
            {
                ViewBag.Error = "Số điện thoại không đúng định dạng! Số điện thoại của bạn cần là số và có 10 ký tự!";
                return View(tk);
            }
            else
            {
                tk.TenNguoiDung = HoTen;
                tk.Email = Email;
                tk.MatKhau = MatKhau;
                tk.DiaChi = DiaChi;
                tk.SoDienThoai = SoDienThoai;
                tk.NgaySinh = NgaySinh;
                tk.LoaiTaiKhoan = LoaiTaiKhoan;
                if (AnhDaiDien != null)
                {
                    string fileName = Path.GetFileName(AnhDaiDien.FileName);
                    string path = Path.Combine(Server.MapPath("~/IMG/TaiKhoan/"), fileName);
                    AnhDaiDien.SaveAs(path);
                    tk.AnhDaiDien = fileName;
                }
                db.SaveChanges();
                ViewBag.Success = "Sửa tài khoản thành công!";
                return View(tk);
            }
        }

        public ActionResult KhoaTK(int MaTaiKhoan)
        {
            var tk = db.TaiKhoans.FirstOrDefault(x => x.MaTaiKhoan == MaTaiKhoan);
            if (tk != null)
            {
                tk.An = 1;
                db.SaveChanges();
                TempData["KhoaTK"] = "Khóa tài khoản thành công!";
            }
            return RedirectToAction("QuanLyTaiKhoan", "Admin");
        }
        public ActionResult MoKhoaTK(int MaTaiKhoan)
        {
            var tk = db.TaiKhoans.FirstOrDefault(x => x.MaTaiKhoan == MaTaiKhoan);
            if (tk != null)
            {
                tk.An = 0;
                db.SaveChanges();
                TempData["MoKhoaTK"] = "Mờ khóa tài khoản thành công!";
            }
            return RedirectToAction("QuanLyTaiKhoan", "Admin");
        }

        public ActionResult XoaTK(int MaTaiKhoan)
        {
            var tk = db.TaiKhoans.FirstOrDefault(x => x.MaTaiKhoan == MaTaiKhoan);
            var CoDonHang = db.DonHangs.Any(x => x.MaTaiKhoan == MaTaiKhoan);
            if (CoDonHang == true)
            {
                tk.An = 1;
                db.SaveChanges();
                TempData["KXoa"] = "Tài khoản này đang có đơn hàng cần xử lý, không thể xóa. Tài khoản đã bị khóa!";
            }
            else
            {
                db.TaiKhoans.Remove(tk);
                db.SaveChanges();
                TempData["Success"] = "Xóa tài khoản thành công!";
            }
            return RedirectToAction("QuanLyTaiKhoan", "Admin");
        }

        public ActionResult DuyetDanhGia(int MaDanhGia)
        {
            var danhgia = db.DanhGias.FirstOrDefault(x => x.MaDanhGia == MaDanhGia);
            danhgia.An = 1;
            db.SaveChanges();
            TempData["DuyetDanhGia"] = "Duyệt đánh giá thành công!";
            return RedirectToAction("QuanLyDanhGia","Admin");
        }
        
        public ActionResult XoaDanhGia(int MaDanhGia)
        {
            var danhgia = db.DanhGias.FirstOrDefault(x => x.MaDanhGia == MaDanhGia);
            db.DanhGias.Remove(danhgia);
            db.SaveChanges();
            TempData["XoaDanhGia"] = "Xóa đánh giá thành công!";
            return RedirectToAction("QuanLyDanhGia","Admin");
        }

       
    }
}