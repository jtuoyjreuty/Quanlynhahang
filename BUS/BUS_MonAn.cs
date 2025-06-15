using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class BUS_MonAn
    {
        public DataTable DanhSachMonAn()
        {
            DAL_MonAn DAL = new DAL_MonAn();
            return DAL.DanhSachMonAn();
        }
        public DataTable DanhSachMonAnTheoGia(string MaMonAn)
        {
            DAL_MonAn DAL = new DAL_MonAn();
            return DAL.DanhSachMonAnTheoGia(MaMonAn);
        }
        public DataTable DanhSachTimKiem(string MaMonAn, string TenMonAn, decimal DonGia, decimal SoLuongTon, string GhiChu)
        {
            DAL_MonAn DAL = new DAL_MonAn();
            DataTable dtList = DAL.DanhSachTimKiem(MaMonAn, TenMonAn, DonGia, SoLuongTon, GhiChu);
            return dtList;
        }
        public void Xoa(DTO_MonAn MaMonAn)
        {
            DAL_MonAn DAL = new DAL_MonAn();
            DAL.Xoa(MaMonAn);
        }
        public void Sua(DTO_MonAn MaMonAn)
        {
            DAL_MonAn DAL = new DAL_MonAn();
            DAL.Sua(MaMonAn);
        }
        public void Them(DTO_MonAn MaMonAn)
        {
            DAL_MonAn DAL = new DAL_MonAn();
            DAL.Them(MaMonAn);
        }
        public int KiemTraTrung(string MaMonAn)
        {
            DAL_MonAn DAL = new DAL_MonAn();
            int i = DAL.KiemTraTrung(MaMonAn);
            return i;
        }
    }
}