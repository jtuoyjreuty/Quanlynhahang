using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_MonAn
    {
        public DataTable DanhSachMonAn()
        {
            return KetNoiSQL.GetData(string.Format("select * FROM MonAn"));
        }
        public DataTable DanhSachMonAnTheoGia(string MaMonAn)
        {
            return KetNoiSQL.GetData(string.Format("select * FROM MonAn WHERE MaMonAn = '" + MaMonAn + "'"));
        }
        public DataTable DanhSachTimKiem(string MaMonAn, string TenMonAn, decimal DonGia, decimal SoLuongTon, string GhiChu)
        {
            string strSQL = string.Format("select * FROM MonAn WHERE MaMonAn LIKE N'%" + MaMonAn + "%' AND TenMonAn LIKE N'%" + TenMonAn + "%' AND DonGia LIKE '%" + DonGia + "%' AND SoLuongTon LIKE '%" + SoLuongTon + "%' AND GhiChu LIKE N'%" + GhiChu + "%'");
            return KetNoiSQL.GetData(strSQL);
        }
        public void Xoa(DTO_MonAn MaMonAn)
        {
            string strSQL = "DELETE MonAn where MaMonAn = '" + MaMonAn.MaMonAn + "'";
            KetNoiSQL.ExecuteNonQuery(strSQL);
        }
        public void Sua(DTO_MonAn MaMonAn)
        {
            string strSQL = string.Format(@"UPDATE MonAn set MaMonAn = '" + MaMonAn.MaMonAn + "', TenMonAn = N'" + MaMonAn.TenMonAn + "',DonGia = " + MaMonAn.DonGia + ",SoLuongTon = " + MaMonAn.SoLuongTon + ",GhiChu = N'" + MaMonAn.GhiChu + "' where MaMonAn = '" + MaMonAn.MaMonAn_Sua + "'");
            KetNoiSQL.ExecuteNonQuery(strSQL);
        }
        public void Them(DTO_MonAn MaMonAn)
        {
            string strSQL = "INSERT INTO MonAn(MaMonAn,TenMonAn,DonGia,SoLuongTon,GhiChu) VALUES ('" + MaMonAn.MaMonAn + "',N'" + MaMonAn.TenMonAn + "'," + MaMonAn.DonGia + "," + MaMonAn.SoLuongTon + ",N'" + MaMonAn.GhiChu + "')";
            KetNoiSQL.ExecuteNonQuery(strSQL);
        }
        public int KiemTraTrung(string MaMonAn)
        {
            int i = 0;
            string strSQL = "SELECT * FROM MonAn WHERE MaMonAn = '" + MaMonAn + "'";
            DataTable dt = KetNoiSQL.GetData(strSQL);
            if (dt == null || dt.Rows.Count > 0)
            {
                i = 0;
            }
            else
            {
                i = 1;
            }
            return i;
        }
    }
}