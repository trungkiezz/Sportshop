using PayPalCheckoutSdk.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Web_TheThao.Models;
using System.Globalization;

namespace Web_TheThao.Controllers
{
    public class PaymentController : Controller
    {
        SportEntities1 db = new SportEntities1();
        // GET: Payment
        public async Task<string> CreateOrder(decimal total)
        {
            string scheme = Request.Headers["X-Forwarded-Proto"] ?? Request.Url.Scheme;
            string baseUrl = scheme + "://" + Request.Url.Authority;
            var request = new OrdersCreateRequest();
            request.Prefer("return=representation");

            request.RequestBody(new OrderRequest()
            {
                CheckoutPaymentIntent = "CAPTURE",
                PurchaseUnits = new List<PurchaseUnitRequest>
            {
                new PurchaseUnitRequest
                {
                    AmountWithBreakdown = new AmountWithBreakdown
                    {
                        CurrencyCode = "USD",
                        Value = total.ToString("F2", CultureInfo.InvariantCulture)
                    }
                }
            },
                ApplicationContext = new ApplicationContext
                {
                    ReturnUrl = baseUrl + "/Payment/Success",
                    CancelUrl = baseUrl + "/Payment/Cancel"
                }
            });

            var response = await PayPalClient.client().Execute(request);
            var result = response.Result<Order>();

            return result.Links.First(x => x.Rel == "approve").Href;
        }

        public async Task<ActionResult> PayWithPaypal(decimal total)
        {
            try
            {
                string url = await CreateOrder(total);
                return Redirect(url);
            }
            catch (Exception ex)
            {
                return Content(ex.ToString());
            }
        }

        public async Task<ActionResult> Success(string token)
        {
            var request = new OrdersCaptureRequest(token);
            request.RequestBody(new OrderActionRequest());

            var response = await PayPalClient.client().Execute(request);
            var result = response.Result<Order>();

            if (result.Status == "COMPLETED")
            {
                var data = Session["DonHangTam"];
                if (data == null) return RedirectToAction("Index", "Home");

                dynamic dhTam = data;

                int maTk = int.Parse(Session["MaTK"].ToString());

                var dh = new DonHang
                {
                    TenNguoiNhan = dhTam.TenNguoiNhan,
                    SoDienThoaiNhan = dhTam.SoDienThoaiNguoiNhan,
                    DiaChiGiaoHang = dhTam.DiaChiGiaoHang,
                    PhuongThucThanhToan = 2,
                    TongTien = (decimal)dhTam.TongTien,
                    NgayDatHang = DateTime.Now,
                    TrangThaiDonHang = 1, 
                    MaTaiKhoan = maTk
                };

                db.DonHangs.Add(dh);
                db.SaveChanges();

                foreach (var item in dhTam.DsSanPham)
                {
                    int maBienTheItem = (int)item.MaBienThe;

                    var ctdh = new ChiTietDonHang
                    {
                        MaDonHang = dh.MaDonHang,
                        MaBienThe = maBienTheItem,
                        SoLuong = item.SoLuong,
                        DonGiaTaiThoiDiemMua = (decimal)item.GiaMua
                    };
                    db.ChiTietDonHangs.Add(ctdh);

                    var cartItem = db.GioHangs.FirstOrDefault(x => x.MaTaiKhoan == maTk && x.MaBienThe == maBienTheItem);
                    if (cartItem != null)
                    {
                        db.GioHangs.Remove(cartItem);
                    }
                }

                db.SaveChanges();


                Session["GioHang"] = db.GioHangs.Count(x => x.MaTaiKhoan == maTk);
                Session.Remove("DonHangTam");
                TempData["Success"] = "Thanh toán thành công!";

                return RedirectToAction("TatCaDonHang", "Order");
            }

            return View("Fail");
        }

        public ActionResult Cancel()
        {
            return View();
        }
    }
}