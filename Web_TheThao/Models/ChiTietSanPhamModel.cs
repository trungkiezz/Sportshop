using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_TheThao.Models
{
    public class ChiTietSanPham
    {
        public SanPham SanPham { get; set; }

        public List<Size> Sizes { get; set; }
        public List<MauSac> Colors { get; set; }

        public List<BienTheVM> BienThes { get; set; }

        public List<DanhGia> Reviews { get; set; }

        public bool LaDungCu { get; set; }
        public List<AnhSanPham> Anhs { get; set; }
        public decimal? GiaSauGiam { get; set; }
        public int? PhanTramGiam { get; set; }
    }

    public class BienTheVM
    {
        public int MaBienThe { get; set; }
        public int? MaMau { get; set; }
        public int? MaSize { get; set; }
        public int SoLuongTon { get; set; }
    }

}