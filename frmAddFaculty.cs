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
    public partial class frmAddFaculty : Form
    {
        public frmAddFaculty()
        {
            InitializeComponent();
            this.ActiveControl = txt_faculty_id;
            this.txt_faculty_id.Focus();
        }
        public int id = 0;
        public void btn_insert_Click(object sender, EventArgs e)
        {
            string qry = "";
            if(id == 0)
            {
                qry = @"insert into tbl_faculty
                       Values
                        (@faculty_id, @faculty_en,@faculty_kh)";
            }
            else
            {
                qry = @"update tbl_faculty
                       SET
                            faculty_en = @faculty_en,
                            faculty_kh = @faculty_kh
                       Where
                            faculty_id = @id";
            }
            Hashtable ht = new Hashtable();
            ht.Add("@id ", id);
            ht.Add("@faculty_id",txt_faculty_id.Text);
            ht.Add("@faculty_en",txt_faculty_en.Text);
            ht.Add("@faculty_kh",txt_faculty_kh.Text);

            if(FrmMain.SQl(qry , ht)> 0 ) 
            {
                MessageBox.Show("Saved Successfully.......!");
                id  = 0;
                txt_faculty_id.Focus();
            }

        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            Close   ();
        }

        private void txt_faculty_id_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_faculty_en.Focus();
            }
        }

        private void txt_faculty_en_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_faculty_kh.Focus();
            }
        }

        private void txt_faculty_kh_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode== Keys.Enter)
            {
                btn_insert.PerformClick();
            }
        }
    }
}
