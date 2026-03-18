using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using DTO;
using DAL;

namespace BLL
{
    public class BLL_TaiKhoan
    {
        DAL_TaiKhoan tkDAL = new DAL_TaiKhoan();
        public DTO_TaiKhoan Login(string tenDN, string matKhau)
        {
            DTO_TaiKhoan tk = tkDAL.getTK(tenDN, matKhau);
            if (tk != null )
                return tk;
            return null;
        }
    }
}
