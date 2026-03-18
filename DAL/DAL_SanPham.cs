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
    public class DAL_SanPham: DBConnect
    {
        public List<DTO_SanPham> getAllSP()
        {
            List<DTO_SanPham> lstSP = new List<DTO_SanPham>();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string conSql = "Select *From SANPHAM";
            SqlCommand cmd = new SqlCommand(conSql, con);
            using (SqlDataReader read = cmd.ExecuteReader()) //Trả về SqlDataReader đọc từng dòng kq
            {
                while (read.Read())
                {
                    DTO_SanPham dtosp = new DTO_SanPham(); //Lưu trữ thông tin 1sp
                    dtosp.MaSP = read[0].ToString();
                    dtosp.TenSP = read[1].ToString();
                    dtosp.TenTG = read[2].ToString();
                    dtosp.NamPH = (int)read[3];
                    dtosp.GiaBan = (decimal)read[4];
                    dtosp.TonKho = (int)read[5];
                    dtosp.MaLoai = read[6].ToString();
                    dtosp.MaNXB = read[7].ToString();
                    dtosp.TinhTrang = (int)read[8];

                    lstSP.Add(dtosp);
                }
            }
            if (ConnectionState.Open == con.State)
                con.Close();
            return lstSP;
        }

        public DataTable LaySPBangID(string masp)
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "Select MASP, TENSP, TENTG, NAMPH, GIABAN, TONKHO, MALOAI, MANXB, TINHTRANG From SANPHAM, NXB, LOAI " +
                "Where SANPHAM.MANXB = NXB.MANXB And SANPHAM.MALOAI = LOAI.MALOAI And MASP=@masp";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@masp", masp);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            con.Close();

            return dt;
        }

        public DataTable LaySPBangTen(string tensp)
        {
            DataTable dt = new DataTable();
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();

                string sql = "Select SANPHAM.MASP, SANPHAM.TENSP, DONGIASP.GIANHAP, DONGIASP.GIABANRA From SANPHAM " +
                    "JOIN DONGIASP ON SANPHAM.MASP = DONGIASP.MASP Where SANPHAM.TENSP = @tensp";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@tensp", tensp);

                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    dt.Load(rd);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                if (ConnectionState.Open == con.State)
                    con.Close();
            }

            return dt;
        }



        public List<DTO_Loai> getAllLoai()
        {
            List<DTO_Loai> lstLoai = new List<DTO_Loai>();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "Select *From LOAI Oder by TENLOAI ASP";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                string maloai = read[0].ToString();
                string tenloai = read[1].ToString();
                string matl = read[2].ToString();
            }
            con.Close();
            return lstLoai;
        }

        public List<DTO_NXB> getAllNXB()
        {
            List<DTO_NXB> dtonxb = new List<DTO_NXB>();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "Select *From NXB";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                string manxb = read[0].ToString();
                string tenxb = read[1].ToString();
                string dcnxb = read[2].ToString();
            }
            con.Close();
            return dtonxb;
        }

        public DataTable layThongTinSanPham()
        {
            DataTable dtSanPham = new DataTable();
            if (ConnectionState.Closed == con.State)
            {
                con.Open();
            }

            string sql = "proc_layThongTinSanPham";
            SqlCommand cmd = new SqlCommand(sql, con);
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtSanPham);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
            return dtSanPham;
        }
    }
}
