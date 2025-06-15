using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_MonAn
    {
        public static string _MaMonAn;
        public static string _MaMonAn_Sua;
        public static string _TenMonAn;
        public static decimal _DonGia;
        public static decimal _SoLuongTon;
        public static string _GhiChu;

        public string MaMonAn
        {
            get { return _MaMonAn; }
            set { _MaMonAn = value; }
        }
        public string MaMonAn_Sua
        {
            get { return _MaMonAn_Sua; }
            set { _MaMonAn_Sua = value; }
        }
        public string TenMonAn
        {
            get { return _TenMonAn; }
            set { _TenMonAn = value; }
        }
        public decimal DonGia
        {
            get { return _DonGia; }
            set { _DonGia = value; }
        }
        public decimal SoLuongTon
        {
            get { return _SoLuongTon; }
            set { _SoLuongTon = value; }
        }
        public string GhiChu
        {
            get { return _GhiChu; }
            set { _GhiChu = value; }
        }
    }
}