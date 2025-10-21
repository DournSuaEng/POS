using Microsoft.SqlServer.Server;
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
    public partial class frmAddPayment : Form
    {
        public frmAddPayment()
        {
            InitializeComponent();
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            Close();
        }

        public int id = 0;
        public int Pid = 0;

        private void btn_save_Click(object sender, EventArgs e)
        {
            string qry = "";
            if (id == 0)
            {
                qry = @"INSERT INTO tbl_payment
            (payment_id, No, destription, quantity, unit_price, discount, amount, student_id, method, payment_date)
            VALUES
            (@payment_id, @No, @destription, @quantity, @unit_price, @discount, @amount, @student_id, @method, @payment_date)";
            }
            else
            {
                qry = @"UPDATE tbl_payment 
                SET 
                    No = @No, 
                    destription = @destription,
                    quantity = @quantity, 
                    unit_price = @unit_price,
                    discount = @discount, 
                    amount = @amount,
                    student_id = @student_id,
                    method = @method,
                    payment_date = @payment_date
                WHERE 
                    payment_id = @id";
            }

            Hashtable ht = new Hashtable();
            ht.Add("@id", id);
            ht.Add("@payment_id", txt_payment_id.Text);
            ht.Add("@No", txt_no.Text);
            ht.Add("@destription", txt_distription.Text);
            ht.Add("@quantity", Cbb_quantity.SelectedItem);
            ht.Add("@unit_price", Convert.ToDecimal(txt_unit_price.Text));
            ht.Add("@discount", Convert.ToDecimal(txt_discount.Text));
            ht.Add("@amount", Convert.ToDecimal(txt_amount.Text));
            ht.Add("@student_id", Convert.ToInt32(cbb_student_id.SelectedValue));
            ht.Add("@method", txt_method.Text);

            // Parse the date and ensure correct format
            DateTime paymentDate;
            if (DateTime.TryParse(Dtp_payment_date.Text, out paymentDate))
            {
                ht.Add("@payment_date", paymentDate.ToString("yyyy-MM-dd"));
            }
            else
            {
                // Handle invalid date input
                MessageBox.Show("Invalid payment date format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Assuming FrmMain.SQL is a method to execute the query
            if (FrmMain.SQl(qry, ht) > 0)
            {
                MessageBox.Show("Saved Successfully.", "MS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                id = 0;
                Pid = 0;
                txt_discount.Text = "";
                Cbb_quantity.SelectedItem = 0;
                cbb_student_id.SelectedValue = 0;
            }
        }


        private void frmAddPayment_Load(object sender, EventArgs e)
        {
            string qry = "select student_id 'id', student_en'name',student_en 'name' From tbl_student";
            FrmMain.CBFill(qry, cbb_student_id);

            if (id > 0)
            {
                cbb_student_id.SelectedValue = Pid;
            }
            if (id > 0)
            {
                ForUpdateLoadData();
            }
        }

        private void ForUpdateLoadData()
        {
            string qry = "select * from tbl_payment WHERE payment_id =" + id + "";
            SqlCommand cmd =    new SqlCommand(qry,FrmMain.conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if(dt.Rows.Count > 0 )
            {
                txt_payment_id.Text = dt.Rows[0]["payment_id"].ToString();
                txt_no.Text = dt.Rows[0]["No"].ToString();
                txt_distription.Text = dt.Rows[0]["destription"].ToString();
                Cbb_quantity.SelectedItem = dt.Rows[0]["quantity"].ToString();
                txt_unit_price.Text = dt.Rows[0]["unit_price"].ToString();
                txt_discount.Text = dt.Rows[0]["discount"].ToString();
                txt_amount.Text = dt.Rows[0]["amount"].ToString();
                cbb_student_id.SelectedValue = dt.Rows[0]["student_id"].ToString() ;
                txt_method.Text = dt.Rows[0]["method"].ToString();
                Dtp_payment_date.Text = dt.Rows[0]["payment_date"].ToString();
            }
        }
    }
}
