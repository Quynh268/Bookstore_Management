using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_NhanVien
    {
        public string MaNV { get; set; }
        public string TenNV { get; set; }
        public string GTinhNV { get; set; }
        public string SDTNV { get; set; }
        public DateTime NgaySinhNV { get; set; }
        public string DCNV { get; set; }
        public string TrangThai { get; set; }
        public string TenDN { get; set; }

        public DTO_NhanVien()
        {
            
        }

        public DTO_NhanVien(string maNV, string tenNV, string gTinhNV, string sDTNV, DateTime ngaySinhNV, string dCNV, string trangThai, string tenDN)
        {
            MaNV = maNV;
            TenNV = tenNV;
            GTinhNV = gTinhNV;
            SDTNV = sDTNV;
            NgaySinhNV = ngaySinhNV;
            DCNV = dCNV;
            TrangThai = trangThai;
            TenDN = tenDN;
        }
    }
}
