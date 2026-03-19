using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTMT4_CD232193_NguyenPhucThang_DE07
{
    public partial class FormMDI : Form
    {
        public FormMDI()
        {
            InitializeComponent();
        }

        // Hàm giúp mở Form con không bị trùng lặp nhiều cửa sổ
        private void MoForm(Type formType)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.GetType() == formType)
                {
                    f.Activate();
                    return;
                }
            }
            Form frm = (Form)Activator.CreateInstance(formType);
            frm.MdiParent = this;
            frm.Show();
        }

        private void loạiPhòngToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            MoForm(typeof(FormLoaiPhong));
        }

        private void phòngToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            MoForm(typeof(FormPhong));
        }

        private void thoátToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void tìmKiếmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoForm(typeof(FormTimKiem));
        }

        private void báoCáoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoForm(typeof(FormBaoCao));
        }
    }
}
