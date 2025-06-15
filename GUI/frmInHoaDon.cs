using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAL;
using Microsoft.Reporting.WinForms;

namespace GUI
{
    public partial class frmInHoaDon: Form
    {
        public frmInHoaDon(string MaBan, string NgayHoaDon,string MaNV,string MaKH,string TongTien)
        {
            InitializeComponent();
            string strSQL = $@"SELECT b.TenMonAn,a.DonGia,a.SoLuong,a.ThanhTien FROM HoaDon a INNER JOIN MonAn b ON a.MaMonAn = b.MaMonAn
                                 WHERE MaBan = '{MaBan}' And TrangThai = '0'";
            DataTable dtDetail = KetNoiSQL.GetData(strSQL);

            reportViewer1.LocalReport.ReportEmbeddedResource = "GUI.Report1.rdlc";
            ReportDataSource rds = new ReportDataSource("DataSet1", dtDetail);
            ReportParameter[] parameters = new ReportParameter[4];
            parameters[0] = new ReportParameter("NgayHoaDon", NgayHoaDon, true);
            parameters[1] = new ReportParameter("MaNV", MaNV, true);
            parameters[2] = new ReportParameter("MaKH", MaKH, true);
            parameters[3] = new ReportParameter("TongTien", TongTien, true);
            reportViewer1.LocalReport.SetParameters(parameters);
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(rds);
            this.reportViewer1.RefreshReport();
        }

        private void frmInHoaDon_Load(object sender, EventArgs e)
        {
        }
    }
}
