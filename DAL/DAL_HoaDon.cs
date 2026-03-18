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
    public class DAL_HoaDon : DBConnect
    {
        public List<DTO_HoaDon> layDoanhThuNam(int nam)
        {
            List<DTO_HoaDon> lst_doanhThu = new List<DTO_HoaDon>();
            if (ConnectionState.Closed == con.State)
            {
                con.Open();
            }

            string sql = "EXEC proc_layDoanhThuTheoNam @nam" ;
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@nam", nam);

            try
            {
                SqlDataReader read = cmd.ExecuteReader();
                while (read.Read())
                {
                    DateTime ngayLapHD = new DateTime(nam, read.GetInt32(0), 1);
                    DTO_HoaDon hd = new DTO_HoaDon()
                    {
                        NgayLapHD = ngayLapHD,
                        PhaiTra = read.IsDBNull(1) ? 0 : (decimal)read[1],
                    };
                    lst_doanhThu.Add(hd);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi: "+ex.Message);
            }
            finally
            {
                con.Close();
            }
            return lst_doanhThu;
        }

        public int layTongSoKhachTheoNgay(DateTime ngay)
        {
            int tongSoKhach = 0;
            string sql = "exec proc_layTongSoKhachTheoNgay @ngay";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@ngay", ngay);

            if (ConnectionState.Closed == con.State)
            {
                con.Open();
            }
            try
            {
                tongSoKhach = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            return tongSoKhach;
        }

        public double layDoanhThuTheoNgay(DateTime ngay)
        {
            double doanhThu = 0;
            string sql = "EXEC proc_layDoanhThuTheoNgay @ngay";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@ngay", ngay);

            if (ConnectionState.Closed == con.State)
            {
                con.Open();
            }
            try
            {
                doanhThu = Convert.ToDouble(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            return doanhThu;
        }

        public int laySoLuongSanPhamDaBanTheoNgay(DateTime ngay)
        {
            int soluongSP = 0;
            string sql = "EXEC proc_layTongLuongSanPhamTheoNgay @ngay";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@ngay", ngay);

            if (ConnectionState.Closed == con.State)
            {
                con.Open();
            }
            try
            {
                soluongSP = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            return soluongSP;
        }

        public List<DTO_HoaDon> layNamCoDoanhThu()
        {
            List<DTO_HoaDon> lst = new List<DTO_HoaDon>();
            if(ConnectionState.Closed == con.State)
            {
                con.Open();
            }

            string sql = "EXEC proc_layNamCoDoanhThu";
            SqlCommand cmd = new SqlCommand(sql, con);
            try
            {
                SqlDataReader read = cmd.ExecuteReader();
                while (read.Read())
                {
                    DateTime nam = new DateTime(Convert.ToInt32(read[0]), 1, 1);
                    DTO_HoaDon hd = new DTO_HoaDon()
                    {
                        NgayLapHD = nam
                    };
                    lst.Add(hd);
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

        public DataTable layHoaDonTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            DataTable dtHoaDon = new DataTable();
            if (ConnectionState.Closed == con.State)
            {
                con.Open();
            }

            string sql = "proc_layHoaDonTheoNgay @tuNgay, @denNgay";

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@tuNgay", tuNgay);
            cmd.Parameters.AddWithValue("@denNgay", denNgay);
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dtHoaDon);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
            return dtHoaDon;
        }
    }
}
