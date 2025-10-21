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
    public partial class frmAddCertificate : Form
    {
        public frmAddCertificate()
        {
            InitializeComponent();
            this.ActiveControl = txt_Cer_id;
            this.txt_Cer_id.Focus();
        }
        
        public int  id = 0;
        private object txt_cer_kh_en;

        private void btn_insert_Click_1(object sender, EventArgs e)
        {
            string qry = "";
            if (id == 0)
            {
                qry = "INSERT INTO tbl_certificate VALUES (@certificate_id," +
                    "@certificate_en, @certificate_kh, @province_city_id)";
            }
            else
            {
                qry = "UPDATE tbl_certificate certificate_en=@certificate_en" +
                    "certificate_kh = @certificate_kh, province_city_id = @province_city_id" +
                    "WHERE certificate_id =@id";

            }
            Hashtable ht = new Hashtable();
            ht.Add("@id", id);
            ht.Add("@certificate_id", txt_Cer_id.Text);
            ht.Add("@certificate_en", txt_cer_en.Text);
            ht.Add("@certificate_kh", txt_cer_kh.Text);
            ht.Add("@province_city_id", Convert.ToInt32(Cbb_pro.SelectedValue));

            if (FrmMain.SQl(qry, ht) > 0)
            {
                MessageBox.Show("Saved Successfully...!");
                id = 0;
                txt_Cer_id.Focus();
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmAddCertificate_Load_1(object sender, EventArgs e)
        {
            string qry = "SELECT province_city_id 'id', province_kh 'name' FROM tbl_province ";
            FrmMain.CBFill(qry, Cbb_pro);
        }

        private void txt_Cer_id_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_cer_en.Focus();
            }
        }

        private void txt_cer_en_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_cer_kh.Focus();
            }
        }

        private void txt_cer_kh_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                Cbb_pro.Select();

            }
        }

        private void Cbb_pro_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                btn_insert.PerformClick();
            }
        }
    }
}
