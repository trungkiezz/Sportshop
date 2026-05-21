using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_TheThao.Models;

namespace Web_TheThao.Controllers
{
    public class HomeController : Controller
    {
        SportEntities1 db = new SportEntities1();
        // GET: Home
        public ActionResult Home()
        {
            var thethao = db.TheThaos.Where(x => x.NoiBat == 1 && x.An == 0).ToList();
            var mathethao = thethao.Select(x => x.MaTheThao).ToList();
            var tatCaSanPham = db.SanPhams.Where(x => mathethao.Contains((int)x.MaTheThao) && x.An == 0).ToList();
            DateTime today = DateTime.Now;
            var activeSales = db.Sales.Where(s => s.NgayBatDau <= today && s.NgayKetThuc >= today).ToList();
            var activeSaleIds = activeSales.Select(s => s.MaSale).ToList();
            var saleMappings = db.SanPham_Sale.Where(m => activeSaleIds.Contains((int)m.MaSale)).ToList();
            foreach (var sp in tatCaSanPham)
            {
                var appliedSales = saleMappings.Where(m =>
                    m.MaSanPham == sp.MaSanPham ||
                    m.MaDanhMuc == sp.MaDanhMuc ||
                    m.MaTheThao == sp.MaTheThao ||
                    m.MaGioiTinh == sp.MaGioiTinh
                ).ToList();

                if (appliedSales.Any())
                {
                    var bestSale = appliedSales
                        .Join(activeSales, m => m.MaSale, s => s.MaSale, (m, s) => s)
                        .OrderByDescending(s => s.GiaTriGiamPhanTram)
                        .FirstOrDefault();

                    if (bestSale != null)
                    {
                        sp.PhanTramGiam = bestSale.GiaTriGiamPhanTram;
                        sp.GiaKhuyenMai = sp.GiaBan - (sp.GiaBan * bestSale.GiaTriGiamPhanTram / 100);
                    }
                }
            }

            foreach (var item in thethao)
            {
                item.SanPhams = tatCaSanPham.Where(sp => sp.MaTheThao == item.MaTheThao).OrderByDescending(x => x.LuotBan).Take(4).ToList();
            }
            var model = new ModelTrangChu()
            {
                ListTheThao = thethao,
                ListSanPham = tatCaSanPham,
                ListBanner = db.Banners.Where(x => x.An == 0).ToList(),
                ListDanhMuc = db.DanhMucs.Where(x => x.An == 0).ToList()
            };

            return View(model);
        }
    }
}