using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_Loai
    {
        public string MaLoai { get; set; }
        public string TenLoai { get; set; }
        public string MaTL { get; set; }

        public double doanhThu { get; set; } // Dùng để lấy doanh thu theo loại
        public DTO_Loai()
        {
            
        }

        public DTO_Loai(string maLoai, string tenLoai, string maTL)
        {
            MaLoai = maLoai;
            TenLoai = tenLoai;
            MaTL = maTL;
        }
    }
}
