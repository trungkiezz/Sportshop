using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_TheThao.Models
{
	public class QuanLySanPhamModel
	{
		public IPagedList<SanPham> SanPham { get; set; }
        public List<DanhMuc> DanhMuc { get; set; }
        public List<TheThao> TheThao { get; set; }
    }
}