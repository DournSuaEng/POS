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
    public partial class frmAddClassRoutine : Form
    {
        public frmAddClassRoutine()
        {
            InitializeComponent();
            ForUpdateLoadData();
        }
        public int Cid = 0;
        public int id = 0;
        public void btn_insert_Click(object sender, EventArgs e)
        {
            string qry = "";
            if(id == 0)
            {
                qry = "INSERT INTO tbl_class_routine  VALUES(@class_routine_id,@class_id,@subject_id,@time_start,@time_end, @time_start_min,@time_end_min,@day)";
            }
            else
            {
                qry = @"UPDATE tbl_class_routine 
                        SET 
                        class_id =@class_id,subject_id = @subject_id,
                        time_start=@time_start , time_end = @time_end,
                        time_start_min = @time_start_min, time_end_min =@time_end_min,
                        day=@day
                        WHERE class_routine_id = @id";
            }
            Hashtable ht = new Hashtable();
            ht.Add("@id", id);
            ht.Add("@class_routine_id",txt_class_routine_id.Text);
            ht.Add("@class_id", Convert.ToInt32(cbb_class.SelectedValue));
            ht.Add("@subject_id",Convert.ToInt32(cbb_subject.SelectedValue));
            ht.Add("@time_start",txt_time_start.Text);
            ht.Add("@time_end",txt_time_end.Text);
            ht.Add("@time_start_min",txt_start_min.Text);
            ht.Add("@time_end_min",txt_end_min.Text);
            ht.Add("@day", cbb_days.SelectedItem.ToString());

            if (FrmMain.SQl(qry, ht) > 0)
            {
                MessageBox.Show("Insert Successfully...!");
                    id = 0;
                    txt_class_routine_id.Focus();
                
                    
                    
            }
          
            
        }

        public void frmAddClassRoutine_Load(object sender, EventArgs e)
        {
            string qry = "select tbl_class.class_id 'id', tbl_class.class_kh 'name' FROM tbl_class";
            FrmMain.CBFill(qry, cbb_class);
            qry = "select tbl_subject.subject_id 'id', tbl_subject.subject_kh 'name' FROM tbl_subject";
            FrmMain.CBFill(qry, cbb_subject);
            cbb_days.Text = "";

            if (Cid > 0)
            {
                cbb_days.SelectedItem = Cid;
            }
            if(id > 0)
            {
                ForUpdateLoadData();
            }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            Close();
        }

        public void ForUpdateLoadData()
        {
            string qry = @"select * from tbl_class_routine Where class_routine_id =" + id + "";
            SqlCommand cmd = new SqlCommand(qry, FrmMain.conn) ;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable(); 
            da.Fill(dt);
            if(dt.Rows.Count > 0)
            {
                txt_class_routine_id.Text = dt.Rows[0]["class_routine_id"].ToString();
                cbb_class.SelectedValue = dt.Rows[0]["class_id"].ToString() ;
                cbb_subject.SelectedValue = dt.Rows[0]["subject_id"].ToString();
                cbb_days.SelectedItem = dt.Rows[0]["day"].ToString() ;
            }

        }
    }
}
