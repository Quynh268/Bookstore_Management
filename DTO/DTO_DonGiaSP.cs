using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_DonGiaSP
    {
        public string MaSP { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal GiaBanRa { get; set; }
        public DateTime NgayCapNhat { get; set; }
        public DTO_DonGiaSP()
        {
            
        }

        public DTO_DonGiaSP(string maSP, decimal giaNhap, decimal giaBanRa, DateTime ngayCapNhat)
        {
            MaSP = maSP;
            GiaNhap = giaNhap;
            GiaBanRa = giaBanRa;
            NgayCapNhat = ngayCapNhat;
        }
    }
}
