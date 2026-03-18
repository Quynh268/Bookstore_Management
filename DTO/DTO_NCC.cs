using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_NCC
    {
        public string MaNCC { get; set; }
        public string TenNCC { get; set; }
        public string DCNCC { get; set; }

        public DTO_NCC(string maNCC, string tenNCC, string dCNCC)
        {
            MaNCC = maNCC;
            TenNCC = tenNCC;
            DCNCC = dCNCC;
        }
    }
}
