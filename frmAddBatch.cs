using System;
using System.Collections;
using System.Data;
using System.Windows.Forms;
using Guna.UI2.WinForms;  // Make sure to include the Guna2 namespace

namespace studentEnrollmentsystem
{
    public partial class frmAddBatch : Form
    {
        public frmAddBatch()
        {
            InitializeComponent();
            this.ActiveControl = txt_id;
            this.txt_id.Focus();
            
        }

        public int Batchid = 0;
        internal int id;
        internal string txt_nationality_id;

        public void Btn_insert_Click(object sender, EventArgs e)
        {
            string qry = "";

            if (Batchid == 0)
            {
                qry = "INSERT INTO [dbo].[tbl_batch] ( [batch_id], [batch_kh],[batch_en]) VALUES (@batch_id, @batch_kh,@batch_en)";
            }
            else
            {
                qry = "UPDATE [dbo].[tbl_batch] SET  [batch_kh] = @batch_kh, [batch_en] = @batch_en WHERE [batch_id] =@Batchid";
            }

            Hashtable ht = new Hashtable();
            ht.Add("@batch_id", txt_id.Text);
            ht.Add("@Batchid",Batchid);
            ht.Add("@batch_kh", txt_name_Khmer.Text);    // Use .Text to get the value
            ht.Add("@batch_en", txt_name_english.Text);

            if (FrmMain.SQl(qry, ht) > 0)
            {
                MessageBox.Show("Saved Successfully!");
                Batchid=0;
                txt_name_english.Text = string.Empty;
                txt_name_Khmer.Text = string.Empty;
                txt_name_english.Focus();
            }
        }

        private void Btn_Close_Click(object sender, EventArgs e)
        {
            Close(); 
        }

        private void txt_id_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_name_Khmer.Focus();
            }
        }

        private void txt_name_Khmer_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                txt_name_english.Focus();
            }
        }

        private void txt_name_english_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                Btn_insert.PerformClick();
            }
            if(e.KeyCode == Keys.Enter)
            {
                txt_id.Focus();
            }
        }
    }
}
