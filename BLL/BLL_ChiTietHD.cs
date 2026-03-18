using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_ChiTietHD
    {
        DAL_ChiTietHD dal_CTHD = new DAL_ChiTietHD();   
        public List<DTO_ChiTietHD> layDanhSachSanPhamBanChay()
        {
            return dal_CTHD.layDanhSachSanPhamBanChay();
        }
    }
}
