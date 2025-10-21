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
    public partial class frmAddClass : Form
    {
        public frmAddClass()
        {
            InitializeComponent();
        }

        

       

        
        private void btn_close_Click_1(object sender, EventArgs e)
        {
            Close();
        }
        public int id = 0;
        public void btn_insert_Click(object sender, EventArgs e)
        {
            string qry = "";
            if(id  == 0)
            {
                qry = "INSERT INTO tbl_class VALUES(@class_id, @class_en, @class_kh, @name_numberic, @teacher_id, @batch_id, @years)";
            }
            else
            {
                 qry = "UPDATE tbl_class SET class_en = @class_en, class_kh = @class_kh, " +
              "name_numberic = @name_numberic, teacher_id = @teacher_id, " +
              "batch_id = @batch_id, years = @years WHERE class_id = @id";

            }
            Hashtable ht = new Hashtable();
            ht.Add("@id", id);
            ht.Add("@class_id",txt_class_id.Text);
            ht.Add("@class_en",txt_class_en.Text);
            ht.Add("@class_kh",txt_class_kh.Text);
            ht.Add("@name_numberic",txt_numberic.Text);
            ht.Add("@teacher_id", Convert.ToInt32(Cbb_teacher.SelectedValue));
            ht.Add("@batch_id",Convert.ToInt32(Cbb_batch.SelectedValue));
            ht.Add("@years",Cbb_years.SelectedItem.ToString());

            if (FrmMain.SQl(qry, ht) > 0)
            {
                MessageBox.Show("Saved Successfully....!");
                id = 0;
                this.txt_class_id.Focus();
            }
        }

        public void frmAddClass_Load(object sender, EventArgs e)

        {

            string qry = "SELECT dbo.tbl_teacher.teacher_id 'id', dbo.tbl_teacher.name_kh 'name' FROM dbo.tbl_teacher";
            FrmMain.CBFill(qry, Cbb_teacher);

            qry = "SELECT dbo.tbl_batch.batch_id 'id', dbo.tbl_batch.batch_kh 'name' FROM dbo.tbl_batch";
            FrmMain.CBFill(qry, Cbb_batch);



        }
    }
}
