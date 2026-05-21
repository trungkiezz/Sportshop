using PagedList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_TheThao.Models;

namespace Web_TheThao.Controllers
{
    public class OrderController : Controller
    {
        SportEntities1 db = new SportEntities1();
        // GET: Order
        public ActionResult TatCaDonHang(int? page)
        {
            int pageSize = 2;
            int pageNumber = (page ?? 1);
            int TkId = int.Parse(Session["MaTK"].ToString());
            var danhSachDonHang = db.DonHangs
                .Where(dh => dh.MaTaiKhoan == TkId)
                .Include("ChiTietDonHangs.BienTheSanPham.SanPham")
                .Include("ChiTietDonHangs.BienTheSanPham.MauSac") 
                .Include("ChiTietDonHangs.BienTheSanPham.Size").OrderByDescending(x=>x.NgayDatHang)
                .ToPagedList(pageNumber,pageSize);

            return View(danhSachDonHang);
        }
        public ActionResult ChoXacNhan(int? page)
        {
            int pageSize = 2;
            int pageNumber = (page ?? 1);
            int TkId = int.Parse(Session["MaTK"].ToString());
            var danhSachDonHang = db.DonHangs
                .Where(dh => dh.MaTaiKhoan == TkId && dh.TrangThaiDonHang == 1)
                .Include("ChiTietDonHangs.BienTheSanPham.SanPham")
                .Include("ChiTietDonHangs.BienTheSanPham.MauSac")
                .Include("ChiTietDonHangs.BienTheSanPham.Size").OrderByDescending(x=>x.NgayDatHang)
                .ToPagedList(pageNumber,pageSize);

            return View(danhSachDonHang);
        }
        public ActionResult DangGiao(int? page)
        {
            int pageSize = 2;
            int pageNumber = (page ?? 1);
            int TkId = int.Parse(Session["MaTK"].ToString());
            var danhSachDonHang = db.DonHangs
                .Where(dh => dh.MaTaiKhoan == TkId && dh.TrangThaiDonHang == 2)
                .Include("ChiTietDonHangs.BienTheSanPham.SanPham")
                .Include("ChiTietDonHangs.BienTheSanPham.MauSac")
                .Include("ChiTietDonHangs.BienTheSanPham.Size").OrderByDescending(x=>x.NgayDatHang)
                .ToPagedList(pageNumber,pageSize);

            return View(danhSachDonHang);
        }
        public ActionResult DaGiao(int?page)
        {
            int pageSize = 2;
            int pageNumber = (page ?? 1);
            int TkId = int.Parse(Session["MaTK"].ToString());
            var danhSachDonHang = db.DonHangs
                .Where(dh => dh.MaTaiKhoan == TkId && dh.TrangThaiDonHang == 3)
                .Include("ChiTietDonHangs.BienTheSanPham.SanPham")
                .Include("ChiTietDonHangs.BienTheSanPham.MauSac")
                .Include("ChiTietDonHangs.BienTheSanPham.Size").OrderByDescending(x=>x.NgayDatHang)
                .ToPagedList(pageNumber,pageSize);

            return View(danhSachDonHang);
        }
        public ActionResult DaHuy(int? page)
        {
            int pageSize = 2;
            int pageNumber = (page ?? 1);
            int TkId = int.Parse(Session["MaTK"].ToString());
            var danhSachDonHang = db.DonHangs
                .Where(dh => dh.MaTaiKhoan == TkId && dh.TrangThaiDonHang == 4)
                .Include("ChiTietDonHangs.BienTheSanPham.SanPham")
                .Include("ChiTietDonHangs.BienTheSanPham.MauSac")
                .Include("ChiTietDonHangs.BienTheSanPham.Size").OrderByDescending(x => x.NgayDatHang)
                .ToPagedList(pageNumber,pageSize);

            return View(danhSachDonHang);
        }

        public ActionResult HuyDonHang(int MaDonHang)
        {
            var donHang = db.DonHangs.Find(MaDonHang);
            donHang.TrangThaiDonHang = 4;
            db.SaveChanges();
            TempData["HuyDonHang"] = "Đơn hàng đã được hủy thành công!";
            return RedirectToAction("ChoXacNhan");
        }

        public ActionResult MuaLai(int MaDonHang)
        {
            var donHang = db.DonHangs.Find(MaDonHang);
            donHang.TrangThaiDonHang = 1;
            donHang.NgayDatHang = DateTime.Now;
            db.SaveChanges();
            TempData["MuaLai"] = "Đơn hàng đã được đặt lại thành công!";
            return RedirectToAction("ChoXacNhan");
        }

        public ActionResult ChiTietDonHang(int MaDonHang)
        {
            int MaTK = Convert.ToInt32(Session["MaTK"]);
            var donHang = db.DonHangs
               .Include("ChiTietDonHangs.BienTheSanPham.SanPham")
               .Include("ChiTietDonHangs.BienTheSanPham.MauSac")
               .Include("ChiTietDonHangs.BienTheSanPham.Size")
               .FirstOrDefault(x => x.MaTaiKhoan == MaTK && x.MaDonHang == MaDonHang);
            return View(donHang);
        }

        [HttpPost]
        public ActionResult MuaHang(List<MuaHangModel> SpMua)
        {
            if (SpMua == null || SpMua.Count == 0)
            {
                TempData["Giohang"] = "Bạn cần chọn ít nhất 1 sản phẩm để có thể đặt hàng!";
                return RedirectToAction("GioHang", "GioHang");
            }
            var dsachMa = SpMua.Where(x => x.MaGioHang > 0).Select(x => x.MaGioHang).ToList();

            if (!dsachMa.Any())
            {
                TempData["Giohang"] = "Bạn cần chọn ít nhất 1 sản phẩm để có thể đặt hàng!";
                return RedirectToAction("GioHang", "GioHang");
            }
            var gioHang = db.GioHangs
                            .Where(x => dsachMa.Contains(x.MaGioHang))
                            .Include("BienTheSanPham.SanPham.DanhMuc") 
                            .Include("BienTheSanPham.SanPham.TheThao") 
                            .Include("BienTheSanPham.MauSac")
                            .Include("BienTheSanPham.Size")
                            .Include("BienTheSanPham.SanPham.SanPham_Sale.Sale") 
                            .ToList();

            if (!gioHang.Any())
            {
                TempData["Giohang"] = "Không tìm thấy sản phẩm đã chọn!";
                return RedirectToAction("GioHang", "GioHang");
            }

            foreach (var item in gioHang)
            {
                var spMua = SpMua.FirstOrDefault(x => x.MaGioHang == item.MaGioHang);
                if (spMua != null && spMua.SoLuong > 0)
                {
                    item.SoLuong = spMua.SoLuong;
                }
            }
            var saleChung = db.SanPham_Sale.Include("Sale")
                              .Where(x => x.MaSanPham == null)
                              .ToList();
            ViewBag.SaleChung = saleChung;
            return View(gioHang);
        }


        [HttpPost]
        public ActionResult DatHang(string TenNguoiNhan, string SoDienThoaiNguoiNhan, string DiaChiGiaoHang,
                             int PhuongThucThanhToan, double TongTien, List<ChiTietDatHang> DsSanPham)
        {
            int maTK = int.Parse(Session["MaTK"].ToString());
            if (DsSanPham == null || !DsSanPham.Any())
            {
                TempData["Error"] = "Đơn hàng không có sản phẩm!";
                return RedirectToAction("GioHang", "GioHang");
            }

            if (PhuongThucThanhToan == 2)
            {
                Session["DonHangTam"] = new
                {
                    TenNguoiNhan,
                    SoDienThoaiNguoiNhan,
                    DiaChiGiaoHang,
                    TongTien,
                    DsSanPham
                };

                double usd = TongTien / 26000;

                return RedirectToAction("PayWithPaypal", "Payment", new { total = usd });
            }
            try
            {
                int maTk = int.Parse(Session["MaTK"].ToString());

                var dh = new DonHang
                {
                    TenNguoiNhan = TenNguoiNhan,
                    SoDienThoaiNhan = SoDienThoaiNguoiNhan,
                    DiaChiGiaoHang = DiaChiGiaoHang,
                    PhuongThucThanhToan = PhuongThucThanhToan,
                    TongTien = (decimal)TongTien,
                    NgayDatHang = DateTime.Now,
                    TrangThaiDonHang = 1, 
                    MaTaiKhoan = maTk
                };

                db.DonHangs.Add(dh);
                db.SaveChanges(); 
                foreach (var item in DsSanPham)
                {
                    var ctdh = new ChiTietDonHang
                    {
                        MaDonHang = dh.MaDonHang,
                        MaBienThe = item.MaBienThe,
                        SoLuong = item.SoLuong,
                        DonGiaTaiThoiDiemMua = (decimal)item.GiaMua
                    };
                    db.ChiTietDonHangs.Add(ctdh);

                    var bienThe = db.BienTheSanPhams.Find(item.MaBienThe);
                    if (bienThe != null)
                    {
                        bienThe.SoLuongTonKho -= item.SoLuong;
                        if (bienThe.MaSanPham.HasValue)
                        {
                            var sanPham = db.SanPhams.Find(bienThe.MaSanPham.Value);
                            if (sanPham != null)
                            {
                                sanPham.LuotBan = (sanPham.LuotBan ?? 0) + item.SoLuong;
                            }
                        }
                    }
                }


                var dsMaBienTheMua = DsSanPham.Select(x => x.MaBienThe).ToList();
                var gioHangCuaKhach = db.GioHangs.Where(x => x.MaTaiKhoan == maTk && dsMaBienTheMua.Contains(x.MaBienThe ?? 0)).ToList();

                db.GioHangs.RemoveRange(gioHangCuaKhach);
                
                db.SaveChanges();
                Session["GioHang"] = db.GioHangs.Count(x => x.MaTaiKhoan == maTK);
                TempData["SuccessDH"] = "Đặt hàng thành công!";
                return RedirectToAction("ProfileAcc", "Account");
            }
            catch (Exception ex)
            {

                TempData["Error"] = "Có lỗi xảy ra khi đặt hàng: " + ex.Message;
                return RedirectToAction("GioHang", "GioHang");
            }
        }


        public ActionResult DoiTrangThai(int MaDonHang)
        {
            var donHang = db.DonHangs.FirstOrDefault(x=>x.MaDonHang == MaDonHang);
            var MaTK = int.Parse(Session["MaTK"].ToString());
            donHang.TrangThaiDonHang += 1;
            db.SaveChanges();
            if(db.TaiKhoans.FirstOrDefault(x=>x.MaTaiKhoan == MaTK).LoaiTaiKhoan == 0)
            {
                TempData["DoiTrangThai"] = "Đã cập nhật trạng thái đơn hàng!";
                return RedirectToAction("QuanLyDonHang", "Admin");
            }
            else
            {
                TempData["DoiTrangThai"] = "Đã cập nhật trạng thái đơn hàng!";
                return RedirectToAction("ProfileAcc", "Account");
            }
            
        }

        public ActionResult HuyDonHangAd(int MaDonHang)
        {
            var donHang = db.DonHangs.FirstOrDefault(x => x.MaDonHang == MaDonHang);
            donHang.TrangThaiDonHang = 4;
            db.SaveChanges();
            TempData["HuyDonHangAd"] = "Đã hủy đơn hàng!";
            return RedirectToAction("QuanLyDonHang", "Admin");
        }

        public ActionResult ChiTietDH(int id)
        {
            var donHang = db.DonHangs
                .Include("TaiKhoan")
                .Include("ChiTietDonHangs.BienTheSanPham.SanPham")
                .Include("ChiTietDonHangs.BienTheSanPham.SanPham.DanhMuc")
                .Include("ChiTietDonHangs.BienTheSanPham.Size")
                .Include("ChiTietDonHangs.BienTheSanPham.MauSac")
                .FirstOrDefault(x => x.MaDonHang == id);

            if (donHang == null)
            {
                return HttpNotFound();
            }

            return View(donHang);
        }

        [HttpPost]
        public ActionResult ThemVaoGioHang(int MaSanPham, int MaBienThe, int SoLuong)
        {
            
            if (Session["MaTK"] == null)
            {
                return RedirectToAction("SignIn", "Account");
            }

            int maTK = int.Parse(Session["MaTK"].ToString());

            var bienThe = db.BienTheSanPhams.FirstOrDefault(x => x.MaBienThe == MaBienThe);

            if (bienThe == null)
            {
                TempData["Error"] = "Sản phẩm không tồn tại!";
                return RedirectToAction("ChiTietSP", "Product", new { id = MaSanPham });
            }

            if (bienThe.SoLuongTonKho < SoLuong)
            {
                TempData["Error"] = "Số lượng vượt quá tồn kho!";
                return RedirectToAction("ChiTietSP", "Product", new { id = MaSanPham });
            }

            var gio = db.GioHangs.FirstOrDefault(x =>
                x.MaTaiKhoan == maTK &&
                x.MaBienThe == MaBienThe);

            if (gio != null)
            {
                gio.SoLuong += SoLuong;

                if (gio.SoLuong > bienThe.SoLuongTonKho)
                {
                    gio.SoLuong = (int)bienThe.SoLuongTonKho;
                }
            }
            else
            {
                GioHang newItem = new GioHang
                {
                    MaTaiKhoan = maTK,
                    MaBienThe = MaBienThe,
                    SoLuong = SoLuong
                };

                db.GioHangs.Add(newItem);
            }
            
            db.SaveChanges();
            Session["GioHang"] = db.GioHangs.Count(x => x.MaTaiKhoan == maTK);
            TempData["Success"] = "Đã thêm vào giỏ hàng!";
            return RedirectToAction("ChiTietSP", "Product", new { id = MaSanPham });
        }

        [HttpPost]
        public ActionResult MuaNgay(int MaSanPham, int MaBienThe, int SoLuong)
        {

            if (Session["MaTK"] == null)
            {
                return RedirectToAction("SignIn", "Account");
            }

            int maTK = int.Parse(Session["MaTK"].ToString());

            var bienThe = db.BienTheSanPhams.FirstOrDefault(x => x.MaBienThe == MaBienThe);

            if (bienThe == null)
            {
                TempData["Error"] = "Sản phẩm không tồn tại!";
                return RedirectToAction("ChiTietSP", "Product", new { id = MaSanPham });
            }

            if (bienThe.SoLuongTonKho < SoLuong)
            {
                TempData["Error"] = "Số lượng vượt quá tồn kho!";
                return RedirectToAction("ChiTietSP", "Product", new { id = MaSanPham });
            }

            var gio = db.GioHangs.FirstOrDefault(x =>
                x.MaTaiKhoan == maTK &&
                x.MaBienThe == MaBienThe);

            if (gio != null)
            {
                gio.SoLuong += SoLuong;

                if (gio.SoLuong > bienThe.SoLuongTonKho)
                {
                    gio.SoLuong = (int)bienThe.SoLuongTonKho;
                }

                db.SaveChanges();

                Session["MuaNgay"] = gio.MaGioHang;
            }
            else
            {
                GioHang newItem = new GioHang
                {
                    MaTaiKhoan = maTK,
                    MaBienThe = MaBienThe,
                    SoLuong = SoLuong
                };

                db.GioHangs.Add(newItem);
                db.SaveChanges();

                Session["MuaNgay"] = newItem.MaGioHang;
                Session["GioHang"] = db.GioHangs.Count(x => x.MaTaiKhoan == maTK);
            }

            TempData["Success"] = "Đã thêm vào giỏ hàng!";
            return RedirectToAction("GioHang", "GioHang");
        }
    }
}
