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
    public partial class frmAddProvince : Form
    {
        public int id = 0;

        public frmAddProvince()
        {
            InitializeComponent();
            this.ActiveControl = txt_proId;
            this.txt_proId.Focus(); 
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            Close();
        }

        public void btn_insert_Click(object sender, EventArgs e)
        {
            string qry = "";
            Hashtable ht = new Hashtable();
            ht.Add("@province_city_id", txt_proId.Text);
            ht.Add("@province_kh", txt_prokhmer.Text);
            ht.Add("@province_en", txt_proEnglish.Text);

            if (id == 0)
            {
                qry = "INSERT INTO [dbo].[tbl_province] ([province_city_id],[province_kh],[province_en]) VALUES (@province_city_id, @province_kh, @province_en)";
            }
            else
            {
                qry = "UPDATE tbl_province SET province_kh = @province_kh, province_en = @province_en WHERE province_city_id = @id";
                ht.Add("@id", id);
            }

            if (FrmMain.SQl(qry, ht) > 0)
            {
                MessageBox.Show("Saved Successfully!...");
                id = 0;
                txt_proId.Focus();
            }
        }

        private void txt_proId_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_prokhmer.Focus();
            }
        }

        private void txt_prokhmer_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            { 
                txt_proEnglish.Focus();
            }
        }

        private void txt_proEnglish_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_insert.PerformClick();
                

            }
            if(e.KeyCode == Keys.Enter)
            {
                txt_proId.Focus();
                txt_prokhmer.Text = "";
                txt_proEnglish.Text = "";
                txt_proId.Text = "";

            }
        }
    }
}
