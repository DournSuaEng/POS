namespace studentEnrollmentsystem
{
    partial class frmAddStudents
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.enrollmentStudentManagementDataSet = new studentEnrollmentsystem.EnrollmentStudentManagementDataSet();
            this.pb_students = new Guna.UI2.WinForms.Guna2PictureBox();
            this.btn_Brow = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_nameKh = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_nameEN = new Guna.UI2.WinForms.Guna2TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dob = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.Cbb_sex = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.Cbb_nationality = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txt_address = new Guna.UI2.WinForms.Guna2TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_phonenumber = new Guna.UI2.WinForms.Guna2TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txt_email_Fb = new Guna.UI2.WinForms.Guna2TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txt_father = new Guna.UI2.WinForms.Guna2TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txt_father_tel = new Guna.UI2.WinForms.Guna2TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txt_mother = new Guna.UI2.WinForms.Guna2TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txt_motherTel = new Guna.UI2.WinForms.Guna2TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.Cbb_class = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.Cbb_section = new Guna.UI2.WinForms.Guna2ComboBox();
            this.Cbb_parent = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.RegisterDate = new System.Windows.Forms.DateTimePicker();
            this.txt_Register_of_Place = new Guna.UI2.WinForms.Guna2TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.btn_save = new Guna.UI2.WinForms.Guna2Button();
            this.txt_pob = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_id = new Guna.UI2.WinForms.Guna2TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.txt_student_id = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2ControlBox1 = new Guna.UI2.WinForms.Guna2ControlBox();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enrollmentStudentManagementDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_students)).BeginInit();
            this.SuspendLayout();
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataSource = this.enrollmentStudentManagementDataSet;
            this.bindingSource1.Position = 0;
            // 
            // enrollmentStudentManagementDataSet
            // 
            this.enrollmentStudentManagementDataSet.DataSetName = "EnrollmentStudentManagementDataSet";
            this.enrollmentStudentManagementDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // pb_students
            // 
            this.pb_students.Image = global::studentEnrollmentsystem.Properties.Resources.icons8_add_48;
            this.pb_students.Location = new System.Drawing.Point(1001, 237);
            this.pb_students.Name = "pb_students";
            this.pb_students.ShadowDecoration.Parent = this.pb_students;
            this.pb_students.Size = new System.Drawing.Size(134, 176);
            this.pb_students.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_students.TabIndex = 2;
            this.pb_students.TabStop = false;
            // 
            // btn_Brow
            // 
            this.btn_Brow.BackColor = System.Drawing.Color.Blue;
            this.btn_Brow.Location = new System.Drawing.Point(1001, 419);
            this.btn_Brow.Name = "btn_Brow";
            this.btn_Brow.Size = new System.Drawing.Size(134, 42);
            this.btn_Brow.TabIndex = 3;
            this.btn_Brow.Text = "Picture";
            this.btn_Brow.UseVisualStyleBackColor = false;
            this.btn_Brow.Click += new System.EventHandler(this.btn_Brow_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(441, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(270, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "INFORMATION OF STUDENTS";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 108);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "NAME KHMER:";
            // 
            // txt_nameKh
            // 
            this.txt_nameKh.BorderColor = System.Drawing.Color.Silver;
            this.txt_nameKh.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_nameKh.DefaultText = "";
            this.txt_nameKh.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_nameKh.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_nameKh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_nameKh.DisabledState.Parent = this.txt_nameKh;
            this.txt_nameKh.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_nameKh.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_nameKh.FocusedState.Parent = this.txt_nameKh;
            this.txt_nameKh.Font = new System.Drawing.Font("Khmer OS Battambang", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_nameKh.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_nameKh.HoverState.Parent = this.txt_nameKh;
            this.txt_nameKh.Location = new System.Drawing.Point(20, 128);
            this.txt_nameKh.Margin = new System.Windows.Forms.Padding(4);
            this.txt_nameKh.Name = "txt_nameKh";
            this.txt_nameKh.PasswordChar = '\0';
            this.txt_nameKh.PlaceholderText = "";
            this.txt_nameKh.SelectedText = "";
            this.txt_nameKh.ShadowDecoration.Parent = this.txt_nameKh;
            this.txt_nameKh.Size = new System.Drawing.Size(274, 38);
            this.txt_nameKh.TabIndex = 7;
            this.txt_nameKh.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_nameKh_KeyDown);
            // 
            // txt_nameEN
            // 
            this.txt_nameEN.BorderColor = System.Drawing.Color.DarkGray;
            this.txt_nameEN.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_nameEN.DefaultText = "";
            this.txt_nameEN.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_nameEN.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_nameEN.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_nameEN.DisabledState.Parent = this.txt_nameEN;
            this.txt_nameEN.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_nameEN.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_nameEN.FocusedState.Parent = this.txt_nameEN;
            this.txt_nameEN.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_nameEN.HoverState.Parent = this.txt_nameEN;
            this.txt_nameEN.Location = new System.Drawing.Point(20, 219);
            this.txt_nameEN.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_nameEN.Name = "txt_nameEN";
            this.txt_nameEN.PasswordChar = '\0';
            this.txt_nameEN.PlaceholderText = "";
            this.txt_nameEN.SelectedText = "";
            this.txt_nameEN.ShadowDecoration.Parent = this.txt_nameEN;
            this.txt_nameEN.Size = new System.Drawing.Size(274, 37);
            this.txt_nameEN.TabIndex = 9;
            this.txt_nameEN.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_nameEN_KeyDown);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(26, 199);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "NAME ENGLISH";
            // 
            // dob
            // 
            this.dob.CalendarForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.dob.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveBorder;
            this.dob.CalendarTrailingForeColor = System.Drawing.Color.Ivory;
            this.dob.Font = new System.Drawing.Font("Khmer OS Battambang", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dob.Location = new System.Drawing.Point(20, 289);
            this.dob.Name = "dob";
            this.dob.Size = new System.Drawing.Size(274, 39);
            this.dob.TabIndex = 10;
            this.dob.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dob_KeyDown);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(17, 270);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(112, 16);
            this.label4.TabIndex = 11;
            this.label4.Text = "DATE OF BIRTH:";
            // 
            // Cbb_sex
            // 
            this.Cbb_sex.BackColor = System.Drawing.Color.Transparent;
            this.Cbb_sex.BorderColor = System.Drawing.Color.DarkGray;
            this.Cbb_sex.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.Cbb_sex.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cbb_sex.FocusedColor = System.Drawing.Color.Empty;
            this.Cbb_sex.FocusedState.Parent = this.Cbb_sex;
            this.Cbb_sex.Font = new System.Drawing.Font("Khmer OS Battambang", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cbb_sex.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.Cbb_sex.FormattingEnabled = true;
            this.Cbb_sex.HoverState.Parent = this.Cbb_sex;
            this.Cbb_sex.ItemHeight = 30;
            this.Cbb_sex.Items.AddRange(new object[] {
            "Male",
            "Femal"});
            this.Cbb_sex.ItemsAppearance.Parent = this.Cbb_sex;
            this.Cbb_sex.Location = new System.Drawing.Point(20, 366);
            this.Cbb_sex.Name = "Cbb_sex";
            this.Cbb_sex.ShadowDecoration.Parent = this.Cbb_sex;
            this.Cbb_sex.Size = new System.Drawing.Size(274, 36);
            this.Cbb_sex.TabIndex = 12;
            this.Cbb_sex.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Cbb_sex_KeyDown);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(26, 347);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(36, 16);
            this.label5.TabIndex = 13;
            this.label5.Text = "SEX:";
            // 
            // Cbb_nationality
            // 
            this.Cbb_nationality.BackColor = System.Drawing.Color.Transparent;
            this.Cbb_nationality.BorderColor = System.Drawing.Color.Silver;
            this.Cbb_nationality.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.Cbb_nationality.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cbb_nationality.FocusedColor = System.Drawing.Color.Empty;
            this.Cbb_nationality.FocusedState.Parent = this.Cbb_nationality;
            this.Cbb_nationality.Font = new System.Drawing.Font("Khmer OS Battambang", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cbb_nationality.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.Cbb_nationality.FormattingEnabled = true;
            this.Cbb_nationality.HoverState.Parent = this.Cbb_nationality;
            this.Cbb_nationality.ItemHeight = 30;
            this.Cbb_nationality.ItemsAppearance.Parent = this.Cbb_nationality;
            this.Cbb_nationality.Location = new System.Drawing.Point(20, 453);
            this.Cbb_nationality.Name = "Cbb_nationality";
            this.Cbb_nationality.ShadowDecoration.Parent = this.Cbb_nationality;
            this.Cbb_nationality.Size = new System.Drawing.Size(274, 36);
            this.Cbb_nationality.TabIndex = 14;
            this.Cbb_nationality.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Cbb_nationality_KeyDown);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(26, 434);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(73, 16);
            this.label6.TabIndex = 15;
            this.label6.Text = "Nationality:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(332, 108);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(88, 16);
            this.label7.TabIndex = 17;
            this.label7.Text = "Place of Birth:";
            // 
            // txt_address
            // 
            this.txt_address.BorderColor = System.Drawing.Color.DarkGray;
            this.txt_address.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_address.DefaultText = "";
            this.txt_address.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_address.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_address.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_address.DisabledState.Parent = this.txt_address;
            this.txt_address.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_address.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_address.FocusedState.Parent = this.txt_address;
            this.txt_address.Font = new System.Drawing.Font("Khmer OS Battambang", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_address.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_address.HoverState.Parent = this.txt_address;
            this.txt_address.Location = new System.Drawing.Point(335, 219);
            this.txt_address.Margin = new System.Windows.Forms.Padding(4);
            this.txt_address.Name = "txt_address";
            this.txt_address.PasswordChar = '\0';
            this.txt_address.PlaceholderText = "";
            this.txt_address.SelectedText = "";
            this.txt_address.ShadowDecoration.Parent = this.txt_address;
            this.txt_address.Size = new System.Drawing.Size(274, 37);
            this.txt_address.TabIndex = 18;
            this.txt_address.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_address_KeyDown);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(332, 199);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(61, 16);
            this.label8.TabIndex = 19;
            this.label8.Text = "Address:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(332, 268);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(100, 16);
            this.label9.TabIndex = 21;
            this.label9.Text = "Phone Number:";
            // 
            // txt_phonenumber
            // 
            this.txt_phonenumber.BorderColor = System.Drawing.Color.Silver;
            this.txt_phonenumber.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_phonenumber.DefaultText = "";
            this.txt_phonenumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_phonenumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_phonenumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_phonenumber.DisabledState.Parent = this.txt_phonenumber;
            this.txt_phonenumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_phonenumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_phonenumber.FocusedState.Parent = this.txt_phonenumber;
            this.txt_phonenumber.Font = new System.Drawing.Font("Khmer OS Battambang", 8.25F);
            this.txt_phonenumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_phonenumber.HoverState.Parent = this.txt_phonenumber;
            this.txt_phonenumber.Location = new System.Drawing.Point(335, 288);
            this.txt_phonenumber.Margin = new System.Windows.Forms.Padding(4);
            this.txt_phonenumber.Name = "txt_phonenumber";
            this.txt_phonenumber.PasswordChar = '\0';
            this.txt_phonenumber.PlaceholderText = "";
            this.txt_phonenumber.SelectedText = "";
            this.txt_phonenumber.ShadowDecoration.Parent = this.txt_phonenumber;
            this.txt_phonenumber.Size = new System.Drawing.Size(274, 37);
            this.txt_phonenumber.TabIndex = 20;
            this.txt_phonenumber.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_phonenumber_KeyDown);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(332, 346);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(124, 16);
            this.label10.TabIndex = 23;
            this.label10.Text = "Email or Facebook:";
            // 
            // txt_email_Fb
            // 
            this.txt_email_Fb.BorderColor = System.Drawing.Color.Silver;
            this.txt_email_Fb.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_email_Fb.DefaultText = "";
            this.txt_email_Fb.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_email_Fb.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_email_Fb.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_email_Fb.DisabledState.Parent = this.txt_email_Fb;
            this.txt_email_Fb.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_email_Fb.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_email_Fb.FocusedState.Parent = this.txt_email_Fb;
            this.txt_email_Fb.Font = new System.Drawing.Font("Khmer OS Battambang", 8.25F);
            this.txt_email_Fb.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_email_Fb.HoverState.Parent = this.txt_email_Fb;
            this.txt_email_Fb.Location = new System.Drawing.Point(335, 366);
            this.txt_email_Fb.Margin = new System.Windows.Forms.Padding(4);
            this.txt_email_Fb.Name = "txt_email_Fb";
            this.txt_email_Fb.PasswordChar = '\0';
            this.txt_email_Fb.PlaceholderText = "";
            this.txt_email_Fb.SelectedText = "";
            this.txt_email_Fb.ShadowDecoration.Parent = this.txt_email_Fb;
            this.txt_email_Fb.Size = new System.Drawing.Size(274, 37);
            this.txt_email_Fb.TabIndex = 22;
            this.txt_email_Fb.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_email_Fb_KeyDown);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(332, 432);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(98, 16);
            this.label11.TabIndex = 25;
            this.label11.Text = "Father\'s Name:";
            // 
            // txt_father
            // 
            this.txt_father.BorderColor = System.Drawing.Color.Gray;
            this.txt_father.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_father.DefaultText = "";
            this.txt_father.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_father.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_father.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_father.DisabledState.Parent = this.txt_father;
            this.txt_father.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_father.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_father.FocusedState.Parent = this.txt_father;
            this.txt_father.Font = new System.Drawing.Font("Khmer OS Battambang", 8.25F);
            this.txt_father.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_father.HoverState.Parent = this.txt_father;
            this.txt_father.Location = new System.Drawing.Point(335, 452);
            this.txt_father.Margin = new System.Windows.Forms.Padding(4);
            this.txt_father.Name = "txt_father";
            this.txt_father.PasswordChar = '\0';
            this.txt_father.PlaceholderText = "";
            this.txt_father.SelectedText = "";
            this.txt_father.ShadowDecoration.Parent = this.txt_father;
            this.txt_father.Size = new System.Drawing.Size(274, 37);
            this.txt_father.TabIndex = 24;
            this.txt_father.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_father_KeyDown);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(332, 508);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(81, 16);
            this.label12.TabIndex = 27;
            this.label12.Text = "Father\'s Tel:";
            // 
            // txt_father_tel
            // 
            this.txt_father_tel.BorderColor = System.Drawing.Color.DarkGray;
            this.txt_father_tel.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_father_tel.DefaultText = "";
            this.txt_father_tel.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_father_tel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_father_tel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_father_tel.DisabledState.Parent = this.txt_father_tel;
            this.txt_father_tel.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_father_tel.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_father_tel.FocusedState.Parent = this.txt_father_tel;
            this.txt_father_tel.Font = new System.Drawing.Font("Khmer OS Battambang", 8.25F);
            this.txt_father_tel.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_father_tel.HoverState.Parent = this.txt_father_tel;
            this.txt_father_tel.Location = new System.Drawing.Point(335, 532);
            this.txt_father_tel.Margin = new System.Windows.Forms.Padding(4);
            this.txt_father_tel.Name = "txt_father_tel";
            this.txt_father_tel.PasswordChar = '\0';
            this.txt_father_tel.PlaceholderText = "";
            this.txt_father_tel.SelectedText = "";
            this.txt_father_tel.ShadowDecoration.Parent = this.txt_father_tel;
            this.txt_father_tel.Size = new System.Drawing.Size(274, 37);
            this.txt_father_tel.TabIndex = 26;
            this.txt_father_tel.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_father_tel_KeyDown);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(640, 195);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(101, 16);
            this.label13.TabIndex = 29;
            this.label13.Text = "Mother\'s Name:";
            // 
            // txt_mother
            // 
            this.txt_mother.BorderColor = System.Drawing.Color.DarkGray;
            this.txt_mother.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_mother.DefaultText = "";
            this.txt_mother.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_mother.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_mother.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_mother.DisabledState.Parent = this.txt_mother;
            this.txt_mother.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_mother.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_mother.FocusedState.Parent = this.txt_mother;
            this.txt_mother.Font = new System.Drawing.Font("Khmer OS Battambang", 8.25F);
            this.txt_mother.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_mother.HoverState.Parent = this.txt_mother;
            this.txt_mother.Location = new System.Drawing.Point(643, 215);
            this.txt_mother.Margin = new System.Windows.Forms.Padding(4);
            this.txt_mother.Name = "txt_mother";
            this.txt_mother.PasswordChar = '\0';
            this.txt_mother.PlaceholderText = "";
            this.txt_mother.SelectedText = "";
            this.txt_mother.ShadowDecoration.Parent = this.txt_mother;
            this.txt_mother.Size = new System.Drawing.Size(274, 37);
            this.txt_mother.TabIndex = 28;
            this.txt_mother.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_mother_KeyDown);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(640, 274);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(84, 16);
            this.label14.TabIndex = 31;
            this.label14.Text = "Mother\'s Tel:";
            // 
            // txt_motherTel
            // 
            this.txt_motherTel.BorderColor = System.Drawing.Color.DarkGray;
            this.txt_motherTel.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_motherTel.DefaultText = "";
            this.txt_motherTel.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_motherTel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_motherTel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_motherTel.DisabledState.Parent = this.txt_motherTel;
            this.txt_motherTel.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_motherTel.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_motherTel.FocusedState.Parent = this.txt_motherTel;
            this.txt_motherTel.Font = new System.Drawing.Font("Khmer OS Battambang", 8.25F);
            this.txt_motherTel.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_motherTel.HoverState.Parent = this.txt_motherTel;
            this.txt_motherTel.Location = new System.Drawing.Point(643, 294);
            this.txt_motherTel.Margin = new System.Windows.Forms.Padding(4);
            this.txt_motherTel.Name = "txt_motherTel";
            this.txt_motherTel.PasswordChar = '\0';
            this.txt_motherTel.PlaceholderText = "";
            this.txt_motherTel.SelectedText = "";
            this.txt_motherTel.ShadowDecoration.Parent = this.txt_motherTel;
            this.txt_motherTel.Size = new System.Drawing.Size(274, 37);
            this.txt_motherTel.TabIndex = 30;
            this.txt_motherTel.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_motherTel_KeyDown);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(643, 354);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(44, 16);
            this.label15.TabIndex = 33;
            this.label15.Text = "Class:";
            // 
            // Cbb_class
            // 
            this.Cbb_class.BackColor = System.Drawing.Color.Transparent;
            this.Cbb_class.BorderColor = System.Drawing.Color.DarkGray;
            this.Cbb_class.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.Cbb_class.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cbb_class.FocusedColor = System.Drawing.Color.Empty;
            this.Cbb_class.FocusedState.Parent = this.Cbb_class;
            this.Cbb_class.Font = new System.Drawing.Font("Khmer OS Battambang", 8.25F);
            this.Cbb_class.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.Cbb_class.FormattingEnabled = true;
            this.Cbb_class.HoverState.Parent = this.Cbb_class;
            this.Cbb_class.ItemHeight = 30;
            this.Cbb_class.ItemsAppearance.Parent = this.Cbb_class;
            this.Cbb_class.Location = new System.Drawing.Point(643, 373);
            this.Cbb_class.Name = "Cbb_class";
            this.Cbb_class.ShadowDecoration.Parent = this.Cbb_class;
            this.Cbb_class.Size = new System.Drawing.Size(274, 36);
            this.Cbb_class.TabIndex = 32;
            this.Cbb_class.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Cbb_class_KeyDown);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(649, 439);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(52, 16);
            this.label16.TabIndex = 35;
            this.label16.Text = "Section";
            // 
            // Cbb_section
            // 
            this.Cbb_section.BackColor = System.Drawing.Color.Transparent;
            this.Cbb_section.BorderColor = System.Drawing.Color.DarkGray;
            this.Cbb_section.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.Cbb_section.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cbb_section.FocusedColor = System.Drawing.Color.Empty;
            this.Cbb_section.FocusedState.Parent = this.Cbb_section;
            this.Cbb_section.Font = new System.Drawing.Font("Khmer OS Battambang", 8.25F);
            this.Cbb_section.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.Cbb_section.FormattingEnabled = true;
            this.Cbb_section.HoverState.Parent = this.Cbb_section;
            this.Cbb_section.ItemHeight = 30;
            this.Cbb_section.ItemsAppearance.Parent = this.Cbb_section;
            this.Cbb_section.Location = new System.Drawing.Point(643, 458);
            this.Cbb_section.Name = "Cbb_section";
            this.Cbb_section.ShadowDecoration.Parent = this.Cbb_section;
            this.Cbb_section.Size = new System.Drawing.Size(274, 36);
            this.Cbb_section.TabIndex = 34;
            this.Cbb_section.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Cbb_section_KeyDown);
            // 
            // Cbb_parent
            // 
            this.Cbb_parent.BackColor = System.Drawing.Color.Transparent;
            this.Cbb_parent.BorderColor = System.Drawing.Color.DarkGray;
            this.Cbb_parent.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.Cbb_parent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cbb_parent.FocusedColor = System.Drawing.Color.Empty;
            this.Cbb_parent.FocusedState.Parent = this.Cbb_parent;
            this.Cbb_parent.Font = new System.Drawing.Font("Khmer OS Battambang", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cbb_parent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.Cbb_parent.FormattingEnabled = true;
            this.Cbb_parent.HoverState.Parent = this.Cbb_parent;
            this.Cbb_parent.ItemHeight = 30;
            this.Cbb_parent.ItemsAppearance.Parent = this.Cbb_parent;
            this.Cbb_parent.Location = new System.Drawing.Point(20, 533);
            this.Cbb_parent.Name = "Cbb_parent";
            this.Cbb_parent.ShadowDecoration.Parent = this.Cbb_parent;
            this.Cbb_parent.Size = new System.Drawing.Size(274, 36);
            this.Cbb_parent.TabIndex = 36;
            this.Cbb_parent.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Cbb_parent_KeyDown);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(26, 514);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(56, 16);
            this.label17.TabIndex = 37;
            this.label17.Text = "Parents:";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(640, 104);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(93, 16);
            this.label18.TabIndex = 38;
            this.label18.Text = "Register Date:";
            // 
            // RegisterDate
            // 
            this.RegisterDate.Font = new System.Drawing.Font("Khmer OS Battambang", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RegisterDate.Location = new System.Drawing.Point(643, 123);
            this.RegisterDate.Name = "RegisterDate";
            this.RegisterDate.Size = new System.Drawing.Size(274, 39);
            this.RegisterDate.TabIndex = 39;
            this.RegisterDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.RegisterDate_KeyDown);
            // 
            // txt_Register_of_Place
            // 
            this.txt_Register_of_Place.BorderColor = System.Drawing.Color.DarkGray;
            this.txt_Register_of_Place.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Register_of_Place.DefaultText = "";
            this.txt_Register_of_Place.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_Register_of_Place.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_Register_of_Place.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_Register_of_Place.DisabledState.Parent = this.txt_Register_of_Place;
            this.txt_Register_of_Place.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_Register_of_Place.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_Register_of_Place.FocusedState.Parent = this.txt_Register_of_Place;
            this.txt_Register_of_Place.Font = new System.Drawing.Font("Khmer OS Battambang", 8.25F);
            this.txt_Register_of_Place.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_Register_of_Place.HoverState.Parent = this.txt_Register_of_Place;
            this.txt_Register_of_Place.Location = new System.Drawing.Point(643, 530);
            this.txt_Register_of_Place.Margin = new System.Windows.Forms.Padding(4);
            this.txt_Register_of_Place.Name = "txt_Register_of_Place";
            this.txt_Register_of_Place.PasswordChar = '\0';
            this.txt_Register_of_Place.PlaceholderText = "";
            this.txt_Register_of_Place.SelectedText = "";
            this.txt_Register_of_Place.ShadowDecoration.Parent = this.txt_Register_of_Place;
            this.txt_Register_of_Place.Size = new System.Drawing.Size(274, 37);
            this.txt_Register_of_Place.TabIndex = 40;
            this.txt_Register_of_Place.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_Register_of_Place_KeyDown);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(643, 510);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(113, 16);
            this.label19.TabIndex = 41;
            this.label19.Text = "Register of Place:";
            // 
            // btn_save
            // 
            this.btn_save.BorderColor = System.Drawing.Color.DimGray;
            this.btn_save.BorderRadius = 18;
            this.btn_save.BorderThickness = 1;
            this.btn_save.CheckedState.Parent = this.btn_save;
            this.btn_save.CustomImages.Parent = this.btn_save;
            this.btn_save.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save.ForeColor = System.Drawing.Color.White;
            this.btn_save.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btn_save.HoverState.Parent = this.btn_save;
            this.btn_save.Location = new System.Drawing.Point(50, 600);
            this.btn_save.Name = "btn_save";
            this.btn_save.ShadowDecoration.Parent = this.btn_save;
            this.btn_save.Size = new System.Drawing.Size(138, 45);
            this.btn_save.TabIndex = 42;
            this.btn_save.Text = "SAVE";
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // txt_pob
            // 
            this.txt_pob.BorderColor = System.Drawing.Color.DarkGray;
            this.txt_pob.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_pob.DefaultText = "";
            this.txt_pob.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_pob.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_pob.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_pob.DisabledState.Parent = this.txt_pob;
            this.txt_pob.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_pob.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_pob.FocusedState.Parent = this.txt_pob;
            this.txt_pob.Font = new System.Drawing.Font("Khmer OS Battambang", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_pob.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_pob.HoverState.Parent = this.txt_pob;
            this.txt_pob.Location = new System.Drawing.Point(335, 129);
            this.txt_pob.Margin = new System.Windows.Forms.Padding(4);
            this.txt_pob.Name = "txt_pob";
            this.txt_pob.PasswordChar = '\0';
            this.txt_pob.PlaceholderText = "";
            this.txt_pob.SelectedText = "";
            this.txt_pob.ShadowDecoration.Parent = this.txt_pob;
            this.txt_pob.Size = new System.Drawing.Size(274, 37);
            this.txt_pob.TabIndex = 44;
            this.txt_pob.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_pob_KeyDown);
            // 
            // txt_id
            // 
            this.txt_id.BackColor = System.Drawing.Color.White;
            this.txt_id.BorderColor = System.Drawing.Color.Transparent;
            this.txt_id.BorderThickness = 0;
            this.txt_id.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_id.DefaultText = "";
            this.txt_id.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_id.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_id.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_id.DisabledState.Parent = this.txt_id;
            this.txt_id.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_id.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_id.FocusedState.Parent = this.txt_id;
            this.txt_id.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_id.HoverState.Parent = this.txt_id;
            this.txt_id.Location = new System.Drawing.Point(50, 60);
            this.txt_id.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_id.Name = "txt_id";
            this.txt_id.PasswordChar = '\0';
            this.txt_id.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txt_id.PlaceholderText = ".................................................................";
            this.txt_id.SelectedText = "";
            this.txt_id.ShadowDecoration.Parent = this.txt_id;
            this.txt_id.Size = new System.Drawing.Size(267, 25);
            this.txt_id.TabIndex = 45;
            this.txt_id.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_id_KeyDown);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(20, 69);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(23, 16);
            this.label20.TabIndex = 46;
            this.label20.Text = "ID:";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(20, 25);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(25, 16);
            this.label21.TabIndex = 48;
            this.label21.Text = "No";
            // 
            // txt_student_id
            // 
            this.txt_student_id.BackColor = System.Drawing.Color.White;
            this.txt_student_id.BorderColor = System.Drawing.Color.LightGray;
            this.txt_student_id.BorderThickness = 0;
            this.txt_student_id.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_student_id.DefaultText = "";
            this.txt_student_id.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_student_id.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_student_id.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_student_id.DisabledState.Parent = this.txt_student_id;
            this.txt_student_id.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_student_id.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_student_id.FocusedState.Parent = this.txt_student_id;
            this.txt_student_id.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txt_student_id.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_student_id.HoverState.Parent = this.txt_student_id;
            this.txt_student_id.Location = new System.Drawing.Point(50, 16);
            this.txt_student_id.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_student_id.Name = "txt_student_id";
            this.txt_student_id.PasswordChar = '\0';
            this.txt_student_id.PlaceholderForeColor = System.Drawing.Color.White;
            this.txt_student_id.PlaceholderText = ".................................................................";
            this.txt_student_id.SelectedText = "";
            this.txt_student_id.ShadowDecoration.Parent = this.txt_student_id;
            this.txt_student_id.Size = new System.Drawing.Size(267, 25);
            this.txt_student_id.TabIndex = 47;
            this.txt_student_id.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_student_id_KeyDown);
            // 
            // guna2ControlBox1
            // 
            this.guna2ControlBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2ControlBox1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(152)))), ((int)(((byte)(166)))));
            this.guna2ControlBox1.HoverState.Parent = this.guna2ControlBox1;
            this.guna2ControlBox1.IconColor = System.Drawing.Color.White;
            this.guna2ControlBox1.Location = new System.Drawing.Point(1102, 12);
            this.guna2ControlBox1.Name = "guna2ControlBox1";
            this.guna2ControlBox1.ShadowDecoration.Parent = this.guna2ControlBox1;
            this.guna2ControlBox1.Size = new System.Drawing.Size(45, 29);
            this.guna2ControlBox1.TabIndex = 49;
            // 
            // frmAddStudents
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1159, 661);
            this.Controls.Add(this.guna2ControlBox1);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.txt_student_id);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.txt_id);
            this.Controls.Add(this.txt_pob);
            this.Controls.Add(this.btn_save);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.txt_Register_of_Place);
            this.Controls.Add(this.RegisterDate);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.Cbb_parent);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.Cbb_section);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.Cbb_class);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txt_motherTel);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.txt_mother);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.txt_father_tel);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txt_father);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txt_email_Fb);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txt_phonenumber);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txt_address);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.Cbb_nationality);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.Cbb_sex);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dob);
            this.Controls.Add(this.txt_nameEN);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_nameKh);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_Brow);
            this.Controls.Add(this.pb_students);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmAddStudents";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " ";
            this.Load += new System.EventHandler(this.frmAddStudents_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enrollmentStudentManagementDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_students)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.BindingSource bindingSource1;
        private EnrollmentStudentManagementDataSet enrollmentStudentManagementDataSet;
        private System.Windows.Forms.Button btn_Brow;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private Guna.UI2.WinForms.Guna2Button btn_save;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        public Guna.UI2.WinForms.Guna2PictureBox pb_students;
        public Guna.UI2.WinForms.Guna2TextBox txt_nameKh;
        public Guna.UI2.WinForms.Guna2TextBox txt_nameEN;
        public System.Windows.Forms.DateTimePicker dob;
        public Guna.UI2.WinForms.Guna2ComboBox Cbb_sex;
        public Guna.UI2.WinForms.Guna2ComboBox Cbb_nationality;
        public Guna.UI2.WinForms.Guna2TextBox txt_address;
        public Guna.UI2.WinForms.Guna2TextBox txt_phonenumber;
        public Guna.UI2.WinForms.Guna2TextBox txt_email_Fb;
        public Guna.UI2.WinForms.Guna2TextBox txt_father;
        public Guna.UI2.WinForms.Guna2TextBox txt_father_tel;
        public Guna.UI2.WinForms.Guna2TextBox txt_mother;
        public Guna.UI2.WinForms.Guna2TextBox txt_motherTel;
        public Guna.UI2.WinForms.Guna2ComboBox Cbb_class;
        public Guna.UI2.WinForms.Guna2ComboBox Cbb_section;
        public Guna.UI2.WinForms.Guna2ComboBox Cbb_parent;
        public System.Windows.Forms.DateTimePicker RegisterDate;
        public Guna.UI2.WinForms.Guna2TextBox txt_Register_of_Place;
        public Guna.UI2.WinForms.Guna2TextBox txt_pob;
        public Guna.UI2.WinForms.Guna2TextBox txt_id;
        public Guna.UI2.WinForms.Guna2TextBox txt_student_id;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox1;
    }
}