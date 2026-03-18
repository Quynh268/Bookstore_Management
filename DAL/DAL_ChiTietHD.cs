using DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_ChiTietHD : DBConnect
    {
        public List<DTO_ChiTietHD> layDanhSachSanPhamBanChay()
        {
            List<DTO_ChiTietHD> lst = new List<DTO_ChiTietHD>();

            if (ConnectionState.Closed == con.State)
            {
                con.Open();
            }

            string sql = "EXEC proc_layTop5SPBanChay";
            SqlCommand cmd = new SqlCommand(sql, con);

            try
            {
                SqlDataReader read = cmd.ExecuteReader();
                while (read.Read())
                {
                    DTO_ChiTietHD ct = new DTO_ChiTietHD()
                    {
                        tenSP = read[0].ToString(),
                        SLMua = Convert.ToInt32(read[1])
                    };
                    lst.Add(ct);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi: " +ex.Message);
            }
            finally
            {
                con.Close();
            }
            return lst;
        }
    }
}
