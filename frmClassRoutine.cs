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
    public partial class frmClassRoutine : Form
    {
        public frmClassRoutine()
        {
            InitializeComponent();
            GetData();
        }
        public void GetData()
        {
            // Define your SQL query
            string qry = @"SELECT dbo.tbl_class_routine.class_routine_id, dbo.tbl_class.class_kh, dbo.tbl_subject.subject_kh, dbo.tbl_class_routine.time_start, dbo.tbl_class_routine.time_end, dbo.tbl_class_routine.time_start_min, dbo.tbl_class_routine.time_end_min, dbo.tbl_class_routine.day FROM dbo.tbl_class_routine INNER JOIN dbo.tbl_class ON dbo.tbl_class_routine.class_id = dbo.tbl_class.class_id INNER JOIN dbo.tbl_subject ON dbo.tbl_class_routine.subject_id = dbo.tbl_subject.subject_id AND dbo.tbl_class.class_id = dbo.tbl_subject.class_id WHERE time_start LIKE @search";

            
            ListBox lb = new ListBox();
            lb.Items.Add(dgvId);
            lb.Items.Add(dgv_class_id);
            lb.Items.Add(dgv_subject_id);
            lb.Items.Add(dgv_time_start);
            lb.Items.Add(dgv_time_end);
            lb.Items.Add(dgv_start_min);
            lb.Items.Add(dgv_time_end_min);
            lb.Items.Add(dgv_days);

            // Create a Hashtable to hold your parameters
            Hashtable ht = new Hashtable();
            ht.Add("@search", "%" + txt_search.Text + "%"); // Assuming txt_search is a valid TextBox control
            FrmMain.LoadData(qry, dgv_classroutine, lb, ht);
            
        }


        public void guna2Button1_Click(object sender, EventArgs e)
        {
           FrmMain.BlurBackground(new frmAddClassRoutine());
            GetData();
        }

        public void txt_search_TextChanged(object sender, EventArgs e)
        {
            GetData();
        }
        
        private void frmClassRoutine_Load(object sender, EventArgs e)
        {
            GetData();
        }

        private void dgv_classroutine_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv_classroutine.CurrentCell.OwningColumn.Name == "dgvedit")
            {
                frmAddClassRoutine frm = new frmAddClassRoutine();
                frm.id = Convert.ToInt32(dgv_classroutine.CurrentRow.Cells["dgvId"].Value);
                frm.Cid = Convert.ToInt32(dgv_classroutine.CurrentRow.Cells["dgvId"].Value);
               // frm.cbb_class.SelectedValue = Convert.ToString(dgv_classroutine.CurrentRow.Cells["dgv_class_id"].Value);
               // frm.cbb_subject.Text = Convert.ToString(dgv_classroutine.CurrentRow.Cells["dgv_subject_id"].Value);
                frm.txt_time_start.Text = Convert.ToString(dgv_classroutine.CurrentRow.Cells["dgv_time_start"].Value);

                frm.txt_time_end.Text = Convert.ToString(dgv_classroutine.CurrentRow.Cells["dgv_time_end"].Value);
                frm.txt_start_min.Text = Convert.ToString(dgv_classroutine.CurrentRow.Cells["dgv_start_min"].Value);
                frm.txt_end_min.Text = Convert.ToString(dgv_classroutine.CurrentRow.Cells["dgv_time_end_min"].Value);
               // frm.cbb_days.Text = Convert.ToString(dgv_classroutine.CurrentRow.Cells["dgv_days"].Value);
              
                FrmMain.BlurBackground(frm);
                GetData();

            }
            if (dgv_classroutine.CurrentCell.OwningColumn.Name == "dgvdel")
            {
                int id = Convert.ToInt32(dgv_classroutine.CurrentRow.Cells["dgvId"].Value);
                string qry = "Delete from tbl_class_routine Where class_routine_id=" + id + "";
                Hashtable ht = new Hashtable();
                if (MessageBox.Show("Do you want to delete?", "Delete Successfully", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    FrmMain.SQl(qry, ht);
                }



                GetData();
            }
        }
    }
}
