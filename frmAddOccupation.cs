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
    public partial class frmAddOccupation : Form
    {
        public frmAddOccupation()
        {
            InitializeComponent();
        }
        public int id = 0;

        public void btn_insert_Click(object sender, EventArgs e)
        {
            string qry = "";
            if(id == 0)
            {
                qry = @"insert into tbl_occupation values(@occupation_id , @occupation_en,@occupation_kh)";
            }
            else
            {
                qry = @"update tbl_occupation Set
                      occupation_en = @occupation_en ,
                      occupation_kh = @occupation_kh
                      where occupation_id = @id";
            }
            Hashtable ht = new Hashtable();
            ht.Add("@id", id);
            ht.Add("@occupation_id",txt_occupation_id.Text);
            ht.Add("@occupation_en", txt_occupation_en.Text);
            ht.Add("@occupation_kh",txt_occupation_kh.Text);

           if(MessageBox.Show("Saved successfullY", "Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                FrmMain.SQl(qry, ht);
                id = 0;
                txt_occupation_id.Focus();
            }

        }
    }
}
