using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_ChiTietPN
    {
        public string MaPN { get; set; }
        public string MaSP { get; set; }
        public int SLDat { get; set; }
        public decimal GiaDat { get; set; }
        public decimal TTien { get; set; }
        public DTO_ChiTietPN()
        {
            
        }

        public DTO_ChiTietPN(string maPN, string maSP, int sLDat, decimal giaDat, decimal tTien)
        {
            MaPN = maPN;
            MaSP = maSP;
            SLDat = sLDat;
            GiaDat = giaDat;
            TTien = tTien;
        }
    }
}
