using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_TheThao.Models
{
	public class AnhSPModel
	{
		public SanPham SanPham { get; set; }
        public List<AnhSanPham> ListAnhSP { get; set; }
    }
}