using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace studentEnrollmentsystem
{
    public partial class Form1 : Form
    {
        private Boolean ShowHome = false;
        private Boolean ShowSubject = false;
        private Boolean showSetting = false;

        public Form1()
        {
            InitializeComponent();
            Chart chart1 = new Chart();
            chart1.Dock = DockStyle.Fill;
            ChartArea chartArea1 = new ChartArea();
            chart1.ChartAreas.Add(chartArea1);
            this.Controls.Add(chart1);
        }
        //for accessing frm main
        static Form1 _obj;
        public static Form1 Instance
        {
            get { if( _obj == null) { _obj = new Form1(); } return _obj; }  
        }





        //code make for Slide menu all ---------------------------------------------//
        private void btn_show_Click(object sender, EventArgs e)
        {
          //  labelAdmin.Visible = true;
            gunaSeparator2.Visible = true;
            guna2CirclePictureBox1.Visible = true;
            btn_show.Visible =false;
            btn_hide.Visible = true;
            guna2Panel1.Visible = false;
            guna2Panel1.Width = 280;
            guna2Transition1.ShowSync(guna2Panel1);
        }
        // hid_click menu all and picture box
        private void btn_hide_Click(object sender, EventArgs e)
        {
          //  labelAdmin.Visible = false;
            gunaSeparator2.Visible = false;
            guna2CirclePictureBox1.Visible = false;
            guna2Panel1.Visible = false;
            btn_hide.Visible = false;
            btn_show.Visible = true;
            guna2Panel1.Width = 60;
            guna2Transition1.ShowSync(guna2Panel1);
            
        }
        //----------------------------------------------------------------------------//
        private void btnHome_Click(object sender, EventArgs e)
        {
            timer1.Start();
            
        }
        //This make slide sub menu Student management
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!ShowHome)
            {
                guna2PanelHome.Height += 10;
                if (guna2PanelHome.Height >= 250)
                {
                    ShowHome = true;
                    timer1.Stop();
                }
            }
            else
            {
                guna2PanelHome.Height -= 10;
                if (guna2PanelHome.Height <= 0)
                {
                    ShowHome = false;
                    timer1.Stop();
                }
            }

        }
        //this for make slide sub menu management person
        private void Transition_Tick(object sender, EventArgs e)
        {
            if (!ShowSubject)
            {
                guna2PanelSubject.Height += 10;
                if(guna2PanelSubject.Height >= 417)
                {
                    ShowSubject = true;
                    Transition.Stop();
                }
            }
            else
            {
                guna2PanelSubject.Height -= 10;
                if(guna2PanelSubject.Height <= 0)
                {
                    ShowSubject = false;
                    Transition.Stop();
                }
            }
        }

        private void btnSubject_Click(object sender, EventArgs e)
        {
            Transition.Start(); 
        }
        // this is show Panel CenterContol All FORM 
        private void CenterControl(Form f)
        {
            CenterControle.Controls.Clear();
            f.Dock=DockStyle.Fill;
            f.TopLevel = false;
            CenterControle.Controls.Add(f);
            f.Show();
        }
        // view home dashboard
        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            CenterControl(new Dashboard());            
        }

        private void guna2GradientButton3_Click(object sender, EventArgs e)
        {
            CenterControl(new frmStudent());
        }

        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
            CenterControl(new frmClasses());
        }

        private void guna2GradientButton7_Click(object sender, EventArgs e)
        {
            CenterControl(new frmPersons());
        }

        private void BtnFamilly_Click(object sender, EventArgs e)
        {
            CenterControl(new frmFamily());
        }

        private void BtnAddress_Click(object sender, EventArgs e)
        {
            CenterControl(new frmTeacher());
        }

        private void guna2GradientButton4_Click(object sender, EventArgs e)
        {
            CenterControl(new frmParents());
        }

        private void btn_days_Click(object sender, EventArgs e)
        {
            CenterControl(new frmClassRoutine());

        }

        private void btn_shift_Click(object sender, EventArgs e)
        {
            CenterControl(new frmSubjects());
        }

        private void btn_subj_Click(object sender, EventArgs e)
        {
           CenterControl(new frmBatch());
        }

        private void guna2GradientButton6_Click(object sender, EventArgs e)
        {
            CenterControl(new frmSection());
        }

        private void Transition2_Tick(object sender, EventArgs e)
        {
            if (!showSetting)
            {
                guna2Panelsetting.Height += 10;
                if(guna2Panelsetting.Height >= 90)
                {
                    showSetting = true;
                    Transition2.Stop();
                }

            }
            else
            {
                guna2Panelsetting.Height -= 10; 
                if(guna2Panelsetting.Height <= 0)
                {
                    showSetting = false;
                    Transition2.Stop();
                }
            }
        }

        private void btn_user_Click(object sender, EventArgs e)
        {
            CenterControl(new frmAddmin());
        }

        private void btn_setting_Click(object sender, EventArgs e)
        {
            Transition2.Start();
        }

        private void guna2GradientButton5_Click(object sender, EventArgs e)
        {
            CenterControl(new frmSection());
        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Btn_province_Click(object sender, EventArgs e)
        {
            CenterControl(new frmProvince());
        }

        public void Form1_Load(object sender, EventArgs e)
        {
            _obj = this;
        }

        private void guna2GradientButton6_Click_1(object sender, EventArgs e)
        {
            CenterControl(new frmDegrees());
        }

        private void guna2GradientButton12_Click(object sender, EventArgs e)
        {
            CenterControl(new frmNationality());
        }

        private void guna2GradientButton15_Click(object sender, EventArgs e)
        {
            CenterControl(new frmCertificate());
        }

        private void guna2GradientButton10_Click(object sender, EventArgs e)
        {
            CenterControl(new frmsession());
        }

        private void guna2GradientButton11_Click(object sender, EventArgs e)
        {
           CenterControl(new frmOccupation());
        }

        private void guna2GradientButton9_Click(object sender, EventArgs e)
        {
            CenterControl(new frmMajors());
        }

        private void guna2GradientButton8_Click(object sender, EventArgs e)
        {
            CenterControl(new frmFaculty());
        }

        private void guna2GradientButton13_Click(object sender, EventArgs e)
        {
            CenterControl(new frmPayment());
        }

        private void guna2GradientButton14_Click(object sender, EventArgs e)
        {
            CenterControl(new Report.frmReport());
        }

        private void guna2GradientButton16_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmLogin frm = new frmLogin();
            frm.Show();
            
           
            
        }
    }
}
