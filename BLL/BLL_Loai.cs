using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_Loai
    {
        DAL_Loai DAL_Loai = new DAL_Loai();
        public List<DTO_Loai> layDoanhThuTheoLoai()
        {
            return DAL_Loai.layDoanhThuTheoLoai();
        }
    }
}
