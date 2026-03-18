using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_PhieuNhap
    {
        public string MaPN { get; set; }
        public DateTime NgayDat { get; set; }
        public decimal TongDat { get; set; }
        public string MaNCC { get; set; }
        public DTO_PhieuNhap()
        {
            
        }

        public DTO_PhieuNhap(string maPN, DateTime ngayDat, decimal tongDat, string maNCC)
        {
            MaPN = maPN;
            NgayDat = ngayDat;
            TongDat = tongDat;
            MaNCC = maNCC;
        }
    }
}
