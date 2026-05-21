using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_TheThao.Models
{
	public class DashboardModel
	{
		public decimal DoanhThu { get; set; }
        public int DonHang { get; set; }
        public int SanPham { get; set; }
        public int KhachHang { get; set; }
        public int Banner { get; set; }
        public int DanhMuc { get; set; }
        public int TheThao { get; set; }

        public List<SanPham> BanChay { get; set; }
        public List<BienTheSanPham> HetHang { get; set; }
        public List<string> LabelsNgay { get; set; } = new List<string>();
        public List<decimal> DataNgay { get; set; } = new List<decimal>();

    }

}