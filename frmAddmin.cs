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
    public partial class frmAddmin : Form
    {
        public frmAddmin()
        {
            InitializeComponent();
            GetData();
            this.ActiveControl = txt_name;
            this.txt_name.Focus();
        }
        public void GetData()
        {
            string qry = @"Select * From tbl_admin";
            ListBox lb = new ListBox();
            lb.Items.Add(dgvId);
            lb.Items.Add(dgv_name);
            lb.Items.Add(dgv_email);
          
            lb.Items.Add(dgv_Password);
            //lb.Items.Add(dgv_level);


            Hashtable ht = new Hashtable();
            FrmMain.LoadData(qry,dgv_admin,lb,ht);
        }
        int id = 0;
        public void Btn_Add_Click(object sender, EventArgs e)
        {
            string qry = "";
            if(id== 0)
            {
                qry = @"Insert into tbl_Admin
                          Values (@admin_id,@name,@email,@passwords)";
            }
            else
            {
                
            }
           
            
            SqlCommand cmd = new SqlCommand(qry,FrmMain.conn);
            cmd.Parameters.AddWithValue("@admin_id",txt_id.Text);
            cmd.Parameters.AddWithValue("@name",txt_name.Text);
            cmd.Parameters.AddWithValue("@email",txt_email.Text);
            cmd.Parameters.AddWithValue("@passwords", txt_passwords.Text);
           
            
            FrmMain.conn.Open();
            cmd.ExecuteNonQuery();
            MessageBox.Show("Saved Successfully...!", "MS ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txt_id.Text = "";
            txt_name.Text = "";
            txt_email.Text = "";
            txt_passwords.Text = "";
            FrmMain.conn.Close();

            GetData();

        }

        private void frmAddmin_Load(object sender, EventArgs e)
        {
            GetData();
           
        }

        public void Btn_update_Click(object sender, EventArgs e)
        {
            string qry = @"UPDATE tbl_admin
               SET name = @name, email = @email, passwords = @passwords
               WHERE admin_id = @admin_id";
            SqlCommand cmd = new SqlCommand(qry,FrmMain.conn);
            cmd.Parameters.AddWithValue("@admin_id", txt_id.Text);
            cmd.Parameters.AddWithValue("@name", txt_name.Text);
            cmd.Parameters.AddWithValue("@email",txt_email.Text);
            cmd.Parameters.AddWithValue("@passwords", txt_passwords.Text);
            
            FrmMain.conn.Open();
            cmd.ExecuteNonQuery();
            MessageBox.Show("Updated");
            txt_id.Text = "";
            txt_name.Text = "";
            txt_email.Text = "";
            txt_passwords.Text = "";
            FrmMain.conn.Close() ;
            
            GetData();
        }

        private void Btn_delete_Click(object sender, EventArgs e)
        {
            string qry = @"Delete from tbl_admin Where admin_id=@admin_id";
            SqlCommand cmd = new SqlCommand(@qry, FrmMain.conn) ;
            cmd.Parameters.AddWithValue("@admin_id",txt_id.Text);
            FrmMain.conn.Open() ;
            cmd.ExecuteNonQuery();
            MessageBox.Show("Delete Succefully..","MS",MessageBoxButtons.OK,MessageBoxIcon.Information);

            FrmMain.conn.Close();
            GetData();
        }

        private void dgv_admin_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv_admin.CurrentCell.OwningColumn.Name == "dgvId")
            {
                txt_id.Text = Convert.ToString(dgv_admin.CurrentRow.Cells["dgvId"].Value);
                txt_name.Text = Convert.ToString(dgv_admin.CurrentRow.Cells["dgv_name"].Value);

                txt_email.Text = Convert.ToString(dgv_admin.CurrentRow.Cells["dgv_email"].Value);
                txt_passwords.Text = Convert.ToString(dgv_admin.CurrentRow.Cells["dgv_Password"].Value);
                //txt_level.Text = Convert.ToString(dgv_admin.CurrentRow.Cells["dgv_level"].Value);
                GetData();
            }
        }

        private void txt_id_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_name.Focus();
            }
        }

        private void txt_name_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode== Keys.Enter)
            {
                txt_email.Focus();
            }
        }

        private void txt_email_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Enter)
            {
                txt_passwords.Focus();
            }
        }

        private void txt_passwords_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode==Keys.Enter)
            {
                Btn_Add.Focus();

            }
           

            


        }
    }
}
