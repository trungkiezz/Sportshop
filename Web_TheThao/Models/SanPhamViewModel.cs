using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_TheThao.Models
{
    public class SanPhamViewModel
    {
        public SanPham SanPham { get; set; }
        public decimal GiaSauGiam { get; set; }
        public int? PhanTramGiam { get; set; }
    }
}