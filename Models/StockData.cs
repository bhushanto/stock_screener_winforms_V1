using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stockStock.Models
{
    public class StockData
    {
        public int SerialNumber { get; set; }
        public string? StockName { get; set; }
        public string Sector { get; set; }
        public double ATH { get; set; }
        public double Price { get; set; }
        public string PercentageChange { get; set; }
    }
}
