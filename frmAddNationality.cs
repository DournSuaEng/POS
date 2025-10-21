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
    public partial class frmAddNationality : Form
    {
        public frmAddNationality()
        {
            InitializeComponent();
            this.ActiveControl = txt_nationality_id;
            this.txt_nationality_id.Focus();
        }
        public int id = 0;
        public void btn_insert_Click(object sender, EventArgs e)
        {
            string qry = "";
            if(id == 0)
            {
                qry = "INSERT INTO tbl_nationality (nationality_id,nationality_kh,nationality_en)VALUES(@nationality_id,@nationality_kh,@nationality_en)";
            }
            else
            {
                qry = "Update tbl_nationality set  nationality_kh= @nationality_kh,nationality_en = @nationality_en Where nationality_id=@id ";
            }

            Hashtable ht = new Hashtable();
            ht.Add("@id", id);
            ht.Add("@nationality_id",txt_nationality_id.Text);
            ht.Add("@nationality_kh",txt_Nationality_Name_KH.Text);
            ht.Add("@nationality_en", txt_Nationality_name_EN.Text);

            if (FrmMain.SQl(qry, ht)> 0)
            {
                MessageBox.Show("Saved Successfully...........!");
                id = 0;
                txt_nationality_id.Focus();
            }
        }

        private void txt_nationality_id_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_Nationality_name_EN.Focus();
            }
        }

        private void txt_Nationality_name_EN_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_Nationality_Name_KH.Focus();
            }
        }

        private void txt_Nationality_Name_KH_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_insert.PerformClick();
            }
            if (e.KeyCode == Keys.Enter)
            {
                txt_nationality_id.Focus();
                txt_nationality_id.Text = "";
                txt_Nationality_name_EN.Text = "";
                txt_Nationality_Name_KH.Text = "";
            }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
