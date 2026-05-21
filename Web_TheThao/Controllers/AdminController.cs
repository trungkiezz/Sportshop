using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Web;
using System.Web.Mvc;
using Web_TheThao.Models;
using PagedList;

namespace Web_TheThao.Controllers
{
    public class AdminController : Controller
    {
        SportEntities1 db = new SportEntities1();
        // GET: Admin
        public ActionResult DashBoard()
        {
            var donhangHoanThanh = db.DonHangs.Where(x => x.TrangThaiDonHang == 3).ToList();
            var hethang = db.BienTheSanPhams.Include("SanPham").Include("Size").Include("MauSac").Where(x=>x.SoLuongTonKho <= 3).ToList();

            var model = new DashboardModel()
            {
                DoanhThu = (decimal)(donhangHoanThanh.Any() ? donhangHoanThanh.Sum(x => x.TongTien) : 0),
                DonHang = db.DonHangs.Count(),
                SanPham = db.SanPhams.Count(),
                KhachHang = db.TaiKhoans.Count(),
                Banner = db.Banners.Count(),
                DanhMuc = db.DanhMucs.Count(),
                TheThao = db.TheThaos.Count(),
                BanChay = db.SanPhams.OrderByDescending(x => x.LuotBan).Take(3).ToList(),
                HetHang = hethang,
            };

            var startDate = DateTime.Today.AddDays(-15);
            var endDate = DateTime.Today.AddDays(1);

            var dailyData = db.DonHangs
                .Where(x => x.TrangThaiDonHang == 3
                         && x.NgayDatHang != null
                         && x.NgayDatHang >= startDate
                         && x.NgayDatHang < endDate)
                .AsEnumerable()
                .GroupBy(x => x.NgayDatHang.Value.Date)
                .Select(g => new
                {
                    Ngay = g.Key,
                    TongTien = g.Sum(x => x.TongTien)
                })
                .OrderBy(x => x.Ngay)
                .ToList();

            model.LabelsNgay.Clear();
            model.DataNgay.Clear();

            for (int i = 13; i >= 0; i--)
            {
                var currentDate = DateTime.Today.AddDays(-i);
                var found = dailyData.FirstOrDefault(x => x.Ngay == currentDate.Date);

                model.LabelsNgay.Add(currentDate.ToString("dd/MM"));
                model.DataNgay.Add(found != null ? Math.Round((decimal)(found.TongTien / 1000000m), 2) : 0);
            }

            return View(model);
        }


        public ActionResult BangThongKe(DateTime? BatDau, DateTime? KetThuc, int? page)
        {
            int pageSize = 5;
            int pageNumber = page ?? 1;
            var query = db.ChiTietDonHangs.Where(x => x.DonHang.TrangThaiDonHang == 3);

            if (BatDau == null && KetThuc != null)
            {
                ViewBag.Error = "Vui lòng chọn ngày bắt đầu!";
            }

            if (BatDau.HasValue)
            {
                query = query.Where(x => x.DonHang.NgayDatHang >= BatDau.Value);
            }

            if (KetThuc.HasValue)
            {
                var endDate = KetThuc.Value.Date.AddDays(1);
                query = query.Where(x => x.DonHang.NgayDatHang < endDate);
            }

            var model = query
                .Include("DonHang")
                .Include("BienTheSanPham.SanPham")
                .OrderByDescending(x => x.DonHang.NgayDatHang)
                .ToPagedList(pageNumber, pageSize);

            var queryDonHang = db.DonHangs.Where(x => x.TrangThaiDonHang == 3);

            if (BatDau.HasValue)
            {
                queryDonHang = queryDonHang.Where(x => x.NgayDatHang >= BatDau.Value);
            }

            if (KetThuc.HasValue)
            {
                var endDate = KetThuc.Value.Date.AddDays(1);
                queryDonHang = queryDonHang.Where(x => x.NgayDatHang < endDate);
            }

            ViewBag.TongDoanhThu = queryDonHang.Sum(x => (decimal?)x.TongTien) ?? 0;

            return View(model);
        }


        public ActionResult QuanLyBanner(int? page)
        {
            int pageSize = 2;
            int pageNumber = page ?? 1;
            var model = db.Banners.OrderByDescending(x=>x.MaBanner).ToPagedList(pageNumber,pageSize);
            return View(model);
        }

        public ActionResult QuanLySale()
        {
            var sales = db.Sales
                          .Include(s => s.SanPham_Sale.Select(ss => ss.SanPham)) 
                          .Include(s => s.SanPham_Sale.Select(ss => ss.DanhMuc))
                          .Include(s => s.SanPham_Sale.Select(ss => ss.TheThao))
                          .OrderByDescending(s => s.MaSale)       
                          .ToList();

            ViewBag.TongSale = sales.Count();                    
            ViewBag.DienRa = db.Sales.Count(x => x.NgayBatDau <= DateTime.Now && x.NgayKetThuc >= DateTime.Now);
            ViewBag.KetThuc = db.Sales.Count(x => x.NgayKetThuc < DateTime.Now);

            return View(sales);   
        }

        public ActionResult QuanLyTaiKhoan(int? page)
        {
            int pageSize = 3;
            int pageNumber = page ?? 1;
            var model = new QuanLyKhachHangModel()
            {
                TaiKhoan = db.TaiKhoans.OrderByDescending(x => x.MaTaiKhoan).ToPagedList(pageNumber, pageSize),
                DonHang = db.DonHangs.ToList(),
            };
            return View(model);
        }

        public ActionResult QuanLyDanhGia(int Loc = 2, int? page = 1)
        {
            int pageSize = 3;
            int pageNumber = page ?? 1;
            double tongdiem = 0;
            double luotdanhgia = 0;
            IPagedList<DanhGia> listDanhGia;

            if(Loc == 2)
            {
                listDanhGia = db.DanhGias.Include("SanPham").Include("TaiKhoan").OrderByDescending(x=>x.NgayDanhGia).ToPagedList(pageNumber,pageSize);
            }
            else{
                listDanhGia = db.DanhGias.Where(x => x.An == Loc).Include("SanPham").Include("TaiKhoan").OrderByDescending(x => x.NgayDanhGia).ToPagedList(pageNumber,pageSize);
            }

            foreach (var item in listDanhGia)
            {
                if(item.SoDiem != null)
                {
                    tongdiem += (int)item.SoDiem;
                }
                else
                {
                    tongdiem += 0;
                }
                luotdanhgia++;
            }
            double trungBinh = tongdiem / luotdanhgia;
                
            var model = new QuanLyDanhGiaModel()
            {
                DanhGia = listDanhGia,
                TongChoDuyet = db.DanhGias.Count(x => x.An == 0),
                TongDanhGia = db.DanhGias.Count(),
                DiemTrungBinh = (decimal)Math.Round(trungBinh, 1),
            };
            return View(model);
        }

        public ActionResult QuanLyDonHang(int TrangThai = 0, int? page = 1)
        {
            int pageSize = 3;
            int pageNumber = page ?? 1;
            IPagedList<DonHang> donhang;
            if (TrangThai == 0)
            {
                donhang = db.DonHangs.Include("TaiKhoan").OrderByDescending(x=>x.NgayDatHang).ToPagedList(pageNumber,pageSize);
            }
            else
            {
                donhang = db.DonHangs.Where(x => x.TrangThaiDonHang == TrangThai).Include("TaiKhoan").OrderByDescending(x=>x.NgayDatHang).ToPagedList(pageNumber,pageSize);
            }
                var model = new QuanLyDonHangModel()
                {
                    DonHangs = donhang,
                    DoanhThu = (int)(db.DonHangs.Where(x => x.TrangThaiDonHang == 3).Select(x => x.TongTien).Sum() ?? 0),
                    ChoXacNhan = db.DonHangs.Where(x => x.TrangThaiDonHang == 1).Count(),
                    HoanThanh = db.DonHangs.Where(x => x.TrangThaiDonHang == 3).Count(),
                };
            return View(model);
        }

        public ActionResult QuanLyTheThao(int? page)
        {
            int pageSize = 3;
            int pageNumber = page ?? 1;
            var model = db.TheThaos.OrderByDescending(x=>x.MaTheThao).ToPagedList(pageNumber,pageSize);
            return View(model);
        }

        public ActionResult QuanLyDanhMuc(int? page)
        {
            int pageSize = 3;
            int pageNumber = page ?? 1;
            var model = db.DanhMucs.OrderByDescending(x=>x.MaDanhMuc).ToPagedList(pageNumber,pageSize);
            return View(model);
        }
  
        [HttpGet]
        public ActionResult AnhSP(int MaSanPham)
        {
            var model = new AnhSPModel()
            {
                SanPham = db.SanPhams.FirstOrDefault(x => x.MaSanPham == MaSanPham),
                ListAnhSP = db.AnhSanPhams.Where(x => x.MaSanPham == MaSanPham).ToList(),
            };
            return View(model);
        }


        [HttpPost]
        public ActionResult AnhSP(int MaSanPham, HttpPostedFileBase TenAnh)
        {
            if (TenAnh != null && TenAnh.ContentLength > 0)
            {
 
                string fileName = Path.GetFileName(TenAnh.FileName);
                string path = Path.Combine(Server.MapPath("~/IMG/SanPham/"), fileName);
                TenAnh.SaveAs(path);

             
                var anhsp = new AnhSanPham();
                anhsp.MaSanPham = MaSanPham;
                anhsp.TenFileAnh = fileName;
                db.AnhSanPhams.Add(anhsp);
                db.SaveChanges();

                TempData["ThemAnhSP"] = "Đã thêm ảnh sản phẩm!";
            }
            else
            {
                TempData["Error"] = "Vui lòng chọn một file ảnh!";
            }

            return RedirectToAction("AnhSP", new { MaSanPham = MaSanPham });
        }

        public ActionResult QuanLySanPham(int? DanhMuc, int? TheThao, int? page)
        {
            int pageSize = 8;
            int pageNumber = page ?? 1;
            if (DanhMuc == null && TheThao == null)
            {
                var model = new QuanLySanPhamModel()
                {
                    SanPham = db.SanPhams.Include("DanhMuc").Include("TheThao").OrderByDescending(x=>x.MaSanPham).ToPagedList(pageNumber,pageSize),
                    DanhMuc = db.DanhMucs.ToList(),
                    TheThao = db.TheThaos.ToList(),
                };
                return View(model);
            }
            else if(DanhMuc != null && TheThao == null)
            {
                var model = new QuanLySanPhamModel()
                {
                    SanPham = db.SanPhams.Where(x => x.MaDanhMuc == DanhMuc).Include("DanhMuc").Include("TheThao").OrderByDescending(x => x.MaSanPham).ToPagedList(pageNumber, pageSize),
                    DanhMuc = db.DanhMucs.ToList(),
                    TheThao = db.TheThaos.ToList(),
                };
                return View(model);
            }
            else if (DanhMuc == null && TheThao != null)
            {
                var model = new QuanLySanPhamModel()
                {
                    SanPham = db.SanPhams.Where(x => x.MaTheThao == TheThao).Include("DanhMuc").Include("TheThao").OrderByDescending(x => x.MaSanPham).ToPagedList(pageNumber, pageSize),
                    DanhMuc = db.DanhMucs.ToList(),
                    TheThao = db.TheThaos.ToList(),
                };
                return View(model);
            }
            else
            {
                var model = new QuanLySanPhamModel()
                {
                    SanPham = db.SanPhams.Where(x => x.MaTheThao == TheThao && x.MaDanhMuc == DanhMuc).Include("DanhMuc").Include("TheThao").OrderByDescending(x => x.MaSanPham).ToPagedList(pageNumber, pageSize),
                    DanhMuc = db.DanhMucs.ToList(),
                    TheThao = db.TheThaos.ToList(),
                };
                return View(model);
            }
            
        }

        [HttpGet]
        public ActionResult Prf()
        {
            int maTK = Convert.ToInt32(Session["MaTK"]);
            var tk = db.TaiKhoans.FirstOrDefault(x => x.MaTaiKhoan == maTK);
            return View(tk);
        }

        [HttpPost]
        public ActionResult DoiMatKhau(string MatKhauCu, string MatKhauMoi, string MKXacNhan)
        {
            var user = Session["MaTK"] as string;
            int userId = int.Parse(user);
            var model = db.TaiKhoans.FirstOrDefault(x => x.MaTaiKhoan == userId);
            var MK = db.TaiKhoans.FirstOrDefault(x => x.MaTaiKhoan == userId);
            if (string.IsNullOrWhiteSpace(MatKhauCu) || string.IsNullOrWhiteSpace(MatKhauMoi) || string.IsNullOrWhiteSpace(MKXacNhan))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin!";
                return View("Prf", model);
            }
            else if (MK.MatKhau != MatKhauCu)
            {
                ViewBag.Error = "Mật khẩu cũ không đúng!";
                return View("Prf", model);
            }
            else if (MatKhauMoi.Count() < 6)
            {
                ViewBag.Error = "Mật khẩu phải có ít nhất 6 kí tự!";
                return View("Prf", model);
            }
            else if (MatKhauMoi != MKXacNhan)
            {
                ViewBag.Error = "Mật khẩu xác nhận không đúng!";
                return View("Prf", model);
            }
            else if (MatKhauMoi == MatKhauCu)
            {
                ViewBag.Error = "Mật khẩu mới không được trùng với mật khẩu cũ!";
                return View("Prf", model);
            }
            else
            {
                MK.MatKhau = MatKhauMoi;
                db.SaveChanges();
                TempData["DoiMK"] = "Đổi mật khẩu thành công!";
                return View("Prf", model);
            }
        }
        [HttpPost]
        public ActionResult CapNhatThongTin(int MaTaiKhoan, string HoTen, string DiaChi, string SoDienThoai, DateTime? NgaySinh, HttpPostedFileBase Avt)
        {
            var model = db.TaiKhoans.FirstOrDefault(x => x.MaTaiKhoan == MaTaiKhoan);
            if (string.IsNullOrWhiteSpace(HoTen) || string.IsNullOrWhiteSpace(DiaChi) || string.IsNullOrWhiteSpace(SoDienThoai) || !NgaySinh.HasValue)
            {
                ViewBag.Errorr = "Vui lòng nhập đầy đủ thông tin!";
                return View("Prf", model);
            }
            else if (SoDienThoai.Length < 10 || !SoDienThoai.All(char.IsDigit))
            {
                ViewBag.Errorr = "Số điện thoại không đúng định dạng!";
                return View("Prf", model);
            }
            else
            {
                model.TenNguoiDung = HoTen;
                model.DiaChi = DiaChi;
                model.SoDienThoai = SoDienThoai;
                model.NgaySinh = NgaySinh;

                if (Avt != null)
                {
                    string fileName = Path.GetFileName(Avt.FileName);
                    string path = Path.Combine(Server.MapPath("~/IMG/TaiKhoan/"), fileName);
                    Avt.SaveAs(path);
                    model.AnhDaiDien = fileName;
                }

                db.SaveChanges();
                Session["Avt"] = model.AnhDaiDien;
                TempData["CapNhat"] = "Cập nhật thông tin thành công!";
                return RedirectToAction("Prf");
            }
        }
    }
}