using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_TheThao.Models;
using PagedList;

namespace Web_TheThao.Controllers
{
    public class SaleController : Controller
    {
        SportEntities1 db = new SportEntities1();
        // GET: Sale
        public ActionResult DanhSachSale(List<int> MaDanhMuc, List<int> MaTheThao, List<int> MaGioiTinh, int?page)
        {
            int pageSize = 6;
            int pageNumber = (page ?? 1);
            var now = DateTime.Now;
            var query = db.SanPhams.Where(x => x.An == 0).AsQueryable();

            if (MaDanhMuc?.Any() == true)
                query = query.Where(x => MaDanhMuc.Contains((int)x.MaDanhMuc));

            if (MaTheThao?.Any() == true)
                query = query.Where(x => MaTheThao.Contains((int)x.MaTheThao));

            if (MaGioiTinh?.Any() == true)
                query = query.Where(x => MaGioiTinh.Contains((int)x.MaGioiTinh));

            var products = query.ToList();

            var saleAllMax = db.Sales
                .Where(s =>
                    !db.SanPham_Sale.Any(x => x.MaSale == s.MaSale) &&
                    s.NgayBatDau <= now &&
                    s.NgayKetThuc >= now
                )
                .Select(s => (int?)s.GiaTriGiamPhanTram)
                .Max() ?? 0;

            var data = products.Select(sp =>
            {
                var saleRieng = db.SanPham_Sale
                    .Where(s =>
                        (s.MaSanPham == sp.MaSanPham ||
                         s.MaDanhMuc == sp.MaDanhMuc ||
                         s.MaTheThao == sp.MaTheThao ||
                         s.MaGioiTinh == sp.MaGioiTinh) 
                        && s.Sale.NgayBatDau <= now
                        && s.Sale.NgayKetThuc >= now
                    )
                    .Select(s => (int?)s.Sale.GiaTriGiamPhanTram)
                    .Max() ?? 0;

                var saleMax = (saleRieng > saleAllMax) ? saleRieng : saleAllMax;

                return new SaleModel
                {
                    SanPham = sp,
                    SaleMax = saleMax
                };
            })
            .Where(x => x.SaleMax > 0)
            .OrderByDescending(x => x.SaleMax)
            .ToPagedList(pageNumber, pageSize);

            ViewBag.SelectedDanhMuc = MaDanhMuc;
            ViewBag.SelectedTheThao = MaTheThao;
            ViewBag.SelectedGioiTinh = MaGioiTinh;

            ViewBag.SaleMax = db.Sales.OrderByDescending(x=>x.GiaTriGiamPhanTram).Take(1).ToList();
            ViewBag.Sale = db.Sales.ToList();
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            ViewBag.TheThao = db.TheThaos.ToList();
            ViewBag.GioiTinh = db.GioiTinhs.ToList();

            return View(data);
        }
        public ActionResult ThemSale()
        {
            ViewBag.GioiTinh = db.GioiTinhs.ToList();
            ViewBag.SanPham = db.SanPhams.ToList();
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            ViewBag.TheThao = db.TheThaos.ToList();
            return View();
        }

        [HttpPost]
        public ActionResult ThemSale(string TenChuongTrinh, int? GiaTri,DateTime? NgayBatDau, DateTime? NgayKetThuc,List<int> MaSanPham, int? MaDanhMuc, int? MaTheThao, int? MaGioiTinh)
        {
            ViewBag.GioiTinh = db.GioiTinhs.ToList();
            ViewBag.SanPham = db.SanPhams.ToList();
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            ViewBag.TheThao = db.TheThaos.ToList();

            if (string.IsNullOrEmpty(TenChuongTrinh)
                || GiaTri == null || GiaTri <= 0
                || NgayBatDau == null || NgayKetThuc == null
                || NgayBatDau >= NgayKetThuc)
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin hợp lệ.";
                return View();
            }

            if ((MaSanPham == null || !MaSanPham.Any())
                && MaDanhMuc == null
                && MaTheThao == null
                && MaGioiTinh == null)
            {
                ViewBag.Error = "Vui lòng chọn phạm vi áp dụng!";
                return View();
            }

            Sale s = new Sale
            {
                TenChuongTrinh = TenChuongTrinh,
                GiaTriGiamPhanTram = GiaTri.Value,
                NgayBatDau = NgayBatDau.Value,
                NgayKetThuc = NgayKetThuc.Value
            };

            db.Sales.Add(s);
            db.SaveChanges();

            if (MaSanPham != null && MaSanPham.Any())
            {
                foreach (var maSP in MaSanPham)
                {
                    db.SanPham_Sale.Add(new SanPham_Sale
                    {
                        MaSale = s.MaSale,
                        MaSanPham = maSP
                    });
                }
            }

            if (MaDanhMuc != null)
            {
                db.SanPham_Sale.Add(new SanPham_Sale
                {
                    MaSale = s.MaSale,
                    MaDanhMuc = MaDanhMuc
                });
            }

            if (MaTheThao != null)
            {
                db.SanPham_Sale.Add(new SanPham_Sale
                {
                    MaSale = s.MaSale,
                    MaTheThao = MaTheThao
                });
            }

            if (MaGioiTinh != null)
            {
                db.SanPham_Sale.Add(new SanPham_Sale
                {
                    MaSale = s.MaSale,
                    MaGioiTinh = MaGioiTinh
                });
            }

            db.SaveChanges();

            ViewBag.Success = "Thêm chương trình sale thành công!";
            return View();
        }
        public ActionResult SuaSale(int MaSale)
        {
            var sale = db.Sales.Find(MaSale);
            var sanPhamSale = db.SanPham_Sale
                                .Where(x => x.MaSale == MaSale)
                                .ToList();
            var model = new SuaSaleModel()
            {
                Sale = sale,
                SanPham_Sale = sanPhamSale,
            };
            ViewBag.GioiTinh = db.GioiTinhs.ToList();
            ViewBag.SanPham = db.SanPhams.ToList();
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            ViewBag.TheThao = db.TheThaos.ToList();

            return View(model);
        }

        [HttpPost]
        public ActionResult SuaSale(int MaSale, string TenChuongTrinh, int? GiaTri,DateTime? NgayBatDau, DateTime? NgayKetThuc,List<int> MaSanPham, int? MaDanhMuc, int? MaTheThao, int? MaGioiTinh)
        {
            ViewBag.GioiTinh = db.GioiTinhs.ToList();
            ViewBag.SanPham = db.SanPhams.ToList();
            ViewBag.DanhMuc = db.DanhMucs.ToList();
            ViewBag.TheThao = db.TheThaos.ToList();

            var sale = db.Sales.FirstOrDefault(x => x.MaSale == MaSale);

            if (sale == null)
            {
                ViewBag.Error = "Không tìm thấy sale!";
                return View();
            }

            if (string.IsNullOrEmpty(TenChuongTrinh)
                || GiaTri == null || GiaTri <= 0
                || NgayBatDau == null || NgayKetThuc == null
                || NgayBatDau >= NgayKetThuc)
            {
                ViewBag.Error = "Dữ liệu không hợp lệ!";

                return View(new SuaSaleModel
                {
                    Sale = sale,
                    SanPham_Sale = db.SanPham_Sale
                        .Where(x => x.MaSale == MaSale)
                        .ToList()
                });
            }

            if ((MaSanPham == null || !MaSanPham.Any())
                && MaDanhMuc == null
                && MaTheThao == null
                && MaGioiTinh == null)
            {
                ViewBag.Error = "Vui lòng chọn phạm vi áp dụng!";

                return View(new SuaSaleModel
                {
                    Sale = sale,
                    SanPham_Sale = db.SanPham_Sale
                        .Where(x => x.MaSale == MaSale)
                        .ToList()
                });
            }

            sale.TenChuongTrinh = TenChuongTrinh;
            sale.GiaTriGiamPhanTram = GiaTri.Value;
            sale.NgayBatDau = NgayBatDau.Value;
            sale.NgayKetThuc = NgayKetThuc.Value;

            var oldData = db.SanPham_Sale.Where(x => x.MaSale == MaSale);
            db.SanPham_Sale.RemoveRange(oldData);

            if (MaSanPham != null && MaSanPham.Any())
            {
                foreach (var sp in MaSanPham)
                {
                    db.SanPham_Sale.Add(new SanPham_Sale
                    {
                        MaSale = MaSale,
                        MaSanPham = sp
                    });
                }
            }

            if (MaDanhMuc != null)
            {
                db.SanPham_Sale.Add(new SanPham_Sale
                {
                    MaSale = MaSale,
                    MaDanhMuc = MaDanhMuc
                });
            }

            if (MaTheThao != null)
            {
                db.SanPham_Sale.Add(new SanPham_Sale
                {
                    MaSale = MaSale,
                    MaTheThao = MaTheThao
                });
            }

            if (MaGioiTinh != null)
            {
                db.SanPham_Sale.Add(new SanPham_Sale
                {
                    MaSale = MaSale,
                    MaGioiTinh = MaGioiTinh
                });
            }

            db.SaveChanges();

            var newData = db.SanPham_Sale
                .Where(x => x.MaSale == MaSale)
                .ToList();

            ViewBag.PhamVi = "custom";

            var model = new SuaSaleModel
            {
                Sale = sale,
                SanPham_Sale = newData
            };

            ViewBag.Success = "Cập nhật sale thành công!";
            return View(model);
        }

        public ActionResult XoaSale(int MaSale)
        {
            var sale = db.Sales.Find(MaSale);
            db.SanPham_Sale.RemoveRange(db.SanPham_Sale.Where(x => x.MaSale == MaSale));
            db.Sales.Remove(sale);

            db.SaveChanges();
            TempData["SuccessXS"] = "Xóa chương trình sale thành công!";
            return RedirectToAction("QuanLySale","Admin");
        }
    }
}