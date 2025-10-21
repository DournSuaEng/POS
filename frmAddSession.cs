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
    public partial class frmAddSession : Form
    {
        public frmAddSession()
        {
            InitializeComponent();
        }
        public int id = 0;
        public void btn_insert_Click(object sender, EventArgs e)
        {
            string qry = "";
            if (id == 0)
            {
                qry = "Insert into tbl_session Values(@session_id, @session_en, @session_kh)";
            }
            else
            {
                qry = @"Update tbl_session Set 
                        session_en = @session_en,
                        session_kh = @session_kh
                        WHERE session_id = @id";
            }
            Hashtable ht = new Hashtable();
            ht.Add("@id",id);
            ht.Add("@session_id", txt_session_id.Text);
            ht.Add("@session_en", txt_session_en.Text);
            ht.Add("@session_kh", txt_session_kh.Text);

            if(FrmMain.SQl(qry, ht) > 0)
            {
                MessageBox.Show("Saved Successfully........!");
                id = 0;
                txt_session_id.Focus();
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txt_session_id_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_session_en.Focus();
            }
        }

        private void txt_session_en_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_session_kh.Focus();
            }
        }

        private void txt_session_kh_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                btn_insert.PerformClick();
            }
            if(e.KeyCode == Keys.Enter)
            {
                txt_session_id.Focus();
                txt_session_en.Text = "";
                txt_session_kh.Text = "";
            }
        }
    }
}
