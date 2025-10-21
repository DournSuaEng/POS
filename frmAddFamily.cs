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
    public partial class frmAddFamily : Form
    {
        public frmAddFamily()
        {
            InitializeComponent();
            this.ActiveControl = txt_familyId;
            this.txt_familyId.Focus();
            ForUpdateLoadData();
        }

        public int Fid = 0;
        public int id = 0;
        public void btn_insert_Click(object sender, EventArgs e)
        {
            string qry = "";
            if(id == 0)
            {
                qry = "Insert Into tbl_family values(@family_id,"+
                    "@family_en, @family_kh, @province_city_id)";
            }
            else
            {
                qry = "UPDATE tbl_family SET family_en = @family_en, family_kh = @family_kh, " +
                 "province_city_id = @province_city_id WHERE family_id = @id";
            }
            Hashtable ht = new Hashtable();
            ht.Add("@id", id);
            ht.Add("@family_id", txt_familyId.Text);
            ht.Add("@family_en", txt_familyEn.Text);
            ht.Add("@family_kh",txt_familyKh.Text);
            ht.Add("@province_city_id", Convert.ToInt32(Cbb_province.SelectedValue));

            if (FrmMain.SQl(qry, ht) > 0)
            {
                MessageBox.Show("Saved Successfully......!");
                id = 0;
                txt_familyId.Focus();
                Cbb_province.SelectedValue = 0;
            }
           
        }

        public void ForUpdateLoadData()
        {
            string qry = @"Select * From tbl_family Where family_id="+id+"";
            SqlCommand cmd = new SqlCommand(qry,FrmMain.conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if(dt.Rows.Count > 0)
            {
                txt_familyId.Text = dt.Rows[0]["family_id"].ToString();
                Cbb_province.SelectedValue= dt.Rows[0]["province_city_id"].ToString();
            }
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            Close();
        }

        public void frmAddFamily_Load(object sender, EventArgs e)
        {
            string qry = "Select province_city_id 'id' ,province_kh 'name' From tbl_province";
            FrmMain.CBFill(qry, Cbb_province);
            if (Fid > 0)
            {
                Cbb_province.SelectedValue = Fid;
            }
            if (id > 0)
            {
                ForUpdateLoadData();
            }
        }

        private void txt_familyId_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_familyEn.Focus();
            }
        }

        private void txt_familyEn_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_familyKh.Focus();
            }
        }

        private void txt_familyKh_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode== Keys.Enter)
            {
                Cbb_province.Focus();
            }
        }

        private void Cbb_province_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter) 
            {
                btn_insert.PerformClick();
            }
            if(e.KeyCode == Keys.Enter)
            {
                txt_familyEn.Text = "";
                txt_familyKh.Text = "";
            }
        }
    }
}
