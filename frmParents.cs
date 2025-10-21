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
    public partial class frmParents : Form
    {
        public frmParents()
        {
            InitializeComponent();
            GetData();
        }
        public void GetData()
        {
            string qry = "SELECT * from tbl_parent Where parent_en LIKE @search";
            ListBox lb = new ListBox();
            lb.Items.Add(dgvId);
            lb.Items.Add(dgv_paent_en);
            lb.Items.Add(dgv_parent_kh);
            lb.Items.Add(dgv_email) ;
            lb.Items.Add(dgv_phone);

            lb.Items.Add(dgv_address);
            lb.Items.Add(dgv_profession) ;


            Hashtable ht = new Hashtable();
            ht.Add("@search", "%" + txt_search.Text + "%");
            FrmMain.LoadData(qry, dgv_parent, lb, ht);

        }


        public void btn_Add_Click(object sender, EventArgs e)
        {
            FrmMain.BlurBackground(new frmAddParents());
            GetData();
        }
        private void frmParents_Load(object sender, EventArgs e)
        {
            GetData();
        }

        public void txt_search_TextChanged(object sender, EventArgs e)
        {
            GetData();
        }

        private void dgv_parent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv_parent.CurrentCell.OwningColumn.Name == "dgvedit")
            {
                frmAddParents frm = new frmAddParents();
                frm.id = Convert.ToInt32(dgv_parent.CurrentRow.Cells["dgvId"].Value);
                frm.txt_parent_id.Text = Convert.ToString(dgv_parent.CurrentRow.Cells["dgvId"].Value);
                frm.txt_parent_en.Text = Convert.ToString(dgv_parent.CurrentRow.Cells["dgv_paent_en"].Value);
                frm.txt_parent_kh.Text = Convert.ToString(dgv_parent.CurrentRow.Cells["dgv_parent_kh"].Value);
                frm.txt_email.Text = Convert.ToString(dgv_parent.CurrentRow.Cells["dgv_email"].Value);
                frm.txt_phone.Text = Convert.ToString(dgv_parent.CurrentRow.Cells["dgv_phone"].Value);
                frm.txt_address.Text = Convert.ToString(dgv_parent.CurrentRow.Cells["dgv_address"].Value);
                frm.txt_profession.Text = Convert.ToString(dgv_parent.CurrentRow.Cells["dgv_profession"].Value);

                FrmMain.BlurBackground(frm);
                GetData();

            }
            if (dgv_parent.CurrentCell.OwningColumn.Name == "dgvdel")
            {
                int id = Convert.ToInt32(dgv_parent.CurrentRow.Cells["dgvId"].Value);
                string qry = "Delete from tbl_parent Where parent_id = " + id + "";

                if (MessageBox.Show("Do you want to delete?", "MESSAGE DELETE", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Hashtable ht = new Hashtable();
                    FrmMain.SQl(qry, ht);
                    GetData();
                }
            }
        }
    }
}
