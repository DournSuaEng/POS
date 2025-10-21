using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace studentEnrollmentsystem
{
    public partial class frmCertificate : Form
    {
        public frmCertificate()
        {
            InitializeComponent();
            GetData();
        }
        public void GetData()
        {
            string qry = "SELECT dbo.tbl_certificate.certificate_id, dbo.tbl_certificate.certificate_en, dbo.tbl_certificate.certificate_kh, dbo.tbl_province.province_kh  FROM  dbo.tbl_certificate INNER JOIN dbo.tbl_province ON dbo.tbl_certificate.province_city_id = dbo.tbl_province.province_city_id Where certificate_en LIKE @search";
            ListBox lb = new ListBox();
            lb.Items.Add(dgvId);
            lb.Items.Add(dgv_certificateEn);
            lb.Items.Add(dgv_certificationKh);
            lb.Items.Add(dgv_pro_id);

            Hashtable ht = new Hashtable();
            ht.Add("@search","%"+ txt_search.Text+"%");
            FrmMain.LoadData(qry,dgv_certificate,lb,ht);

        }

        public void Btn_Add_Click(object sender, EventArgs e)
        {
            FrmMain.BlurBackground(new frmAddCertificate());
            GetData();
        }

        public void txt_search_TextChanged(object sender, EventArgs e)
        {
            GetData();
        }

        private void frmCertificate_Load(object sender, EventArgs e)
        {
            GetData();
        }

        private void dgv_certificate_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(dgv_certificate.CurrentCell.OwningColumn.Name == "dgvedit")
            {
                frmAddCertificate frm = new frmAddCertificate();
                frm.id = Convert.ToInt32(dgv_certificate.CurrentRow.Cells["dgvId"].Value);
                frm.txt_Cer_id.Text = Convert.ToString(dgv_certificate.CurrentRow.Cells["dgvId"].Value);
                frm.txt_cer_en.Text = Convert.ToString(dgv_certificate.CurrentRow.Cells["dgv_certificateEn"].Value);
                frm.txt_cer_kh.Text = Convert.ToString(dgv_certificate.CurrentRow.Cells["dgv_certificationKh"].Value);
                frm.Cbb_pro.SelectedValue = Convert.ToString(dgv_certificate.CurrentRow.Cells["dgv_pro_id"].Value);
                FrmMain.BlurBackground(frm);
                GetData();

            }
            if(dgv_certificate.CurrentCell.OwningColumn.Name == "dgvdel")
            {
                int id = Convert.ToInt32(dgv_certificate.CurrentRow.Cells["dgvId"].Value);
                string qry = "Delete from tbl_certificate Where certificate_id = " + id + "";
               
                if(MessageBox.Show("Do you want to delete?","MESSAGE DELETE",MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    Hashtable ht = new Hashtable();
                    FrmMain.SQl(qry, ht);
                }
            }
        }
    }
}
