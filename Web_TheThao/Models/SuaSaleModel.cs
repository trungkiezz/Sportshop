using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_TheThao.Models
{
	public class SuaSaleModel
	{
		public Sale Sale { get; set; }
        public List<SanPham_Sale> SanPham_Sale { get; set; }
    }
}