using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using Web_TheThao.Models;

namespace Web_TheThao.Controllers
{
    public class AccountController : Controller
    {
        SportEntities1 db = new SportEntities1();
        // GET: Account
        public ActionResult SignIn()
        {
            return View();
        }
        [HttpPost]
        public ActionResult SignIn(string Email, string Password)
        {
            var tk = db.TaiKhoans.FirstOrDefault(x => x.Email == Email && x.MatKhau == Password);
           
            if (String.IsNullOrEmpty(Email) || String.IsNullOrEmpty(Password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin";
                return View();
            }
            else if (tk != null)
            {
                if (tk.An == 1)
                {
                    ViewBag.Error = "Tài khoản đã bị khóa";
                    return View();
                }
                else if (tk.LoaiTaiKhoan == 0)
                {
                    Session["MaTK"] = tk.MaTaiKhoan.ToString();
                    Session["Avt"] = tk.AnhDaiDien;
                    return RedirectToAction("DashBoard", "Admin");
                }
                else
                {
                    Session["MaTK"] = tk.MaTaiKhoan.ToString();
                    Session["Avt"] = tk.AnhDaiDien;
                    Session["GioHang"] = db.GioHangs.Count(x => x.MaTaiKhoan == tk.MaTaiKhoan);
                    return RedirectToAction("Home", "Home");
                }
            }
            else
            {
                ViewBag.Error = "Email hoặc mật khẩu không đúng";
                return View();
            }
        }
        public ActionResult SignUp()
        {
            return View();
        }
        [HttpPost]
        public ActionResult SignUp(string Email, string XNMK, string MK, string Ten, string SoDienThoai, string DiaChi)
        {
            string dinhdangEmail = @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,4}$";
            if (String.IsNullOrEmpty(Email) || String.IsNullOrEmpty(XNMK) || String.IsNullOrEmpty(Ten) || String.IsNullOrEmpty(SoDienThoai) || String.IsNullOrEmpty(DiaChi))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin";
                return View();
            }
            else if(SoDienThoai.Length < 10 || !SoDienThoai.All(char.IsDigit))
            {
                ViewBag.Error = "Số điện thoại không đúng định dạng";
                return View();
            }
            else if (XNMK.Length < 6)
            {
                ViewBag.Error = "Mật khẩu phải có ít nhất 6 ký tự";
                return View();
            }
            else if (XNMK != MK)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp";
                return View();
            }
            else if (!Regex.IsMatch(Email, dinhdangEmail))
            {
                ViewBag.Error = "Định dạng email không hợp lệ";
                return View();
            }
            else if (db.TaiKhoans.FirstOrDefault(x => x.Email == Email) != null)
            {
                ViewBag.Error = "Email đã tồn tại";
                return View();
            }
            else
            {
                TaiKhoan tk = new TaiKhoan();
                tk.Email = Email;
                tk.MatKhau = XNMK;
                tk.TenNguoiDung = Ten;
                tk.SoDienThoai = SoDienThoai;
                tk.DiaChi = DiaChi;
                tk.LoaiTaiKhoan = 1;
                tk.An = 0;
                tk.AnhDaiDien = "a.jpg";
                db.TaiKhoans.Add(tk);
                db.SaveChanges();
            }
            return RedirectToAction("SignIn");
        }


        public ActionResult ProfileAcc()
        {
            int MaTK = int.Parse(Session["MaTK"].ToString());
            var taiKhoan = db.TaiKhoans.FirstOrDefault(x => x.MaTaiKhoan == MaTK);
            return View(taiKhoan);
        }
        public ActionResult LogOut()
        {
            Session.Clear();
            return RedirectToAction("Home", "Home");
        }
        public ActionResult SuaThongTin(int MaTaiKhoan, string HoTen, string Email, string DiaChi, string SoDienThoai, DateTime? NgaySinh, HttpPostedFileBase AnhDaiDien)
        {
            var model = db.TaiKhoans.FirstOrDefault(x => x.MaTaiKhoan == MaTaiKhoan);
            if (string.IsNullOrWhiteSpace(HoTen) || string.IsNullOrWhiteSpace(DiaChi) || string.IsNullOrWhiteSpace(SoDienThoai) || !NgaySinh.HasValue)
            {
                ViewBag.Errorr = "Vui lòng nhập đầy đủ thông tin!";
                return View("ProfileAcc", model);
            }
            else if (SoDienThoai.Length < 10 || !SoDienThoai.All(char.IsDigit))
            {
                ViewBag.Errorr = "Số điện thoại không đúng định dạng!";
                return View("ProfileAcc", model);
            }
            else
            {
                model.TenNguoiDung = HoTen;
                model.DiaChi = DiaChi;
                model.SoDienThoai = SoDienThoai;
                model.NgaySinh = NgaySinh;

                if (AnhDaiDien != null)
                {
                    string fileName = Path.GetFileName(AnhDaiDien.FileName);
                    string path = Path.Combine(Server.MapPath("~/IMG/TaiKhoan/"), fileName);
                    AnhDaiDien.SaveAs(path);
                    model.AnhDaiDien = fileName;
                }

                db.SaveChanges();
                Session["Avt"] = model.AnhDaiDien;
                TempData["CapNhatTT"] = "Cập nhật thông tin thành công!";
                return View("ProfileAcc", model);
            }
        }


        [HttpGet]
        public ActionResult DoiMK()
        {
            return View();
        }
        [HttpPost]
        public ActionResult DoiMK(string MatKhauCu, string MatKhauMoi, string MKXacNhan)
        {
            int MaTK = int.Parse(Session["MaTK"].ToString());
            var MK = db.TaiKhoans.FirstOrDefault(x => x.MaTaiKhoan == MaTK);
            if (string.IsNullOrWhiteSpace(MatKhauCu) || string.IsNullOrWhiteSpace(MatKhauMoi) || string.IsNullOrWhiteSpace(MKXacNhan))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin!";
                return View();
            }
            else if (MK.MatKhau != MatKhauCu)
            {
                ViewBag.Error = "Mật khẩu cũ không đúng!";
                return View();
            }
            else if (MatKhauMoi.Count() < 6)
            {
                ViewBag.Error = "Mật khẩu phải có ít nhất 6 kí tự!";
                return View();
            }
            else if (MatKhauMoi != MKXacNhan)
            {
                ViewBag.Error = "Mật khẩu xác nhận không đúng!";
                return View();
            }
            else if (MatKhauMoi == MatKhauCu)
            {
                ViewBag.Error = "Mật khẩu mới không được trùng với mật khẩu cũ!";
                return View();
            }
            else
            {
                MK.MatKhau = MatKhauMoi;
                db.SaveChanges();
                TempData["DoiMK"] = "Đổi mật khẩu thành công!";
                return View();
            }
        }
    }
}