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
    public partial class frmAddSubject : Form
    {
        public frmAddSubject()
        {
            InitializeComponent();
        }
        public int id = 0;
        public void txt_Insert_Click(object sender, EventArgs e)
        {
            string qry = "";
            if (id == 0)
            {
                qry = "INSERT INTO tbl_subject VALUES(@subject_id, @subject_en, @subject_kh, @class_id, @teacher_id)";
            }
            else
            {
                qry = "UPDATE tbl_subject SET subject_en = @subject_en, subject_kh = @subject_kh, " +
                      "class_id = @class_id, " +
                      "teacher_id = @teacher_id WHERE subject_id = @id";
            }

            Hashtable ht = new Hashtable();
            ht.Add("@id", id);
            ht.Add("@subject_id", txt_subject_id.Text);
            ht.Add("@subject_en", txt_subject_en.Text);
            ht.Add("@subject_kh", txt_subject_kh.Text);
            ht.Add("@class_id", Convert.ToInt32(Cbb_class.SelectedValue));
            ht.Add("@teacher_id", Convert.ToInt32(Cbb_teacher.SelectedValue));

            if (FrmMain.SQl(qry, ht) > 0)
            {
                MessageBox.Show("Saved Successfully....!");
                id = 0;
                this.txt_subject_id.Focus();
            }


        }

        public void frmAddSubject_Load(object sender, EventArgs e)
        {
            string qry = "select tbl_class.class_id 'id' , tbl_class.class_kh 'name' From tbl_class";
            FrmMain.CBFill(qry, Cbb_class);
            qry = "select tbl_teacher.teacher_id 'id', tbl_teacher.name_kh 'name' FROM tbl_teacher";
            FrmMain.CBFill(qry, Cbb_teacher);
        }

        private void txt_close_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
