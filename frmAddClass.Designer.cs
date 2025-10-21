namespace studentEnrollmentsystem
{
    partial class frmAddClass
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
            this.label1 = new System.Windows.Forms.Label();
            this.Cbb_teacher = new Guna.UI2.WinForms.Guna2ComboBox();
            this.Cbb_batch = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btn_insert = new Guna.UI2.WinForms.Guna2Button();
            this.btn_close = new Guna.UI2.WinForms.Guna2Button();
            this.guna2ControlBox1 = new Guna.UI2.WinForms.Guna2ControlBox();
            this.guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            this.guna2Separator2 = new Guna.UI2.WinForms.Guna2Separator();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_class_id = new Guna.UI2.WinForms.Guna2TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_class_en = new Guna.UI2.WinForms.Guna2TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_class_kh = new Guna.UI2.WinForms.Guna2TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txt_numberic = new Guna.UI2.WinForms.Guna2TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.Cbb_years = new Guna.UI2.WinForms.Guna2ComboBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(34, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(208, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "INFORMATION CLASSES";
            // 
            // Cbb_teacher
            // 
            this.Cbb_teacher.BackColor = System.Drawing.Color.Transparent;
            this.Cbb_teacher.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.Cbb_teacher.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cbb_teacher.FocusedColor = System.Drawing.Color.Empty;
            this.Cbb_teacher.FocusedState.Parent = this.Cbb_teacher;
            this.Cbb_teacher.Font = new System.Drawing.Font("Khmer OS Battambang", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cbb_teacher.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.Cbb_teacher.FormattingEnabled = true;
            this.Cbb_teacher.HoverState.Parent = this.Cbb_teacher;
            this.Cbb_teacher.ItemHeight = 30;
            this.Cbb_teacher.ItemsAppearance.Parent = this.Cbb_teacher;
            this.Cbb_teacher.Location = new System.Drawing.Point(477, 230);
            this.Cbb_teacher.Name = "Cbb_teacher";
            this.Cbb_teacher.ShadowDecoration.Parent = this.Cbb_teacher;
            this.Cbb_teacher.Size = new System.Drawing.Size(264, 36);
            this.Cbb_teacher.TabIndex = 1;
            // 
            // Cbb_batch
            // 
            this.Cbb_batch.BackColor = System.Drawing.Color.Transparent;
            this.Cbb_batch.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.Cbb_batch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cbb_batch.FocusedColor = System.Drawing.Color.Empty;
            this.Cbb_batch.FocusedState.Parent = this.Cbb_batch;
            this.Cbb_batch.Font = new System.Drawing.Font("Khmer OS Battambang", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cbb_batch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.Cbb_batch.FormattingEnabled = true;
            this.Cbb_batch.HoverState.Parent = this.Cbb_batch;
            this.Cbb_batch.ItemHeight = 30;
            this.Cbb_batch.ItemsAppearance.Parent = this.Cbb_batch;
            this.Cbb_batch.Location = new System.Drawing.Point(477, 300);
            this.Cbb_batch.Name = "Cbb_batch";
            this.Cbb_batch.ShadowDecoration.Parent = this.Cbb_batch;
            this.Cbb_batch.Size = new System.Drawing.Size(264, 36);
            this.Cbb_batch.TabIndex = 1;
            // 
            // btn_insert
            // 
            this.btn_insert.BorderRadius = 9;
            this.btn_insert.BorderThickness = 1;
            this.btn_insert.CheckedState.Parent = this.btn_insert;
            this.btn_insert.CustomImages.Parent = this.btn_insert;
            this.btn_insert.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_insert.ForeColor = System.Drawing.Color.White;
            this.btn_insert.HoverState.Parent = this.btn_insert;
            this.btn_insert.Location = new System.Drawing.Point(506, 450);
            this.btn_insert.Name = "btn_insert";
            this.btn_insert.ShadowDecoration.Parent = this.btn_insert;
            this.btn_insert.Size = new System.Drawing.Size(114, 46);
            this.btn_insert.TabIndex = 2;
            this.btn_insert.Text = "INSERT";
            this.btn_insert.Click += new System.EventHandler(this.btn_insert_Click);
            // 
            // btn_close
            // 
            this.btn_close.BorderRadius = 9;
            this.btn_close.BorderThickness = 1;
            this.btn_close.CheckedState.Parent = this.btn_close;
            this.btn_close.CustomImages.Parent = this.btn_close;
            this.btn_close.FillColor = System.Drawing.Color.LightCoral;
            this.btn_close.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_close.ForeColor = System.Drawing.Color.White;
            this.btn_close.HoverState.Parent = this.btn_close;
            this.btn_close.Location = new System.Drawing.Point(672, 450);
            this.btn_close.Name = "btn_close";
            this.btn_close.ShadowDecoration.Parent = this.btn_close;
            this.btn_close.Size = new System.Drawing.Size(105, 46);
            this.btn_close.TabIndex = 2;
            this.btn_close.Text = "CLOSE";
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click_1);
            // 
            // guna2ControlBox1
            // 
            this.guna2ControlBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2ControlBox1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(152)))), ((int)(((byte)(166)))));
            this.guna2ControlBox1.HoverState.Parent = this.guna2ControlBox1;
            this.guna2ControlBox1.IconColor = System.Drawing.Color.White;
            this.guna2ControlBox1.Location = new System.Drawing.Point(765, 23);
            this.guna2ControlBox1.Name = "guna2ControlBox1";
            this.guna2ControlBox1.ShadowDecoration.Parent = this.guna2ControlBox1;
            this.guna2ControlBox1.Size = new System.Drawing.Size(45, 29);
            this.guna2ControlBox1.TabIndex = 3;
            // 
            // guna2Separator1
            // 
            this.guna2Separator1.Location = new System.Drawing.Point(40, 108);
            this.guna2Separator1.Name = "guna2Separator1";
            this.guna2Separator1.Size = new System.Drawing.Size(788, 17);
            this.guna2Separator1.TabIndex = 4;
            // 
            // guna2Separator2
            // 
            this.guna2Separator2.Location = new System.Drawing.Point(54, 427);
            this.guna2Separator2.Name = "guna2Separator2";
            this.guna2Separator2.Size = new System.Drawing.Size(788, 17);
            this.guna2Separator2.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(474, 211);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 16);
            this.label5.TabIndex = 8;
            this.label5.Text = "TEARCH";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(474, 281);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 16);
            this.label6.TabIndex = 8;
            this.label6.Text = "BATCH";
            // 
            // txt_class_id
            // 
            this.txt_class_id.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_class_id.DefaultText = "";
            this.txt_class_id.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_class_id.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_class_id.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_class_id.DisabledState.Parent = this.txt_class_id;
            this.txt_class_id.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_class_id.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_class_id.FocusedState.Parent = this.txt_class_id;
            this.txt_class_id.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_class_id.HoverState.Parent = this.txt_class_id;
            this.txt_class_id.Location = new System.Drawing.Point(93, 158);
            this.txt_class_id.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_class_id.Name = "txt_class_id";
            this.txt_class_id.PasswordChar = '\0';
            this.txt_class_id.PlaceholderText = "";
            this.txt_class_id.SelectedText = "";
            this.txt_class_id.ShadowDecoration.Parent = this.txt_class_id;
            this.txt_class_id.Size = new System.Drawing.Size(267, 36);
            this.txt_class_id.TabIndex = 9;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(93, 138);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(23, 16);
            this.label2.TabIndex = 10;
            this.label2.Text = "ID:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(93, 210);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 16);
            this.label3.TabIndex = 12;
            this.label3.Text = "CLASS EN";
            // 
            // txt_class_en
            // 
            this.txt_class_en.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_class_en.DefaultText = "";
            this.txt_class_en.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_class_en.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_class_en.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_class_en.DisabledState.Parent = this.txt_class_en;
            this.txt_class_en.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_class_en.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_class_en.FocusedState.Parent = this.txt_class_en;
            this.txt_class_en.Font = new System.Drawing.Font("Khmer OS Battambang", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_class_en.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_class_en.HoverState.Parent = this.txt_class_en;
            this.txt_class_en.Location = new System.Drawing.Point(93, 230);
            this.txt_class_en.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_class_en.Name = "txt_class_en";
            this.txt_class_en.PasswordChar = '\0';
            this.txt_class_en.PlaceholderText = "";
            this.txt_class_en.SelectedText = "";
            this.txt_class_en.ShadowDecoration.Parent = this.txt_class_en;
            this.txt_class_en.Size = new System.Drawing.Size(267, 36);
            this.txt_class_en.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(93, 280);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 16);
            this.label4.TabIndex = 14;
            this.label4.Text = "CLASS KH";
            // 
            // txt_class_kh
            // 
            this.txt_class_kh.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_class_kh.DefaultText = "";
            this.txt_class_kh.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_class_kh.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_class_kh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_class_kh.DisabledState.Parent = this.txt_class_kh;
            this.txt_class_kh.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_class_kh.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_class_kh.FocusedState.Parent = this.txt_class_kh;
            this.txt_class_kh.Font = new System.Drawing.Font("Khmer OS Battambang", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_class_kh.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_class_kh.HoverState.Parent = this.txt_class_kh;
            this.txt_class_kh.Location = new System.Drawing.Point(93, 300);
            this.txt_class_kh.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_class_kh.Name = "txt_class_kh";
            this.txt_class_kh.PasswordChar = '\0';
            this.txt_class_kh.PlaceholderText = "";
            this.txt_class_kh.SelectedText = "";
            this.txt_class_kh.ShadowDecoration.Parent = this.txt_class_kh;
            this.txt_class_kh.Size = new System.Drawing.Size(267, 36);
            this.txt_class_kh.TabIndex = 13;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(474, 138);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(120, 16);
            this.label7.TabIndex = 16;
            this.label7.Text = "NAME NUMBERIC";
            // 
            // txt_numberic
            // 
            this.txt_numberic.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_numberic.DefaultText = "";
            this.txt_numberic.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_numberic.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_numberic.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_numberic.DisabledState.Parent = this.txt_numberic;
            this.txt_numberic.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_numberic.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_numberic.FocusedState.Parent = this.txt_numberic;
            this.txt_numberic.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_numberic.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_numberic.HoverState.Parent = this.txt_numberic;
            this.txt_numberic.Location = new System.Drawing.Point(474, 158);
            this.txt_numberic.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_numberic.Name = "txt_numberic";
            this.txt_numberic.PasswordChar = '\0';
            this.txt_numberic.PlaceholderText = "";
            this.txt_numberic.SelectedText = "";
            this.txt_numberic.ShadowDecoration.Parent = this.txt_numberic;
            this.txt_numberic.Size = new System.Drawing.Size(267, 36);
            this.txt_numberic.TabIndex = 15;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(90, 366);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(53, 16);
            this.label8.TabIndex = 18;
            this.label8.Text = "YEARS";
            // 
            // Cbb_years
            // 
            this.Cbb_years.BackColor = System.Drawing.Color.Transparent;
            this.Cbb_years.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.Cbb_years.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cbb_years.FocusedColor = System.Drawing.Color.Empty;
            this.Cbb_years.FocusedState.Parent = this.Cbb_years;
            this.Cbb_years.Font = new System.Drawing.Font("Khmer OS Battambang", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cbb_years.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.Cbb_years.FormattingEnabled = true;
            this.Cbb_years.HoverState.Parent = this.Cbb_years;
            this.Cbb_years.ItemHeight = 30;
            this.Cbb_years.Items.AddRange(new object[] {
            "ឆ្នាំទី ១",
            "ឆ្នាំទី ២",
            "ឆ្នាំទី ៣",
            "ឆ្នាំទី ៤",
            "\t"});
            this.Cbb_years.ItemsAppearance.Parent = this.Cbb_years;
            this.Cbb_years.Location = new System.Drawing.Point(93, 385);
            this.Cbb_years.Name = "Cbb_years";
            this.Cbb_years.ShadowDecoration.Parent = this.Cbb_years;
            this.Cbb_years.Size = new System.Drawing.Size(648, 36);
            this.Cbb_years.TabIndex = 17;
            // 
            // frmAddClass
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(834, 517);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.Cbb_years);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txt_numberic);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txt_class_kh);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_class_en);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_class_id);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.guna2Separator2);
            this.Controls.Add(this.guna2Separator1);
            this.Controls.Add(this.guna2ControlBox1);
            this.Controls.Add(this.btn_close);
            this.Controls.Add(this.btn_insert);
            this.Controls.Add(this.Cbb_batch);
            this.Controls.Add(this.Cbb_teacher);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmAddClass";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmAddClass";
            this.Load += new System.EventHandler(this.frmAddClass_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2Button btn_insert;
        private Guna.UI2.WinForms.Guna2Button btn_close;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox1;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        public Guna.UI2.WinForms.Guna2ComboBox Cbb_teacher;
        public Guna.UI2.WinForms.Guna2ComboBox Cbb_batch;
        public Guna.UI2.WinForms.Guna2TextBox txt_class_id;
        public Guna.UI2.WinForms.Guna2TextBox txt_class_en;
        public Guna.UI2.WinForms.Guna2TextBox txt_class_kh;
        public Guna.UI2.WinForms.Guna2TextBox txt_numberic;
        public Guna.UI2.WinForms.Guna2ComboBox Cbb_years;
    }
}