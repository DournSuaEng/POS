using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace studentEnrollmentsystem
{
    public partial class frmAddPersons : Form
    {
        public frmAddPersons()
        {
            InitializeComponent();
        }


        public int id = 0;
        public void Btn_insert_Click(object sender, EventArgs e)
        {
            string qry = "";
            if (id == 0)
            {
                qry = @"INSERT INTO tbl_admission_record 
                (person_id, ID, name_en, name_kh, DOB, sex, nationality_id, 
                 current_address, phone_number, address_fb, father_name, father_tel, 
                 mother_name, mother_tel, photo, degree_id, major_id, academic_year, 
                 Institution_name, certificate_id, family_id, occupation_id, session_id, 
                 parent_id, registerdate, faculty_id, registerplace)
        VALUES (@person_id, @ID, @name_en, @name_kh, @DOB, @sex, @nationality_id, 
                @current_address, @phone_number, @address_fb, @father_name, @father_tel, 
                @mother_name, @mother_tel, @photo, @degree_id, @major_id, @academic_year, 
                 @Institution_name, @certificate_id, @family_id, @occupation_id, @session_id, 
                @parent_id, @registerdate, @faculty_id, @registerplace)";
            }
            else
            {
                qry = @"UPDATE tbl_admission_record 
        SET ID = @ID, name_en = @name_en, name_kh = @name_kh,
            DOB = @DOB, sex = @sex, nationality_id = @nationality_id,
            current_address = @current_address, phone_number = @phone_number,
            address_fb = @address_fb, father_name = @father_name,
            father_tel = @father_tel, mother_name = @mother_name,
            mother_tel = @mother_tel, photo = @photo, degree_id = @degree_id,
            major_id = @major_id, academic_year = @academic_year, 
            Institution_name = @Institution_name,
            certificate_id = @certificate_id, family_id = @family_id,
            occupation_id = @occupation_id, session_id = @session_id,
            parent_id = @parent_id, registerdate = @registerdate,
            faculty_id = @faculty_id, registerplace = @registerplace
        WHERE person_id = @person_id";
            }

            Image temp = new Bitmap(Pb_person.Image);
            MemoryStream ms = new MemoryStream();
            temp.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
            byte[] imageByteArray = ms.ToArray();

            Hashtable ht = new Hashtable();
            ht.Add("@person_id", txt_person_id.Text);
            ht.Add("@ID", txt_id.Text);
            ht.Add("@name_en", txt_name_en.Text);
            ht.Add("@name_kh", txt_name_kh.Text);
            ht.Add("@DOB", Convert.ToDateTime(txt_dob.Text).ToString("yyyy-MM-dd"));
            ht.Add("@sex", Cbb_sex.SelectedItem);
            ht.Add("@nationality_id", Convert.ToInt32(Cbb_nationality_id.SelectedValue));
            ht.Add("@current_address", txt_current_address.Text);
            ht.Add("@phone_number", txt_phone_number.Text);
            ht.Add("@address_fb", txt_address_fb.Text);
            ht.Add("@father_name", txt_father_name.Text);
            ht.Add("@father_tel", txt_father_tel.Text);
            ht.Add("@mother_name", txt_mother_name.Text);
            ht.Add("@mother_tel", txt_mother_tel.Text);
            ht.Add("@photo", imageByteArray);
            ht.Add("@degree_id", Convert.ToInt32(Cbb_degree.SelectedValue));
            ht.Add("@major_id", Convert.ToInt32(Cbb_major.SelectedValue));
            ht.Add("@academic_year", txt_academic_year.Text);
            ht.Add("@Institution_name", txt_institution_name.Text);
            ht.Add("@certificate_id", Convert.ToInt32(Cbb_certificate.SelectedValue));
            ht.Add("@family_id", Convert.ToInt32(Cbb_family.SelectedValue));
            ht.Add("@occupation_id", Convert.ToInt32(Cbb_occupation.SelectedValue));
            ht.Add("@session_id", Convert.ToInt32(Cbb_session.SelectedValue));
            ht.Add("@parent_id", Convert.ToInt32(Cbb_parent.SelectedValue));
            ht.Add("@registerdate", Convert.ToDateTime(registerdate.Text).ToString("yyyy-MM-dd"));
            ht.Add("@faculty_id", Convert.ToInt32(Cbb_faculty.SelectedValue));
            ht.Add("@registerplace", RegisterPlace.Text);

            if (FrmMain.SQl(qry, ht) > 0)
            {
                MessageBox.Show("Saved Successfully..!", "MS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                id = 0;
                Pid = 0;
                Cbb_nationality_id.SelectedValue = 0;
                Cbb_degree.SelectedValue = 0;
                Cbb_major.SelectedValue = 0;
                Cbb_certificate.SelectedValue = 0;
                Cbb_family.SelectedValue = 0;
                Cbb_occupation.SelectedValue = 0;
                Cbb_session.SelectedValue = 0;
                Cbb_parent.SelectedValue = 0;
                Cbb_faculty.SelectedValue = 0;
                Pb_person.Image = studentEnrollmentsystem.Properties.Resources._18_185260_size_dinner_table_icon_png;


            }
        }

        byte[] imageByteArray;
        public void btn_brows_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog dlg = new OpenFileDialog();
                dlg.Filter = "JPG Files (*.jpg)|*.jpg|GIF Files (*.gif)|*.gif|All Files (*.*)|*.*";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    Pb_person.Image = Image.FromFile(dlg.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Please Add Picture!");
            }
        }

        // this is for list all Combobox in our form.

        public int Pid = 0;
        public void frmAddPersons_Load(object sender, EventArgs e)
        {
            string qry = "select nationality_id 'id', nationality_kh 'name' From tbl_nationality";
            FrmMain.CBFill(qry, Cbb_nationality_id);
            FrmMain.CBList(qry, Cbb_sex);
            qry = "select degree_id 'id', degree_kh 'name' From tbl_degree";
            FrmMain.CBFill(qry, Cbb_degree);
            qry = "select major_id 'id', major_kh 'name' From tbl_major";
            FrmMain.CBFill(qry, Cbb_major);
            qry = "select certificate_id 'id', certificate_kh 'name' From tbl_certificate";
            FrmMain.CBFill(qry, Cbb_certificate);
            qry = "select family_id 'id', family_kh 'name' From tbl_family";
            FrmMain.CBFill(qry, Cbb_family);
            qry = "select occupation_id 'id', occupation_kh 'name' From tbl_occupation";
            FrmMain.CBFill(qry, Cbb_occupation);
            qry = "select session_id 'id', session_kh 'name' From tbl_session";
            FrmMain.CBFill(qry, Cbb_session);
            qry = "select parent_id 'id', parent_kh 'name' From tbl_parent";
            FrmMain.CBFill(qry, Cbb_parent);
            qry = "select faculty_id 'id', faculty_kh 'name' From tbl_faculty";
            FrmMain.CBFill(qry, Cbb_faculty);

            if (Pid > 0)
            {
                Cbb_nationality_id.SelectedValue = Pid;
                Cbb_sex.SelectedValue = Pid;
                Cbb_degree.SelectedValue = Pid;
                Cbb_major.SelectedValue = Pid;
                Cbb_certificate.SelectedValue = Pid;
                Cbb_family.SelectedValue = Pid;
                Cbb_occupation.SelectedValue = Pid;
                Cbb_session.SelectedValue = Pid;
                Cbb_parent.SelectedValue = Pid;
                Cbb_faculty.SelectedValue = Pid;
            }
            if (id > 0)
            {
                ForUpdateLoadData();
            }

        }
        private void ForUpdateLoadData()
        {
            string qry = "select * from tbl_admission_record where person_id =" + id + "";
            SqlCommand cmd = new SqlCommand(qry, FrmMain.conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                txt_person_id.Text = dt.Rows[0]["person_id"].ToString();
                txt_id.Text = dt.Rows[0]["ID"].ToString();
                txt_name_en.Text = dt.Rows[0]["name_en"].ToString();
                txt_name_kh.Text = dt.Rows[0]["name_kh"].ToString();
                txt_dob.Text = dt.Rows[0]["DOB"].ToString();
                Cbb_sex.SelectedItem = dt.Rows[0]["sex"].ToString();
                Cbb_nationality_id.SelectedValue = dt.Rows[0]["nationality_id"].ToString();
                txt_current_address.Text = dt.Rows[0]["current_address"].ToString();
                txt_phone_number.Text = dt.Rows[0]["phone_number"].ToString();
                txt_address_fb.Text = dt.Rows[0]["address_fb"].ToString();
                txt_father_name.Text = dt.Rows[0]["father_name"].ToString();
                txt_father_tel.Text = dt.Rows[0]["father_tel"].ToString();
                txt_mother_name.Text = dt.Rows[0]["mother_name"].ToString();
                txt_mother_tel.Text = dt.Rows[0]["mother_tel"].ToString();
                Cbb_degree.SelectedValue = dt.Rows[0]["degree_id"].ToString();
                Cbb_major.SelectedValue = dt.Rows[0]["major_id"].ToString();
                txt_academic_year.Text = dt.Rows[0]["academic_year"].ToString();
                txt_institution_name.Text = dt.Rows[0]["Institution_name"].ToString();
                Cbb_certificate.SelectedValue = dt.Rows[0]["certificate_id"].ToString();
                Cbb_family.SelectedValue = dt.Rows[0]["family_id"].ToString();
                Cbb_faculty.SelectedValue = dt.Rows[0]["faculty_id"].ToString();
                Cbb_occupation.SelectedValue = dt.Rows[0]["occupation_id"].ToString();
                Cbb_session.SelectedValue = dt.Rows[0]["session_id"].ToString();
                Cbb_parent.SelectedValue = dt.Rows[0]["parent_id"].ToString();
                registerdate.Text = dt.Rows[0]["registerdate"].ToString();
                RegisterPlace.Text = dt.Rows[0]["registerplace"].ToString();

                byte[] imageArray = (byte[])(dt.Rows[0]["photo"]);
                byte[] imageByteArray = imageArray;
                Pb_person.Image = Image.FromStream(new MemoryStream(imageArray));
            }
        }

        private void Btn_close_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
