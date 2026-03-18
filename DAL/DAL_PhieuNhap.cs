using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using DTO;

namespace DAL
{
    public class DAL_PhieuNhap: DBConnect
    {
        public List<DTO_PhieuNhap> getAllPN()
        {
            List<DTO_PhieuNhap> lstPN = new List<DTO_PhieuNhap>();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "Select *From PHIEUNHAP Where XULY = N'Đã giao'";
            SqlCommand cmd = new SqlCommand(sql, con);
            using (SqlDataReader read = cmd.ExecuteReader())
            {
                while (read.Read())
                {
                    string mapn = read[0].ToString();
                    DateTime ngaydat = DateTime.Parse(read[1].ToString());
                    decimal tongdat = decimal.Parse(read[2].ToString());
                    string mancc = read[3].ToString();

                    DTO_PhieuNhap pn = new DTO_PhieuNhap(mapn, ngaydat, tongdat, mancc);
                    lstPN.Add(pn);
                }
            }
            if (ConnectionState.Open == con.State)
                con.Close();
            return lstPN;
        }

        public List<DTO_PhieuNhap> getAllPNChoXN()
        {
            List<DTO_PhieuNhap> lstChoXN = new List<DTO_PhieuNhap>();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "Select *From PHIEUNHAP Where XULY = N'Đang xử lý'";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                string mapn = read[0].ToString();
                DateTime ngaydat = read.GetDateTime(1);
                decimal tongdat = Convert.ToDecimal(read[2]);
                string mancc = read[3].ToString();
                DTO_PhieuNhap pn = new DTO_PhieuNhap(mapn, ngaydat, tongdat, mancc);
                lstChoXN.Add(pn);
            }
            con.Close();
            return lstChoXN;
        }

        public List<DTO_NCC> getAllNCC()
        {
            List<DTO_NCC> lstNCC = new List<DTO_NCC>();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string conStr = "Select *From NCC";
            SqlCommand cmd = new SqlCommand(conStr, con);
            using (SqlDataReader read = cmd.ExecuteReader())
            {
                while (read.Read())
                {
                    string mancc = read[0].ToString();
                    string tenncc = read[1].ToString();
                    string dcncc = read[2].ToString();

                    DTO_NCC ncc = new DTO_NCC(mancc, tenncc, dcncc);
                    lstNCC.Add(ncc);
                }
            }           
            if (ConnectionState.Closed == con.State)
                con.Close();
            return lstNCC;
        }

        public decimal GetTongDat(string mapn)
        {
            decimal tongDat = 0;
            if (ConnectionState.Closed == con.State)
                con.Open();

            string sql = "SELECT TONGDAT FROM PHIEUNHAP WHERE MAPN = @mapn";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@mapn", mapn);

            object result = cmd.ExecuteScalar();
            if (result != null)
            {
                tongDat = Convert.ToDecimal(result);
            }
            return tongDat;
        }


        public decimal tinhTongDat(string mapn)
        {
            if (ConnectionState.Closed == con.State)
                con.Open();
            decimal tongDat = 0;
            string sql = "Select SUM(SLDAT * GIADAT) From CHITIETPN Where MAPN = @mapn";
            SqlCommand cmd = new SqlCommand (sql, con);
            cmd.Parameters.AddWithValue("@mapn", mapn);
            SqlDataReader read = cmd.ExecuteReader();
            while (read.Read())
            {
                tongDat = Convert.ToDecimal(read[0]);
            }
            con.Close();
            return tongDat;
        }

        public DataTable LayPNBangID(string mapn)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT MAPN, NGAYDAT, TONGDAT, TENNCC FROM PHIEUNHAP, NCC " +
                                                       "WHERE PHIEUNHAP.MANCC = NCC.MANCC AND MAPN = @mapn", con))
                {
                    cmd.Parameters.AddWithValue("@mapn", mapn);

                    DataTable dt = new DataTable();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                    return dt;
                }
            }
        }
        public DataTable LayCTPNBangID(string mapn)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT SANPHAM.TENSP, CHITIETPN.SLDAT, CHITIETPN.GIADAT, CHITIETPN.TTIEN " +
                                                       "FROM CHITIETPN JOIN SANPHAM ON CHITIETPN.MASP = SANPHAM.MASP " +
                                                       "WHERE CHITIETPN.MAPN = @mapn", con))
                {
                    cmd.Parameters.AddWithValue("@mapn", mapn);

                    DataTable dt = new DataTable();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }

                    return dt;
                }
            }
        }

        public string NumPNMax()
        {
            string rs = string.Empty;
            if (ConnectionState.Closed == con.State)
                con.Open();
            string conSql = "Select MAPN From PHIEUNHAP Order by MAPN DESC";
            SqlCommand cmd = new SqlCommand(conSql, con);
            rs = cmd.ExecuteScalar().ToString();
            if (ConnectionState.Open == con.State)
                con.Close();

            return rs;
        }

        public bool TaoPN(DTO_PhieuNhap pn)
        {
            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("Insert into PHIEUNHAP (MAPN, NGAYDAT, TONGDAT, MANCC) Values (@mapn, @ngaydat, @tongdat, @mancc)", con))
                {
                    cmd.Parameters.AddWithValue("@mapn", pn.MaPN);
                    cmd.Parameters.AddWithValue("@ngaydat", pn.NgayDat);
                    cmd.Parameters.AddWithValue("@tongdat", pn.TongDat);
                    cmd.Parameters.AddWithValue("@mancc", pn.MaNCC);

                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return false;
            }
            finally
            {
                con.Close();
            }
        }

        public bool TaoCTPN(DTO_ChiTietPN ctpn)
        {
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "Insert Into CHITIETPN (MAPN, MASP, SLDAT, GIADAT, TTIEN) Values (@mapn, @masp, @sldat, @giadat, @ttien)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@mapn", ctpn.MaPN);
                cmd.Parameters.AddWithValue("@masp", ctpn.MaSP);
                cmd.Parameters.AddWithValue("@sldat", ctpn.SLDat);
                cmd.Parameters.AddWithValue("@giadat", ctpn.GiaDat);
                cmd.Parameters.AddWithValue("@ttien", ctpn.TTien);

                cmd.ExecuteNonQuery();
                con.Close();
                return true;
            }
            catch
            {
                con.Close();
                return false;
            }
        }

        public bool XoaCTPN(string mapn, string tensp)
        {
            if (ConnectionState.Closed == con.State)
                con.Open();
            string query = "Delete From CHITIETPN Where MAPN = @mapn And MASP In (Select MASP From SANPHAM Where TENSP = @tensp)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@mapn", mapn);
            cmd.Parameters.AddWithValue("@tensp", tensp);
            int rowsAff = cmd.ExecuteNonQuery();
            con.Close();
            return rowsAff > 0;
        }

        public DataTable layPhieuNhapTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            DataTable dt = new DataTable("dt_NhapHang");
            if (ConnectionState.Closed == con.State)
            {
                con.Open();
            }

            string sql = "proc_layPhieuNhapTheoNgay @tuNgay, @denNgay";

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@tuNgay", tuNgay);
            cmd.Parameters.AddWithValue("@denNgay", denNgay);
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
            return dt;
        }
    }
}