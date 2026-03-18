using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_SanPham
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public string TenTG { get; set; }
        public int NamPH { get; set; }
        public decimal GiaBan { get; set; }
        public int TonKho { get; set; }
        public string MaLoai { get; set; }
        public string MaNXB { get; set; }
        public int TinhTrang { get; set; }

        public DTO_SanPham()
        {
            
        }

        public DTO_SanPham(string maSP, string tenSP, string tenTG, int namPH, decimal giaBan, int tonKho, string maLoai, string maNXB, int tinhTrang)
        {
            MaSP = maSP;
            TenSP = tenSP;
            TenTG = tenTG;
            NamPH = namPH;
            GiaBan = giaBan;
            TonKho = tonKho;
            MaLoai = maLoai;
            MaNXB = maNXB;
            TinhTrang = tinhTrang;
        }
    }
}
