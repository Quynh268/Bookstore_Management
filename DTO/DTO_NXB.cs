using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_NXB
    {
        public string MaNXB { get; set; }
        public string TENNXB { get; set; }
        public string DCNXB { get; set; }
        public DTO_NXB()
        {
            
        }

        public DTO_NXB(string maNXB, string tENNXB, string dCNXB)
        {
            MaNXB = maNXB;
            TENNXB = tENNXB;
            DCNXB = dCNXB;
        }
    }
}
