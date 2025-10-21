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
using System.Windows.Forms.DataVisualization.Charting;

namespace studentEnrollmentsystem
{
    public partial class Dashboard : Form
    {

        public Dashboard()
        {
            InitializeComponent();
            
            count();
            GetData();
        }

        // this code for show in dashboard for like box student
        int id = 0;
        public void count()
        {
            string qry = "";
            if(id ==0)
            {
                qry = "SELECT COUNT(*)student_id FROM tbl_student";
                using (SqlConnection conn = new SqlConnection(FrmMain.con_string))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(qry, conn);
                    int totalStudents = (int)cmd.ExecuteScalar();
                    lb_students.Text = totalStudents.ToString();
                }
                if(id ==0)
                {
                    qry = " select COUNT(*)admin_id FROM tbl_admin";
                    SqlCommand cmd = new SqlCommand(qry,FrmMain.conn);
                    FrmMain.conn.Open();
                    int totalUser = (int)cmd.ExecuteScalar();
                    lb_users.Text = totalUser.ToString();
                    FrmMain.conn.Close  ();
                }
                if(id == 0)
                {
                    qry = " select COUNT(*)teacher_id FROM tbl_teacher";
                    SqlCommand cmd = new SqlCommand(qry, FrmMain.conn);
                    FrmMain.conn.Open();
                    int totalTeacher = (int)cmd.ExecuteScalar();
                    lb_teacher.Text = totalTeacher.ToString();
                    FrmMain.conn.Close();
                }
                if (id == 0)
                {
                    qry = " select COUNT(*)class_id FROM tbl_class";
                    SqlCommand cmd = new SqlCommand(qry, FrmMain.conn);
                    FrmMain.conn.Open();
                    int totalClass = (int)cmd.ExecuteScalar();
                    lb_class.Text = totalClass.ToString();
                    FrmMain.conn.Close();
                }


            }
           
        }
        public void GetData()
        {

            string qry = @"SELECT dbo.tbl_student.student_id, dbo.tbl_student.ID, dbo.tbl_student.student_en, dbo.tbl_student.student_kh, dbo.tbl_student.dob, dbo.tbl_student.sex, dbo.tbl_nationality.nationality_kh, dbo.tbl_student.pob, dbo.tbl_student.address, 
                        dbo.tbl_student.phone_number, dbo.tbl_student.email_fb, dbo.tbl_student.father_name, dbo.tbl_student.father_tel, dbo.tbl_student.mother_name, dbo.tbl_student.mother_tel, dbo.tbl_class.class_kh, dbo.tbl_section.section_en, 
                        dbo.tbl_parent.parent_kh, dbo.tbl_student.photo, dbo.tbl_student.registerdate, dbo.tbl_student.regiterplace
                    FROM  dbo.tbl_student INNER JOIN
                        dbo.tbl_parent ON dbo.tbl_student.parent_id = dbo.tbl_parent.parent_id INNER JOIN
                        dbo.tbl_nationality ON dbo.tbl_student.nationality_id = dbo.tbl_nationality.nationality_id INNER JOIN
                        dbo.tbl_class ON dbo.tbl_student.class_id = dbo.tbl_class.class_id INNER JOIN
                        dbo.tbl_section ON dbo.tbl_class.class_id = dbo.tbl_section.class_id
                  ";
            ListBox lb = new ListBox();
            lb.Items.Add(dgvId);
            lb.Items.Add(dgv_id);
            lb.Items.Add(dgv_student_en);
            lb.Items.Add(dgv_student_kh);
            lb.Items.Add(dgv_dob);
            lb.Items.Add(dgv_sex);
            lb.Items.Add(dgv_nationality_id);
            lb.Items.Add(dgv_pob);
            lb.Items.Add(dgv_address);
            lb.Items.Add(dgv_phone_number);
            lb.Items.Add(dgv_email_fb);
            lb.Items.Add(dgv_father_name);
            lb.Items.Add(dgv_father_tel);
            lb.Items.Add(dgv_mother_name);
            lb.Items.Add(dgv_mother_tel);
            lb.Items.Add(dgv_class_id);
            lb.Items.Add(dgv_section);
            lb.Items.Add(dgv_parent_id);
            lb.Items.Add(dgv_photo);
            lb.Items.Add(dgv_registerdate);
            lb.Items.Add(dgv_registerplace);

            Hashtable ht = new Hashtable();
            
            FrmMain.LoadData(qry, dgv_students, lb, ht);


        }



        private void Dashboard_Load(object sender, EventArgs e)
        {
            count();
            GetData();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
