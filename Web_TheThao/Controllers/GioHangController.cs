using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_TheThao.Models;

namespace Web_TheThao.Controllers
{
    public class GioHangController : Controller
    {
        SportEntities1 db = new SportEntities1();
        // GET: GioHang
        [HttpGet]
        public ActionResult GioHang()
        {
            if (Session["MaTK"] == null)
            {
                return RedirectToAction("Login", "Account");
            }
            int MaTk = int.Parse(Session["MaTK"].ToString());
            var now = DateTime.Now;

            var gioHangList = db.GioHangs
                .Where(x => x.MaTaiKhoan == MaTk)
                .Include("BienTheSanPham.SanPham.DanhMuc")
                .Include("BienTheSanPham.SanPham.TheThao")
                .Include("BienTheSanPham.SanPham.GioiTinh")
                .Include("BienTheSanPham.MauSac")
                .Include("BienTheSanPham.Size")
                .Include("BienTheSanPham.SanPham.SanPham_Sale.Sale")
                .ToList();

            var sales = db.SanPham_Sale
                .Include("Sale")
                .Where(s => s.Sale.NgayBatDau <= now && s.Sale.NgayKetThuc >= now)
                .ToList();

            var result = gioHangList.Select(item =>
            {
                var sp = item.BienTheSanPham.SanPham;

                int saleRieng = sales
                    .Where(s =>
                        (s.MaSanPham == sp.MaSanPham ||
                         s.MaDanhMuc == sp.MaDanhMuc ||
                         s.MaTheThao == sp.MaTheThao ||
                         s.MaGioiTinh == sp.MaGioiTinh)
                    )
                    .Select(s => (int?)s.Sale.GiaTriGiamPhanTram)
                    .Max() ?? 0;
                int saleChung = sales
                    .Where(s =>
                        s.MaSanPham == null &&
                        s.MaDanhMuc == null &&
                        s.MaTheThao == null &&
                        s.MaGioiTinh == null
                    )
                    .Select(s => (int?)s.Sale.GiaTriGiamPhanTram)
                    .Max() ?? 0;

                int phanTramGiam = Math.Max(saleRieng, saleChung);

                double giaGoc = (double)(sp.GiaBan ?? 0);
                double giaSauGiam = giaGoc * (1 - phanTramGiam / 100.0);

                return new GioHangModel
                {
                    GioHang = item,
                    PhanTramGiam = phanTramGiam,
                    GiaSauGiam = giaSauGiam
                };
            }).ToList();

            ViewBag.MuaNgay = Session["MuaNgay"];
            Session.Remove("MuaNgay");
            return View(result);
        }

        public ActionResult XoaGioHang(int MaGioHang)
        {
            int MaTk = int.Parse(Session["MaTK"].ToString());
            var model = db.GioHangs.Find(MaGioHang);
            db.GioHangs.Remove(model);
            db.SaveChanges();
            TempData["XoaGioHang"] = "Xóa giỏ hàng thành công";
            Session["GioHang"] = db.GioHangs.Count(x => x.MaTaiKhoan == MaTk);
            return RedirectToAction("GioHang");
        }

    }
}