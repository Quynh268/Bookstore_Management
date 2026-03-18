using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_Loai : DBConnect
    {
        public List<DTO_Loai> layDoanhThuTheoLoai()
        {
            List<DTO_Loai> lst = new List<DTO_Loai>();

            if (ConnectionState.Closed == con.State)
            {
                con.Open();
            }

            string sql = "EXEC proc_layDoanhThuTheoTheLoai";
            SqlCommand cmd = new SqlCommand(sql, con);

            try
            {
                SqlDataReader read = cmd.ExecuteReader();
                while (read.Read())
                {

                    DTO_Loai dtTheoLoai = new DTO_Loai()
                    {
                        MaLoai = read[0].ToString(),
                        TenLoai = read[1].ToString(),
                        doanhThu = read.IsDBNull(2) ? 0 : Convert.ToDouble(read[2])
                    };
                    lst.Add(dtTheoLoai);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
            return lst;
        }
    }
}
