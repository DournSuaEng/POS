using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace studentEnrollmentsystem
{
    public partial class frmAddStudents : Form
    {
        public frmAddStudents()
        {
            InitializeComponent();
            this.ActiveControl = txt_student_id;
            this.txt_student_id.Focus();
        }

        byte[] imageByteArray;
        public void btn_Brow_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog dlg = new OpenFileDialog();
                dlg.Filter = "JPG Files (*.jpg)|*.jpg|GIF Files (*.gif)|*.gif|All Files (*.*)|*.*";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    pb_students.Image = Image.FromFile(dlg.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Please Add Picture!");
            }
        }

        public int id = 0;

        public void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                string qry = "";
                if (id == 0)
                {
                    
                    qry = @"INSERT INTO tbl_student 
                   
                    VALUES
                      (@student_id, @ID, @student_en, @student_kh, @dob, @sex, @nationality_id, @pob, 
                     @address, @phone_number, @email_fb, @father_name, @father_tel, @mother_name, 
                     @mother_tel, @class_id, @section_id, @parent_id, @photo, @registerdate, @regiterplace)";
                    
                }
                else
                {
                    qry = @"UPDATE tbl_student 
                    SET ID = @ID, student_en = @student_en, student_kh = @student_kh, dob = @dob,
                        sex = @sex, nationality_id = @nationality_id, pob = @pob, address = @address, 
                        phone_number = @phone_number, email_fb = @email_fb, father_name = @father_name, 
                        father_tel = @father_tel, mother_name = @mother_name, mother_tel = @mother_tel, 
                        class_id = @class_id, section_id = @section_id, parent_id = @parent_id, 
                        photo = @photo, registerdate = @registerdate, regiterplace = @regiterplace 
                    WHERE student_id = @student_id_param";
                }

                Image temp = new Bitmap(pb_students.Image);
                MemoryStream ms = new MemoryStream();
                temp.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                byte[] imageByteArray = ms.ToArray();

                Hashtable ht = new Hashtable()
                
        {
            { "@student_id_param", id },
            { "@student_id", txt_student_id.Text },
            { "@ID", txt_id.Text },
            { "@student_en", txt_nameEN.Text },
            { "@student_kh", txt_nameKh.Text },
            { "@dob", Convert.ToDateTime(dob.Text) },
            { "@sex", Cbb_sex.SelectedItem.ToString() },
            { "@nationality_id", Convert.ToInt32(Cbb_nationality.SelectedValue) },
            { "@pob", txt_pob.Text },
            { "@address", txt_address.Text },
            { "@phone_number", txt_phonenumber.Text },
            { "@email_fb", txt_email_Fb.Text },
            { "@father_name", txt_father.Text },
            { "@father_tel", txt_father_tel.Text },
            { "@mother_name", txt_mother.Text },
            { "@mother_tel", txt_motherTel.Text },
            { "@class_id", Convert.ToInt32(Cbb_class.SelectedValue) },
            { "@section_id", Convert.ToInt32(Cbb_section.SelectedValue) },
            { "@parent_id", Convert.ToInt32(Cbb_parent.SelectedValue) },
            { "@photo", imageByteArray },
            { "@registerdate", Convert.ToDateTime(RegisterDate.Text) },
            { "@regiterplace", txt_Register_of_Place.Text }
        };

                if (FrmMain.SQl(qry, ht) > 0)
                {
                    MessageBox.Show("Saved Successfully....!","MS",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    id = 0;
                    txt_student_id.Focus();
                    Cbb_nationality.SelectedValue = -1;
                    Cbb_sex.SelectedIndex = -1;
                    Cbb_parent.SelectedValue = -1;
                    Cbb_parent.SelectedValue = 0;
                    StuId = 0;
                    pb_students.Image = studentEnrollmentsystem.Properties.Resources.icons8_add_48;
                    // Clear other fields as necessary
                }
                else
                {
                    MessageBox.Show("Save Failed. Please try again.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        public int StuId = 0;
        public void frmAddStudents_Load(object sender, EventArgs e)
        {
            string qry = @"select nationality_id 'id', nationality_en 'name' From tbl_nationality";
            FrmMain.CBFill(qry, Cbb_nationality);
             qry = @"select class_id 'id', class_en 'name' From tbl_class";
            FrmMain.CBFill(qry, Cbb_class);
            qry = @"select section_id 'id', section_en 'name' From tbl_section";
            FrmMain.CBFill(qry, Cbb_section) ;
            qry = @"select parent_id 'id', parent_en 'name' From tbl_parent";
            FrmMain.CBFill (qry, Cbb_parent) ;
            FrmMain.CBList(qry, Cbb_sex);
           

            if (StuId > 0)
            {
                Cbb_nationality.SelectedValue = StuId;
                Cbb_class.SelectedValue = StuId;
                Cbb_section.SelectedValue = StuId;
                Cbb_parent.SelectedValue = StuId;   
            }
            if(id > 0)
            {
                ForUpdateLoadData();
            }

        }

        private void ForUpdateLoadData()
        {
            string qry = "select * from tbl_student where student_id =" + id + "";
            SqlCommand cmd = new SqlCommand(qry, FrmMain.conn);
            SqlDataAdapter da   = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if(dt.Rows.Count > 0)
            {
                txt_student_id.Text = dt.Rows[0]["student_id"].ToString();
                txt_id.Text = dt.Rows[0]["ID"].ToString();
                txt_nameEN.Text = dt.Rows[0]["student_en"].ToString();
                txt_nameKh.Text = dt.Rows[0]["student_kh"].ToString();
                dob.Text = dt.Rows[0]["dob"].ToString();
                Cbb_sex.Text = dt.Rows[0]["sex"].ToString();
                Cbb_nationality.SelectedValue = dt.Rows[0]["nationality_id"].ToString();
                txt_pob.Text = dt.Rows[0]["pob"].ToString();
                txt_address.Text = dt.Rows[0]["address"].ToString();
                txt_phonenumber.Text = dt.Rows[0]["phone_number"].ToString();
                txt_email_Fb.Text = dt.Rows[0]["email_fb"].ToString();
                txt_father.Text = dt.Rows[0]["father_name"].ToString();
                txt_father_tel.Text = dt.Rows[0]["father_tel"].ToString();
                txt_mother.Text = dt.Rows[0]["mother_name"].ToString();
                txt_motherTel.Text = dt.Rows[0]["mother_tel"].ToString();
                Cbb_class.SelectedValue = dt.Rows[0]["class_id"].ToString();
                Cbb_section.SelectedValue = dt.Rows[0]["section_id"].ToString();
                Cbb_parent.SelectedValue = dt.Rows[0]["parent_id"].ToString();
                RegisterDate.Text = dt.Rows[0]["registerdate"].ToString();
                txt_Register_of_Place.Text = dt.Rows[0]["regiterplace"].ToString();

                byte[] imageArray = (byte[])(dt.Rows[0]["photo"]);
                byte[] imageByteArray = imageArray;
                pb_students.Image = Image.FromStream(new MemoryStream(imageArray));
            }
        }

        private void txt_student_id_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_id.Focus();
            }
        }

        private void txt_id_KeyDown(object sender, KeyEventArgs e)
        {
            if( e.KeyCode == Keys.Enter)
            {
                txt_nameKh.Focus();
            }
        }

        private void txt_nameKh_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_nameEN.Focus();
            }
        }

        private void txt_nameEN_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                dob.Focus();
            }
        }

        private void dob_KeyDown(object sender, KeyEventArgs e)
        {
            Cbb_sex.Focus();
        }

        private void Cbb_sex_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode== Keys.Enter)
            {
                Cbb_nationality.Focus();
            }
        }

        private void Cbb_nationality_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                Cbb_parent.Focus();
            }
        }

        private void Cbb_parent_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_pob.Focus();
            }
        }

        private void txt_pob_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
               txt_address.Focus();
            }
        }

        private void txt_address_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode== Keys.Enter)
            {
                txt_phonenumber.Focus();
            }
        }

        private void txt_phonenumber_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_email_Fb.Focus();
            }
        }

        private void txt_email_Fb_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_father.Focus();
            }
        }

        private void txt_father_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode== Keys.Enter)
            {
                txt_father_tel.Focus();
            }
        }

        private void txt_father_tel_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                RegisterDate.Focus();
            }
        }

        private void RegisterDate_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_mother.Focus();
            }
        }

        private void txt_mother_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_motherTel.Focus();
            }
        }

        private void txt_motherTel_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                Cbb_class.Focus();
            }
        }

        private void Cbb_class_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode== Keys.Enter)
            {
                Cbb_section.Focus();
            }
        }

        private void Cbb_section_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Enter)
            {
                txt_Register_of_Place.Focus();
            }
        }

        private void txt_Register_of_Place_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                btn_save.PerformClick();
            }
        }
    }
}
