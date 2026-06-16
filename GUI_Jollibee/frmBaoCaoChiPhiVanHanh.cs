using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_Jollibee
{
    public partial class frmBaoCaoChiPhiVanHanh : Form
    {
        public frmBaoCaoChiPhiVanHanh()
        {
            InitializeComponent();
        }

        public frmBaoCaoChiPhiVanHanh(DataSet dataSet)
            : this()
        {
            LoadReport(dataSet);
        }

        private void LoadReport(DataSet dataSet)
        {
            if (dataSet == null)
                throw new ArgumentNullException("dataSet");

            BaoCaoChiPhiVanHanh1.SetDataSource(dataSet);
            crystalReportViewer1.ReportSource = BaoCaoChiPhiVanHanh1;
            crystalReportViewer1.RefreshReport();
        }
    }
}
