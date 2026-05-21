using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_TheThao.Models
{
	public class QuanLyKhachHangModel
	{
		public IPagedList<TaiKhoan> TaiKhoan { get; set; }
		public List<DonHang> DonHang { get; set; }
    }
}