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
    public partial class frmAddsection : Form
    {
        public frmAddsection()
        {
            InitializeComponent();
        }
        public int id = 0;
        public void frmAddsection_Load(object sender, EventArgs e)
        {
            string qry = "select tbl_class.class_id 'id' , tbl_class.class_kh 'name' From tbl_class";
            FrmMain.CBFill(qry, Cbb_class);
            qry = "select tbl_teacher.teacher_id 'id', tbl_teacher.name_kh 'name' FROM tbl_teacher";
            FrmMain.CBFill(qry, Cbb_teacher);
        }

        private void btn_insert_Click(object sender, EventArgs e)
        {
            string qry = "";
            if (id == 0)
            {
                qry = "INSERT INTO tbl_section VALUES(@section_id, @section_en, @section_nack_name, @class_id, @teacher_id)";
            }
            else
            {
                qry = "UPDATE tbl_section SET section_en = @section_en, section_nack_name = @section_nack_name, " +
                      "class_id = @class_id, " +
                      "teacher_id = @teacher_id WHERE section_id = @id";
            }

            Hashtable ht = new Hashtable();
            ht.Add("@id", id);
            ht.Add("@section_id", txt_section_id.Text);
            ht.Add("@section_en", txt_section_en.Text);
            ht.Add("@section_nack_name", txt_section_nack_name.Text);
            ht.Add("@class_id", Convert.ToInt32(Cbb_class.SelectedValue));
            ht.Add("@teacher_id", Convert.ToInt32(Cbb_teacher.SelectedValue));

            if (FrmMain.SQl(qry, ht) > 0)
            {
                MessageBox.Show("Saved Successfully....!");
                id = 0;
                this.txt_section_id.Focus();
            }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
