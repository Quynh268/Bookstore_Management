using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_HoaDon
    {
        DAL_HoaDon DAL_HoaDon = new DAL_HoaDon();

        public List<DTO_HoaDon> layDoanhThuNam(int nam)
        {
            return DAL_HoaDon.layDoanhThuNam(nam);
        }

        public int layTongSoKhachTheoNgay(DateTime ngay)
        {
            return DAL_HoaDon.layTongSoKhachTheoNgay(ngay);
        }

        public double layDoanhThuTheoNgay(DateTime ngay)
        {
            return DAL_HoaDon.layDoanhThuTheoNgay(ngay);
        }

        public int laySoLuongSanPhamDaBanTheoNgay(DateTime ngay)
        {
            return DAL_HoaDon.laySoLuongSanPhamDaBanTheoNgay(ngay);
        }
        public List<DTO_HoaDon> layNamCoDoanhThu()
        {
            return DAL_HoaDon.layNamCoDoanhThu();
        }
        public DataTable layHoaDonTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            return DAL_HoaDon.layHoaDonTheoNgay(tuNgay, denNgay);
        }
    }
}
