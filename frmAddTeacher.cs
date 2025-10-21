using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace studentEnrollmentsystem
{
    public partial class frmAddTeacher : Form
    {
        public frmAddTeacher()
        {
            InitializeComponent();
            this.ActiveControl = txt_teacherId;
            this.txt_teacherId.Focus();
          
            
           
        }
        




        public int Tid = 0;
        public int id = 0;
        
        public void btn_insert_Click(object sender, EventArgs e)
        {
           
            string qry = "";
            if (id == 0)
            {
                qry = "Insert into tbl_teacher  values(@teacher_id, @name_en, @name_kh, @birthday, @sex, @nationality_id, @address_name, @phone, @email_fb, @Card_id)";
            }
            else
            {
                qry = "Update tbl_teacher set name_en = @name_en, name_kh = @name_kh, birthday = @birthday, sex = @sex, nationality_id = @nationality_id, address_name = @address_name, phone = @phone, email_fb = @email_fb, Card_id = @Card_id Where teacher_id = @id";
            }
            

            Hashtable ht = new Hashtable();
            ht.Add("@id", id);
            ht.Add("@teacher_id",txt_teacherId.Text);
            ht.Add("@name_en", txt_nameEn.Text);
            ht.Add("@name_kh", txt_teacherKh.Text);
            ht.Add("@birthday", dtp_dob.Value.ToString());
            ht.Add("@sex",Cbb_sex.SelectedItem.ToString());
            ht.Add("@nationality_id",Convert.ToInt32(Cbb_nationality.SelectedValue));
            ht.Add("@address_name",txt_Address.Text);
            ht.Add("@phone",txt_phone.Text);
            ht.Add("@email_fb",txt_email_fb.Text);
            ht.Add("@Card_id", txt_id.Text);
                       
            if (FrmMain.SQl(qry, ht) > 0)
            {
                MessageBox.Show("Saved Successfully!");
                id = 0;
                txt_teacherId.Focus();
            }
            
           


        }




        public void frmAddTeacher_Load(object sender, EventArgs e)
        {
            string qry = "Select Nationality_id 'id' ,nationality_en 'name' From tbl_nationality";
            FrmMain.CBFill(qry, Cbb_nationality);
            
            FrmMain.CBList(qry,Cbb_sex);
            Cbb_sex.Text = "ប្រុស";


            
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txt_teacherId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_nameEn.Focus();
            }
        }

        private void txt_nameEn_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_teacherKh.Focus();
            }
        }

        private void txt_teacherKh_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                dtp_dob.Focus();
            }

        }

        private void dtp_dob_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode== Keys.Enter)
            {
                Cbb_sex.Select();
            }
        }

        private void Cbb_sex_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                Cbb_nationality.Select();
            }
        }

        private void Cbb_nationality_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode== Keys.Enter)
            {
                txt_Address.Focus();
            }
        }

        private void txt_Address_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_phone.Focus();
            }
        }

        private void txt_phone_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_email_fb.Focus();
            }
        }

        private void txt_email_fb_KeyDown(object sender, KeyEventArgs e)
        {
            if( e.KeyCode == Keys.Enter)
            {
                txt_id.Focus();
            }
        }

        private void txt_id_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                btn_insert.PerformClick();
                
                
            }
           
           
                
                
           

        }
    }
}
