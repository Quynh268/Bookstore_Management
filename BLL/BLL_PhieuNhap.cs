using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using DAL;
using DTO;

namespace BLL
{
    public class BLL_PhieuNhap: DBConnect
    {
        DAL_PhieuNhap dalPN = new DAL_PhieuNhap();
        public List<DTO_PhieuNhap> getAllPN()
        {
            return dalPN.getAllPN();
        }
        public List<DTO_PhieuNhap> getAllPNChoXN()
        {
            return dalPN.getAllPNChoXN();
        }
        public List<DTO_NCC> getAllNCC()
        {
            return dalPN.getAllNCC();
        }
        public DataTable LayPNBangID(string mapn)
        {
            return dalPN.LayPNBangID(mapn);
        }
        public DataTable LayCTPNBangID(string mapn)
        {
            return dalPN.LayCTPNBangID(mapn);
        }
        public string NumPNMax()
        {
            string numMax = dalPN.NumPNMax();
            if(numMax.StartsWith("PN"))
                return numMax.Substring(2);
            return "0";
        }
        public string TaoMaPN()
        {
            string mapnMax = NumPNMax();
            int PNMax = int.Parse(mapnMax);
            int NewPNNum = PNMax + 1;
            return "PN" + NewPNNum.ToString("D3");
        }
        public bool TaoPN(DTO_PhieuNhap pn)
        {
            return dalPN.TaoPN(pn);
        }
        public bool TaoCTPN(DTO_ChiTietPN ctpn)
        {
            return dalPN.TaoCTPN(ctpn);
        }
        public decimal GetTongDat(string mapn)
        {
            return dalPN.GetTongDat(mapn);
        }
        public bool XoaCTPN(string mapn, string masp)
        {
            return dalPN.XoaCTPN(mapn, masp);
        }

        public DataTable layPhieuNhapTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            return dalPN.layPhieuNhapTheoNgay(tuNgay, denNgay);
        }
    }
}
