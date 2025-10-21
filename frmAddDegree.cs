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
    public partial class frmAddDegree : Form
    {
        public frmAddDegree()
        {
            InitializeComponent();
        }
        public int id = 0;
        public void Btn_Insert_Click(object sender, EventArgs e)
        {
            string qry = "";
            if(id == 0)
            {
                 qry = "Insert into tbl_degree (degree_id , degree_kh, degree_en) Values(@degree_id,@degree_kh,@degree_en)";
            }
            else
            {
                qry = "Update tbl_degree Set degree_kh = @degree_kh , degree_en= @degree_en Where degree_id = @id ";

            }
            Hashtable ht = new Hashtable();
            ht.Add("@id", id);
            ht.Add("@degree_id",txt_degreeid.Text);
            ht.Add("@degree_kh",txt_degreename.Text);
            ht.Add("@degree_en",txt_degreeEnglish.Text);

            if(FrmMain.SQl(qry, ht) >0)
            {
                MessageBox.Show("Saved Successfully........!");
                id = 0;
                txt_degreeid.Focus();
            }
        }

        private void txt_degreeid_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_degreename.Focus();
            }
        }

        private void txt_degreename_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_degreeEnglish.Focus();
            }
        }

        private void txt_degreeEnglish_KeyDown(object sender, KeyEventArgs e)
        {
           if (e.KeyCode == Keys.Enter)
            {
                Btn_Insert.PerformClick();
            }
           if (e.KeyCode == Keys.Enter)
            {
                txt_degreeid.Focus();
                txt_degreeid.Text = "";
                txt_degreename.Text = "";
                txt_degreeEnglish.Text = "";
            }
        }

        private void Btn_Close_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
