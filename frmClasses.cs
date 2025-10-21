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
    public partial class frmClasses : Form
    {
        public frmClasses()
        {
            InitializeComponent();
            GetData();
        }
        public void GetData()
        {
            string qry = "SELECT dbo.tbl_class.class_id, dbo.tbl_class.class_en, dbo.tbl_class.class_kh, dbo.tbl_class.name_numberic, dbo.tbl_class.years, dbo.tbl_teacher.name_kh, dbo.tbl_batch.batch_kh FROM  dbo.tbl_class INNER JOIN dbo.tbl_teacher ON dbo.tbl_class.teacher_id = dbo.tbl_teacher.teacher_id INNER JOIN dbo.tbl_batch ON dbo.tbl_class.batch_id = dbo.tbl_batch.batch_id Where class_en LIKE @search";
            ListBox lb = new ListBox();
            lb.Items.Add(dgvId);
            lb.Items.Add(dgv_class_en);
            lb.Items.Add(dgv_class_kh);
            lb.Items.Add(dgv_numberic);
            lb.Items.Add(dgv_years);
           
            lb.Items.Add(dgv_teacher_id);
            lb.Items.Add(dgv_batch_id);


            Hashtable ht = new Hashtable();
            ht.Add("@search", "%" + txt_search.Text + "%");
            FrmMain.LoadData(qry, dgv_class, lb, ht);

        }
        public void BtnAdd_Click(object sender, EventArgs e)
        {
          FrmMain.BlurBackground(new frmAddClass());
            GetData();

        }

        public void txt_search_TextChanged(object sender, EventArgs e)
        {
            GetData();
        }

        private void dgv_class_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv_class.CurrentCell.OwningColumn.Name == "dgvedit")
            {
                frmAddClass frm = new frmAddClass();
                frm.id = Convert.ToInt32(dgv_class.CurrentRow.Cells["dgvId"].Value);
                frm.txt_class_id.Text = Convert.ToString(dgv_class.CurrentRow.Cells["dgvId"].Value);
                frm.txt_class_en.Text = Convert.ToString(dgv_class.CurrentRow.Cells["dgv_class_en"].Value);
                frm.txt_class_kh.Text = Convert.ToString(dgv_class.CurrentRow.Cells["dgv_class_kh"].Value);
                frm.txt_numberic.Text = Convert.ToString(dgv_class.CurrentRow.Cells["dgv_numberic"].Value);
                frm.Cbb_teacher.SelectedValue = Convert.ToString(dgv_class.CurrentRow.Cells["dgv_teacher_id"].Value);
                frm.Cbb_batch.SelectedValue = Convert.ToString(dgv_class.CurrentRow.Cells["dgv_batch_id"].Value);
                frm.Cbb_years.SelectedValue = Convert.ToString(dgv_class.CurrentRow.Cells["dgv_years"].Value);

                FrmMain.BlurBackground(frm);
                GetData();

            }
            if (dgv_class.CurrentCell.OwningColumn.Name == "dgvdel")
            {
                int id = Convert.ToInt32(dgv_class.CurrentRow.Cells["dgvId"].Value);
                string qry = "Delete from tbl_class Where class_id = " + id + "";

                if (MessageBox.Show("Do you want to delete?", "MESSAGE DELETE", MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Hashtable ht = new Hashtable();
                    FrmMain.SQl(qry, ht);
                    GetData();
                }
            }
        }
    }
}
