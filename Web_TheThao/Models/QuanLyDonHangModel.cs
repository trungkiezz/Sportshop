using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_TheThao.Models
{
	public class QuanLyDonHangModel
	{
        public IPagedList<DonHang> DonHangs { get; set; }
		public int DoanhThu { get; set; }
		public int ChoXacNhan { get; set; }
		public int HoanThanh { get; set; }
    }
}