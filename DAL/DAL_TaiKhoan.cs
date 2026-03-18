using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using DTO;
using DAL;

namespace DAL
{
    public class DAL_TaiKhoan: DBConnect
    {
        public DTO_TaiKhoan getTK(string tenDN, string mKhau)
        {
            DTO_TaiKhoan tk = null;
            if (ConnectionState.Closed == con.State)
                con.Open();
            string selectStr = "Select *From TAIKHOAN Where TENDN = @TenDN And MKHAU = @MatKhau";
            SqlCommand cmd = new SqlCommand(selectStr, con);
            cmd.Parameters.AddWithValue("@TenDN", tenDN);
            cmd.Parameters.AddWithValue("@MatKhau", mKhau);
            try
            {
                SqlDataReader read = cmd.ExecuteReader();
                if (read.Read())
                {
                    tk = new DTO_TaiKhoan()
                    {
                        TenDN = read["TENDN"].ToString(),
                        MatKhau = read["MKHAU"].ToString(),
                        VaiTro = read["VAITRO"].ToString()
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi! " + ex.Message);
            }
            finally
            {
                con.Close();
            }
            return tk;
        }
    }
}
