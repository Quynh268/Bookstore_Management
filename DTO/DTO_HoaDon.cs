using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_HoaDon
    {
        public string MaHD { get; set; }
        public DateTime NgayLapHD { get; set; }
        public decimal TongTien { get; set; }
        public string MaKH { get; set; }
        public string MaNV { get; set; }
        public decimal TongTienGiam { get; set; }
        public decimal PhaiTra { get; set; }

        public DTO_HoaDon()
        {
            
        }

        public DTO_HoaDon(string maHD, DateTime ngayLapHD, decimal tongTien, string maKH, string maNV, decimal tongTienGiam, decimal phaiTra)
        {
            MaHD = maHD;
            NgayLapHD = ngayLapHD;
            TongTien = tongTien;
            MaKH = maKH;
            MaNV = maNV;
            TongTienGiam = tongTienGiam;
            PhaiTra = phaiTra;
        }
    }
}
