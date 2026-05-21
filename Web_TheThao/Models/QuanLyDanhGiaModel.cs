using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_TheThao.Models
{
	public class QuanLyDanhGiaModel
	{
		public IPagedList<DanhGia> DanhGia { get; set; }
		public int TongChoDuyet { get; set; }
		public int TongDanhGia { get; set; }
		public decimal DiemTrungBinh { get; set; }
    }
}