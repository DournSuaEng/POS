namespace studentEnrollmentsystem
{
    partial class frmClassRoutine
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            this.btn_add = new Guna.UI2.WinForms.Guna2Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_search = new Guna.UI2.WinForms.Guna2TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgv_classroutine = new Guna.UI2.WinForms.Guna2DataGridView();
            this.dgvId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv_class_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv_subject_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv_time_start = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv_time_end = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv_start_min = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv_time_end_min = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv_days = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvedit = new System.Windows.Forms.DataGridViewImageColumn();
            this.dgvdel = new System.Windows.Forms.DataGridViewImageColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_classroutine)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2Separator1
            // 
            this.guna2Separator1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2Separator1.Location = new System.Drawing.Point(5, 174);
            this.guna2Separator1.Name = "guna2Separator1";
            this.guna2Separator1.Size = new System.Drawing.Size(1083, 23);
            this.guna2Separator1.TabIndex = 0;
            // 
            // btn_add
            // 
            this.btn_add.BorderRadius = 5;
            this.btn_add.BorderThickness = 1;
            this.btn_add.CheckedState.Parent = this.btn_add;
            this.btn_add.CustomImages.Parent = this.btn_add;
            this.btn_add.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_add.ForeColor = System.Drawing.Color.White;
            this.btn_add.HoverState.Parent = this.btn_add;
            this.btn_add.Location = new System.Drawing.Point(60, 90);
            this.btn_add.Name = "btn_add";
            this.btn_add.ShadowDecoration.Parent = this.btn_add;
            this.btn_add.Size = new System.Drawing.Size(147, 43);
            this.btn_add.TabIndex = 1;
            this.btn_add.Text = "ADD";
            this.btn_add.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(57, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(231, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "INFORMATION OF CLASS ROUTINE";
            // 
            // txt_search
            // 
            this.txt_search.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_search.BorderColor = System.Drawing.Color.Blue;
            this.txt_search.BorderRadius = 7;
            this.txt_search.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_search.DefaultText = "";
            this.txt_search.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_search.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_search.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_search.DisabledState.Parent = this.txt_search;
            this.txt_search.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_search.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_search.FocusedState.Parent = this.txt_search;
            this.txt_search.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_search.HoverState.Parent = this.txt_search;
            this.txt_search.Location = new System.Drawing.Point(680, 90);
            this.txt_search.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_search.Name = "txt_search";
            this.txt_search.PasswordChar = '\0';
            this.txt_search.PlaceholderText = "SEARCH ";
            this.txt_search.SelectedText = "";
            this.txt_search.ShadowDecoration.Parent = this.txt_search;
            this.txt_search.Size = new System.Drawing.Size(366, 44);
            this.txt_search.TabIndex = 4;
            this.txt_search.TextChanged += new System.EventHandler(this.txt_search_TextChanged);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(677, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "SEARCH";
            // 
            // dgv_classroutine
            // 
            this.dgv_classroutine.AllowUserToAddRows = false;
            this.dgv_classroutine.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgv_classroutine.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_classroutine.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_classroutine.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_classroutine.BackgroundColor = System.Drawing.Color.White;
            this.dgv_classroutine.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_classroutine.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_classroutine.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_classroutine.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_classroutine.ColumnHeadersHeight = 52;
            this.dgv_classroutine.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvId,
            this.dgv_class_id,
            this.dgv_subject_id,
            this.dgv_time_start,
            this.dgv_time_end,
            this.dgv_start_min,
            this.dgv_time_end_min,
            this.dgv_days,
            this.dgvedit,
            this.dgvdel});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_classroutine.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgv_classroutine.EnableHeadersVisualStyles = false;
            this.dgv_classroutine.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgv_classroutine.Location = new System.Drawing.Point(12, 234);
            this.dgv_classroutine.Name = "dgv_classroutine";
            this.dgv_classroutine.ReadOnly = true;
            this.dgv_classroutine.RowHeadersVisible = false;
            this.dgv_classroutine.RowHeadersWidth = 51;
            this.dgv_classroutine.RowTemplate.Height = 24;
            this.dgv_classroutine.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_classroutine.Size = new System.Drawing.Size(1076, 463);
            this.dgv_classroutine.TabIndex = 6;
            this.dgv_classroutine.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Default;
            this.dgv_classroutine.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgv_classroutine.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgv_classroutine.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgv_classroutine.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgv_classroutine.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgv_classroutine.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgv_classroutine.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgv_classroutine.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgv_classroutine.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv_classroutine.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dgv_classroutine.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgv_classroutine.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv_classroutine.ThemeStyle.HeaderStyle.Height = 52;
            this.dgv_classroutine.ThemeStyle.ReadOnly = true;
            this.dgv_classroutine.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgv_classroutine.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_classroutine.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dgv_classroutine.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgv_classroutine.ThemeStyle.RowsStyle.Height = 24;
            this.dgv_classroutine.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgv_classroutine.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgv_classroutine.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_classroutine_CellClick);
            // 
            // dgvId
            // 
            this.dgvId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvId.FillWeight = 70F;
            this.dgvId.HeaderText = "ID";
            this.dgvId.MinimumWidth = 70;
            this.dgvId.Name = "dgvId";
            this.dgvId.ReadOnly = true;
            this.dgvId.Width = 70;
            // 
            // dgv_class_id
            // 
            this.dgv_class_id.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Khmer OS Battambang", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_class_id.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_class_id.FillWeight = 70F;
            this.dgv_class_id.HeaderText = "Class";
            this.dgv_class_id.MinimumWidth = 70;
            this.dgv_class_id.Name = "dgv_class_id";
            this.dgv_class_id.ReadOnly = true;
            this.dgv_class_id.Width = 150;
            // 
            // dgv_subject_id
            // 
            this.dgv_subject_id.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Khmer OS Battambang", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_subject_id.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgv_subject_id.FillWeight = 70F;
            this.dgv_subject_id.HeaderText = "subject";
            this.dgv_subject_id.MinimumWidth = 70;
            this.dgv_subject_id.Name = "dgv_subject_id";
            this.dgv_subject_id.ReadOnly = true;
            this.dgv_subject_id.Width = 150;
            // 
            // dgv_time_start
            // 
            this.dgv_time_start.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgv_time_start.FillWeight = 70F;
            this.dgv_time_start.HeaderText = "time start";
            this.dgv_time_start.MinimumWidth = 70;
            this.dgv_time_start.Name = "dgv_time_start";
            this.dgv_time_start.ReadOnly = true;
            this.dgv_time_start.Width = 150;
            // 
            // dgv_time_end
            // 
            this.dgv_time_end.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgv_time_end.HeaderText = "Time End";
            this.dgv_time_end.MinimumWidth = 70;
            this.dgv_time_end.Name = "dgv_time_end";
            this.dgv_time_end.ReadOnly = true;
            this.dgv_time_end.Width = 150;
            // 
            // dgv_start_min
            // 
            this.dgv_start_min.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgv_start_min.FillWeight = 70F;
            this.dgv_start_min.HeaderText = " start minute";
            this.dgv_start_min.MinimumWidth = 70;
            this.dgv_start_min.Name = "dgv_start_min";
            this.dgv_start_min.ReadOnly = true;
            this.dgv_start_min.Width = 150;
            // 
            // dgv_time_end_min
            // 
            this.dgv_time_end_min.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgv_time_end_min.FillWeight = 70F;
            this.dgv_time_end_min.HeaderText = "end minute";
            this.dgv_time_end_min.MinimumWidth = 70;
            this.dgv_time_end_min.Name = "dgv_time_end_min";
            this.dgv_time_end_min.ReadOnly = true;
            this.dgv_time_end_min.Width = 150;
            // 
            // dgv_days
            // 
            this.dgv_days.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Khmer OS Battambang", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_days.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgv_days.FillWeight = 70F;
            this.dgv_days.HeaderText = "Days";
            this.dgv_days.MinimumWidth = 70;
            this.dgv_days.Name = "dgv_days";
            this.dgv_days.ReadOnly = true;
            this.dgv_days.Width = 150;
            // 
            // dgvedit
            // 
            this.dgvedit.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvedit.FillWeight = 70F;
            this.dgvedit.HeaderText = "";
            this.dgvedit.Image = global::studentEnrollmentsystem.Properties.Resources.icons8_pen_48__1_;
            this.dgvedit.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.dgvedit.MinimumWidth = 70;
            this.dgvedit.Name = "dgvedit";
            this.dgvedit.ReadOnly = true;
            this.dgvedit.Width = 70;
            // 
            // dgvdel
            // 
            this.dgvdel.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvdel.FillWeight = 70F;
            this.dgvdel.HeaderText = "";
            this.dgvdel.Image = global::studentEnrollmentsystem.Properties.Resources.icons8_delete_48;
            this.dgvdel.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.dgvdel.MinimumWidth = 70;
            this.dgvdel.Name = "dgvdel";
            this.dgvdel.ReadOnly = true;
            this.dgvdel.Width = 70;
            // 
            // frmClassRoutine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 732);
            this.Controls.Add(this.dgv_classroutine);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_search);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_add);
            this.Controls.Add(this.guna2Separator1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmClassRoutine";
            this.Text = " ";
            this.Load += new System.EventHandler(this.frmClassRoutine_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_classroutine)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
        private Guna.UI2.WinForms.Guna2Button btn_add;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2TextBox txt_search;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2DataGridView dgv_classroutine;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv_class_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv_subject_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv_time_start;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv_time_end;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv_start_min;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv_time_end_min;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgv_days;
        private System.Windows.Forms.DataGridViewImageColumn dgvedit;
        private System.Windows.Forms.DataGridViewImageColumn dgvdel;
    }
}