using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class DAL_NhanVien: DBConnect
    {
        public List<DTO_NhanVien> layTatCa()
        {
            List<DTO_NhanVien> lst = new List<DTO_NhanVien>();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string selectStr = "Select *From NHANVIEN";
            SqlCommand cmd = new SqlCommand(selectStr, con);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                DTO_NhanVien nv = new DTO_NhanVien()
                {
                    MaNV = read[0].ToString(),
                    TenNV = read[1].ToString(),
                    GTinhNV = read[2].ToString(),
                    SDTNV = read[3].ToString(),
                    NgaySinhNV = read.GetDateTime(5),
                    DCNV = read[5].ToString(),
                    TrangThai = read[6].ToString(),
                    TenDN = read[7].ToString()
                };
                lst.Add(nv);
            }
            con.Close();
            return lst;
        }

        public DTO_NhanVien layTheoTenDN(string tenDN)
        {
            DTO_NhanVien nv = null;
            if (ConnectionState.Closed == con.State)
                con.Open();
            string selectStr = "Select *From NHANVIEN Where TenDN = @tenDN";
            SqlCommand cmd = new SqlCommand(selectStr, con);
            cmd.Parameters.AddWithValue("@tenDN", tenDN);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                nv = new DTO_NhanVien()
                {
                    MaNV = read[0].ToString(),
                    TenNV = read[1].ToString(),
                    GTinhNV = read[2].ToString(),
                    SDTNV = read[3].ToString(),
                    NgaySinhNV = read.GetDateTime(4),
                    DCNV = read[5].ToString(),
                    TrangThai = read[6].ToString(),
                    TenDN = read[7].ToString()
                };
            }
            con.Close();
            return nv;
        }
    }
}
