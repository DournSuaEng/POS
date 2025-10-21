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
    public partial class frmAddParents : Form
    {
        public frmAddParents()
        {
            InitializeComponent();
            this.ActiveControl = txt_parent_id;
            this.txt_parent_id.Focus();
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            Close();
        }
        public int id = 0;
        public void Btn_insert_Click(object sender, EventArgs e)
        {
            string qry = "";
            if(id == 0)
            {
                qry = @"insert into tbl_parent 
                     values(@parent_id, @parent_en, @parent_kh,
                      @email, @phone, @address, @profession)";
            }
            else
            {
                qry = @"update tbl_parent 
                        SET 
                        parent_en = @parent_en, parent_kh = @parent_kh,
                        email = @email, phone = @phone, address = @address,
                        profession = @profession 
                        Where 
                        parent_id = @id";
            }
            Hashtable   ht = new Hashtable();
            ht.Add("@id", id);
            ht.Add("@parent_id",txt_parent_id.Text);
            ht.Add("@parent_en", txt_parent_en.Text);
            ht.Add("@parent_kh",txt_parent_kh.Text);
            ht.Add("@email",txt_email.Text);
            ht.Add("@phone",txt_phone.Text);
            ht.Add("@address",txt_address.Text);
            ht.Add("@profession",txt_profession.Text);

            if(FrmMain.SQl(qry, ht)>0 ) 
            {
                MessageBox.Show("Saved Successfully...!");
                id = 0;
                txt_parent_id.Focus();
            }
        }

       

        private void txt_parent_id_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_parent_en.Focus();
            }
        }

        private void txt_parent_en_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_parent_kh.Focus();
            }
        }

        private void txt_parent_kh_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_email.Focus();
            }
        }

        private void txt_email_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_phone.Focus();
            }
        }

        private void txt_phone_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode== Keys.Enter)
            {
                txt_address.Focus();
            }
        }

        private void txt_address_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_profession.Focus();
            }
        }

        private void txt_profession_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Btn_insert.PerformClick();
            }
        }

        private void frmAddParents_Load(object sender, EventArgs e)
        {

        }
    }
}
