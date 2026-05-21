using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Razor.Tokenizer.Symbols;
using System.Web.UI;
using Web_TheThao.Models;

namespace Web_TheThao.Controllers
{
    public class ProductController : Controller
    {
        SportEntities1 db = new SportEntities1();
        // GET: Product
        [HttpGet]
        public ActionResult DanhSachSP(int? id,string timkiem, string sortBy, List<int> DanhMucIds, List<int> Sports, List<int> Genders, List<int> Sizes, int page = 1)
        {
            var SP = db.SanPhams.Where(x => x.An == 0).Include("DanhMuc").Include("TheThao").Include("GioiTinh").AsQueryable();

            ViewBag.DanhMuc = db.DanhMucs.ToList();
            ViewBag.Sports = db.TheThaos.ToList();
            ViewBag.Genders = db.GioiTinhs.ToList();
            ViewBag.Sizes = db.Sizes.ToList();

            if (!string.IsNullOrEmpty(timkiem))
            {
                SP = SP.Where(sp => sp.TenSanPham.Contains(timkiem));
                ViewBag.TimKiem = $"{timkiem}";
                ViewBag.KeyTimKiem = timkiem;
            }

            if (DanhMucIds != null && DanhMucIds.Any())
            {
                SP = SP.Where(x => DanhMucIds.Contains((int)x.MaDanhMuc));
            }

            if (Sports != null && Sports.Any())
            {
                SP = SP.Where(x => Sports.Contains((int)x.MaTheThao));
            }

            if (Genders != null && Genders.Any())
            {
                SP = SP.Where(x => Genders.Contains((int)x.MaGioiTinh));
            }

            if (Sizes != null && Sizes.Any())
            {
                SP = SP.Where(sp =>
                    sp.BienTheSanPhams.Any(bt =>
                        Sizes.Contains((int)bt.MaSize) &&
                        bt.SoLuongTonKho > 0
                    )
                );
            }

            ViewBag.SelectedSizes = Sizes;
            ViewBag.SelectedDanhMuc = DanhMucIds;
            ViewBag.SelectedSports = Sports;
            ViewBag.SelectedGenders = Genders;

            ViewBag.SortBy = sortBy;
            switch (sortBy)
            {
                case "giatang":
                    SP = SP.OrderBy(sp => sp.GiaBan);
                    break;
                case "giagiam":
                    SP = SP.OrderByDescending(sp => sp.GiaBan);
                    break;
                case "tenaz":
                    SP = SP.OrderBy(sp => sp.TenSanPham);
                    break;
                case "tenza":
                    SP = SP.OrderByDescending(sp => sp.TenSanPham);
                    break;
            }
            if (string.IsNullOrEmpty(sortBy))
            {
                SP = SP.OrderBy(sp => sp.MaSanPham);
            }

            int Soluongsp = 6;
            int Tongsp = SP.Count();
            int Tongtrang = (int)Math.Ceiling((double)Tongsp / Soluongsp);

            var now = DateTime.Now;

            var data = SP.Skip((page - 1) * Soluongsp)
                         .Take(Soluongsp)
                         .ToList()
                         .Select(sp =>
                         {
                             var sales = db.SanPham_Sale
                                 .Where(sps =>
                                     (sps.MaSanPham == sp.MaSanPham ||
                                      sps.MaDanhMuc == sp.MaDanhMuc ||
                                      sps.MaTheThao == sp.MaTheThao) ||
                                      sps.MaGioiTinh == sp.MaGioiTinh
                                     &&
                                     sps.Sale.NgayBatDau <= now &&
                                     sps.Sale.NgayKetThuc >= now
                                 )
                                 .Select(sps => sps.Sale)
                                 .ToList();

                             var bestSale = sales
                                 .OrderByDescending(s => s.GiaTriGiamPhanTram)
                                 .FirstOrDefault();

                             decimal giaGoc = sp.GiaBan ?? 0;
                             decimal giaSau = giaGoc;
                             int? percent = null;

                             if (bestSale != null)
                             {
                                 percent = bestSale.GiaTriGiamPhanTram;
                                 giaSau = giaGoc - (giaGoc * percent.Value / 100);
                             }

                             return new SanPhamViewModel
                             {
                                 SanPham = sp,
                                 GiaSauGiam = giaSau,
                                 PhanTramGiam = percent
                             };
                         })
                         .ToList();
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = Tongtrang;
            return View(data);
        }
        

        [HttpGet]
        public ActionResult ChiTietSP(int id)
        {
             var sp = db.SanPhams.FirstOrDefault(x => x.MaSanPham == id);
             if (sp == null) return HttpNotFound();

             var vm = new ChiTietSanPham();

             vm.SanPham = sp;
             vm.LaDungCu = (sp.MaDanhMuc == 3);
            var bienThesQuery = db.BienTheSanPhams
                .Where(bt => bt.MaSanPham == id);

            vm.Sizes = bienThesQuery
                .Where(bt => bt.MaSize != null)
                .Select(bt => bt.Size)
                .Distinct()
                .ToList();

            vm.Colors = bienThesQuery
                .Where(bt => bt.MaMau != null)
                .Select(bt => bt.MauSac)
                .Distinct()
                .ToList();

            vm.Anhs = db.AnhSanPhams
                .Where(x => x.MaSanPham == id)
                .ToList();

            vm.BienThes = db.BienTheSanPhams
                 .Where(bt => bt.MaSanPham == id)
                 .Select(bt => new BienTheVM
                 {
                     MaBienThe = bt.MaBienThe,
                     MaMau = bt.MaMau,
                     MaSize = bt.MaSize,
                     SoLuongTon = (int)bt.SoLuongTonKho
                 })
                 .ToList();

            vm.Reviews = db.DanhGias
                 .Include("TaiKhoan")
                 .Where(x => x.MaSanPham == id && x.An == 1)
                 .OrderByDescending(x => x.NgayDanhGia)
                 .ToList();

            var now = DateTime.Now;

            var sales = db.SanPham_Sale
                .Where(sps =>
                    (sps.MaSanPham == sp.MaSanPham ||
                     sps.MaDanhMuc == sp.MaDanhMuc ||
                     sps.MaTheThao == sp.MaTheThao) ||
                     sps.MaGioiTinh == sp.MaGioiTinh
                    &&
                    sps.Sale.NgayBatDau <= now &&
                    sps.Sale.NgayKetThuc >= now
                )
                .Select(sps => sps.Sale)
                .ToList();

            var bestSale = sales
                .OrderByDescending(s => s.GiaTriGiamPhanTram)
                .FirstOrDefault();

            if (bestSale != null)
            {
                vm.PhanTramGiam = bestSale.GiaTriGiamPhanTram;

                decimal giaGoc = sp.GiaBan ?? 0;
                vm.GiaSauGiam = giaGoc - (giaGoc * bestSale.GiaTriGiamPhanTram / 100);
            }

            return View(vm);
        }

        public ActionResult DanhGiaSP(int MaDonHang)
        {
            var dh = db.DonHangs
        .Include("ChiTietDonHangs.BienTheSanPham.SanPham")
        .FirstOrDefault(x => x.MaDonHang == MaDonHang);

            return View(dh);
        }

        [HttpPost]
        public ActionResult DanhGiaSP(FormCollection form, int MaDonHang)
        {
            var maTKSession = Session["MaTK"];

            if (maTKSession == null)
            {
                return RedirectToAction("SignIn", "Account");
            }

            int maTaiKhoan = int.Parse(maTKSession.ToString());

            var chiTiet = db.ChiTietDonHangs
                .Where(x => x.MaDonHang == MaDonHang)
                .ToList();


            var danhSachSP = chiTiet
                .Select(x => x.BienTheSanPham.MaSanPham)
                .Distinct()
                .ToList();

            foreach (var maSP in danhSachSP)
            {
                string diemStr = form["SoDiem_" + maSP];
                string noiDung = form["NoiDung_" + maSP];

                if (!string.IsNullOrEmpty(diemStr))
                {
                    int soDiem = int.Parse(diemStr);

                    var daDanhGia = db.DanhGias.Any(x =>
                        x.MaSanPham == maSP &&
                        x.MaTaiKhoan == maTaiKhoan &&
                        x.MaDonHang == MaDonHang
                    );

                    if (!daDanhGia)
                    {
                        DanhGia dg = new DanhGia
                        {
                            SoDiem = soDiem,
                            NoiDungDanhGia = noiDung,
                            NgayDanhGia = DateTime.Now,
                            MaTaiKhoan = maTaiKhoan,
                            MaSanPham = maSP,
                            MaDonHang = MaDonHang,
                            An = 0
                        };

                        db.DanhGias.Add(dg);
                    }
                }
            }

            db.SaveChanges();

            TempData["Success"] = "Đánh giá thành công!";
            return RedirectToAction("TatCaDonHang", "Order");
        }

        [HttpGet]

        public ActionResult XemDanhGia(int MaDonHang)
        {
            var maTK = Session["MaTK"];
            if (maTK == null)
                return RedirectToAction("Login", "Account");

            int maTaiKhoan = int.Parse(maTK.ToString());

            var danhGia = db.ChiTietDonHangs
                .Where(ct => ct.MaDonHang == MaDonHang)
                .Select(ct => ct.BienTheSanPham.SanPham)
                .SelectMany(sp => sp.DanhGias)
                .Where(dg => dg.MaTaiKhoan == maTaiKhoan)
                .Distinct()
                .ToList();

            return View(danhGia);
        }
    }
}