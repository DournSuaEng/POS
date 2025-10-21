using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace studentEnrollmentsystem
{
    public partial class frmBatch : Form
    {
        public MessageBoxIcon Message { get; private set; }

        public frmBatch()
        {
            InitializeComponent();
            GetData();
        }

        public void GetData()
        {
            string qry = "SELECT * FROM [dbo].[tbl_batch] WHERE batch_en LIKE @search";
            ListBox lb = new ListBox();
           
            lb.Items.Add(dgvid);
            lb.Items.Add(dgvnameEn);
            lb.Items.Add(dgvNameKh);

            Hashtable ht = new Hashtable();
            ht.Add("@search", "%" + txt_search.Text + "%");
            

            FrmMain.LoadData(qry, dgvBatch, lb, ht);
        }

        public void btnAdd_Click(object sender, EventArgs e)
        {
            /*frmAddBatch sub = new frmAddBatch();
            sub.ShowDialog();*/

            FrmMain.BlurBackground(new frmAddBatch());

            this.GetData();
        }

        public void txt_search_TextChanged(object sender, EventArgs e)
        {
            this.GetData();
        }

        private void frmBatch_Load(object sender, EventArgs e)
        {
            this.GetData();
        }

        private void dgvBatch_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvBatch.CurrentCell.OwningColumn.Name == "dgvedit")
            {
                //this is change as we have to set form text propties before open
                frmAddBatch frm = new frmAddBatch();
                frm.Batchid = Convert.ToInt32(dgvBatch.CurrentRow.Cells["dgvid"].Value);
                frm.txt_id.Text = Convert.ToString(dgvBatch.CurrentRow.Cells["dgvid"].Value);
                frm.txt_name_Khmer.Text = Convert.ToString(dgvBatch.CurrentRow.Cells["dgvNameKh"].Value);
                frm.txt_name_english.Text = Convert.ToString(dgvBatch.CurrentRow.Cells["dgvNameEn"].Value);
                FrmMain.BlurBackground(frm);
                GetData();

            }
            if (dgvBatch.CurrentCell.OwningColumn.Name == "dgvdel")
            {
                int id = Convert.ToInt32(dgvBatch.CurrentRow.Cells["dgvid"].Value);
                string qry = "DELETE FROM tbl_batch WHERE batch_id=" + id + "";
                Hashtable ht = new Hashtable();
                FrmMain.SQl(qry, ht);
                MessageBox.Show("Delete Successfully....!");
               
                GetData();
            }
        }

    }
}
