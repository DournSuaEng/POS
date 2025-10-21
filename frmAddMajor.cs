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
    public partial class frmAddMajor : Form
    {
        public frmAddMajor()
        {
            InitializeComponent();
        }
        public int id = 0;
        public void btn_insert_Click(object sender, EventArgs e)
        {
            string qry = "";
            if(id == 0 )
            {
                qry = @"insert into tbl_major
                       values 
                        (@major_id,@major_en,@major_kh)";
            }
            else
            {
                qry = @"update tbl_major Set 
                        major_en = @major_en, 
                        major_kh = @major_kh 
                        where major_id = @id";
            }
            Hashtable ht = new Hashtable();
            ht.Add("@id", id);
            ht.Add("@major_id",txt_major_id.Text);
            ht.Add("@major_en", txt_major_en.Text);
            ht.Add("@major_kh",txt_major_kh.Text);

            if(FrmMain.SQl(qry,ht) > 0)
            {
                MessageBox.Show("Saved Successfully!");
                id = 0;
                txt_major_id.Focus();
            }
        }
    }
}
