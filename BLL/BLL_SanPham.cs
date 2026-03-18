using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DAL;
using DTO;

namespace BLL
{
    public class BLL_SanPham
    {
        DAL_SanPham dalsp = new DAL_SanPham();
        public List<DTO_SanPham> getALLSP()
        {
            return dalsp.getAllSP();
        }
        public DataTable LaySPBangID(string masp)
        {
            return dalsp.LaySPBangID(masp);
        }
        public DataTable LaySPBangTen(string tensp)
        {
            return dalsp.LaySPBangTen(tensp);
        }
        public List<DTO_Loai> getAllLoai()
        {
            return dalsp.getAllLoai();
        }
        public List<DTO_NXB> getAllNXB()
        {
            return dalsp.getAllNXB();
        }
        public DataTable layThongTinSanPham()
        {
            return dalsp.layThongTinSanPham();
        }
    }
}
