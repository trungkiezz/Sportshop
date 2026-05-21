using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_TheThao.Models
{
	public class ModelTrangChu
	{
        public List<TheThao> ListTheThao { get; set; }
        public List<SanPham> ListSanPham { get; set; }
        public List<Banner> ListBanner { get; set; }
        public List<DanhMuc> ListDanhMuc { get; set; }
    }
}