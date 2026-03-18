using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_ChiTietHD
    {
        public string MaHD { get; set; }
        public string MaSP { get; set; }
        public decimal DonGia { get; set; }
        public int SLMua { get; set; }
        public decimal ThanhTien { get; set; }
        public decimal TienGiam { get; set; }

        public string tenSP { get; set; } //Để lấy tên sản phẩm
        public DTO_ChiTietHD()
        {
            
        }
        public DTO_ChiTietHD(string maHD, string maSP, decimal donGia, int sLMua, decimal thanhTien, decimal tienGiam)
        {
            MaHD = maHD;
            MaSP = maSP;
            DonGia = donGia;
            SLMua = sLMua;
            ThanhTien = thanhTien;
            TienGiam = tienGiam;
        }
    }
}
