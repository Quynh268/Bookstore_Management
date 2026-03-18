using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BLL
{
    public class BLL_NhanVien
    {
        private DAL_NhanVien nvDAL;

        public BLL_NhanVien()
        {
            nvDAL = new DAL_NhanVien();
        }
        public List<DTO_NhanVien> layTatCa()
        {
            return nvDAL.layTatCa();
        }
        public DTO_NhanVien layTheoTenDN(string tenDN)
        {
            return nvDAL.layTheoTenDN(tenDN);
        }
    }
}
