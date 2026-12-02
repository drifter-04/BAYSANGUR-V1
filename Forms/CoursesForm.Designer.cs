
namespace BAYSANGUR_V1._0.Forms
{
    partial class CoursesForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;

        private Panel pnlEditor;
        private Label lblCourseName;
        private TextBox txtCourseName;

        private Label lblDescription;
        private TextBox txtDescription;

        private Label lblStartDate;
        private CheckBox chkStartDate;
        private DateTimePicker dtpStartDate;

        private Label lblStatus;
        private ComboBox cmbStatus;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

        private Label lblCourses;
        private DataGridView dgvCourses;
        private Button btnLessons;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlEditor = new Panel();
            lblCourseName = new Label();
            txtCourseName = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblStartDate = new Label();
            chkStartDate = new CheckBox();
            dtpStartDate = new DateTimePicker();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            lblCourses = new Label();
            dgvCourses = new DataGridView();
            btnLessons = new Button();
            pnlHeader.SuspendLayout();
            pnlEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(9, 9, 10);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1100, 95);
            pnlHeader.TabIndex = 0;
            //pnlHeader.Paint += pnlHeader_Paint;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(242, 242, 243);
            lblTitle.Location = new Point(30, 4);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(155, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Courses";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(176, 176, 180);
            lblSubtitle.Location = new Point(33, 58);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(344, 23);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Manage your courses and learning progress";
            // 
            // pnlEditor
            // 
            pnlEditor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEditor.BackColor = Color.FromArgb(24, 24, 26);
            pnlEditor.BorderStyle = BorderStyle.FixedSingle;
            pnlEditor.Controls.Add(lblCourseName);
            pnlEditor.Controls.Add(txtCourseName);
            pnlEditor.Controls.Add(lblDescription);
            pnlEditor.Controls.Add(txtDescription);
            pnlEditor.Controls.Add(lblStartDate);
            pnlEditor.Controls.Add(chkStartDate);
            pnlEditor.Controls.Add(dtpStartDate);
            pnlEditor.Controls.Add(lblStatus);
            pnlEditor.Controls.Add(cmbStatus);
            pnlEditor.Controls.Add(btnAdd);
            pnlEditor.Controls.Add(btnUpdate);
            pnlEditor.Controls.Add(btnDelete);
            pnlEditor.Controls.Add(btnClear);
            pnlEditor.Location = new Point(25, 115);
            pnlEditor.Name = "pnlEditor";
            pnlEditor.Size = new Size(1050, 220);
            pnlEditor.TabIndex = 1;
            // 
            // lblCourseName
            // 
            lblCourseName.AutoSize = true;
            lblCourseName.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblCourseName.ForeColor = Color.FromArgb(242, 242, 243);
            lblCourseName.Location = new Point(25, 25);
            lblCourseName.Name = "lblCourseName";
            lblCourseName.Size = new Size(114, 23);
            lblCourseName.TabIndex = 0;
            lblCourseName.Text = "Course Name";
            // 
            // txtCourseName
            // 
            txtCourseName.BackColor = Color.FromArgb(28, 28, 29);
            txtCourseName.BorderStyle = BorderStyle.FixedSingle;
            txtCourseName.Font = new Font("Segoe UI", 11F);
            txtCourseName.ForeColor = Color.FromArgb(242, 242, 243);
            txtCourseName.Location = new Point(25, 50);
            txtCourseName.Name = "txtCourseName";
            txtCourseName.Size = new Size(300, 32);
            txtCourseName.TabIndex = 1;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblDescription.ForeColor = Color.FromArgb(242, 242, 243);
            lblDescription.Location = new Point(345, 25);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(96, 23);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            txtDescription.BackColor = Color.FromArgb(28, 28, 29);
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Font = new Font("Segoe UI", 10F);
            txtDescription.ForeColor = Color.FromArgb(242, 242, 243);
            txtDescription.Location = new Point(345, 50);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(350, 65);
            txtDescription.TabIndex = 3;
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblStartDate.ForeColor = Color.FromArgb(242, 242, 243);
            lblStartDate.Location = new Point(725, 25);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(87, 23);
            lblStartDate.TabIndex = 4;
            lblStartDate.Text = "Start Date";
            // 
            // chkStartDate
            // 
            chkStartDate.AutoSize = true;
            chkStartDate.Font = new Font("Segoe UI", 9F);
            chkStartDate.ForeColor = Color.FromArgb(176, 176, 180);
            chkStartDate.Location = new Point(725, 52);
            chkStartDate.Name = "chkStartDate";
            chkStartDate.Size = new Size(119, 24);
            chkStartDate.TabIndex = 5;
            chkStartDate.Text = "Set start date";
            chkStartDate.UseVisualStyleBackColor = false;
            chkStartDate.CheckedChanged += chkStartDate_CheckedChanged;
            // 
            // dtpStartDate
            // 
            dtpStartDate.CalendarForeColor = Color.FromArgb(242, 242, 243);
            dtpStartDate.CalendarMonthBackground = Color.FromArgb(24, 24, 26);
            dtpStartDate.CalendarTitleBackColor = Color.FromArgb(41, 41, 43);
            dtpStartDate.CalendarTitleForeColor = Color.FromArgb(242, 242, 243);
            dtpStartDate.CalendarTrailingForeColor = Color.FromArgb(119, 119, 124);
            dtpStartDate.Enabled = false;
            dtpStartDate.Font = new Font("Segoe UI", 9F);
            dtpStartDate.Location = new Point(725, 80);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(280, 27);
            dtpStartDate.TabIndex = 6;
            //dtpStartDate.ValueChanged += dtpStartDate_ValueChanged;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(242, 242, 243);
            lblStatus.Location = new Point(25, 105);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(57, 23);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Status";
            // 
            // cmbStatus
            // 
            cmbStatus.BackColor = Color.FromArgb(28, 28, 29);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.Font = new Font("Segoe UI", 10F);
            cmbStatus.ForeColor = Color.FromArgb(242, 242, 243);
            cmbStatus.Location = new Point(25, 130);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(300, 31);
            cmbStatus.TabIndex = 8;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(91, 124, 250);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatAppearance.MouseDownBackColor = Color.FromArgb(70, 94, 200);
            btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 139, 255);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(345, 135);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 38);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(76, 175, 120);
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 135, 90);
            btnUpdate.FlatAppearance.MouseOverBackColor = Color.FromArgb(91, 190, 137);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(465, 135);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(110, 38);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(224, 90, 90);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatAppearance.MouseDownBackColor = Color.FromArgb(175, 65, 65);
            btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 108, 108);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(585, 135);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 38);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(28, 28, 29);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(53, 53, 55);
            btnClear.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 41, 43);
            btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 45, 48);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnClear.ForeColor = Color.FromArgb(176, 176, 180);
            btnClear.Location = new Point(705, 135);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(110, 38);
            btnClear.TabIndex = 12;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // lblCourses
            // 
            lblCourses.AutoSize = true;
            lblCourses.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lblCourses.ForeColor = Color.FromArgb(242, 242, 243);
            lblCourses.Location = new Point(25, 355);
            lblCourses.Name = "lblCourses";
            lblCourses.Size = new Size(163, 35);
            lblCourses.TabIndex = 2;
            lblCourses.Text = "Your Courses";
            // 
            // dgvCourses
            // 
            dgvCourses.AllowUserToAddRows = false;
            dgvCourses.AllowUserToDeleteRows = false;
            dgvCourses.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(28, 28, 29);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(242, 242, 243);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(41, 41, 43);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(242, 242, 243);
            dgvCourses.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvCourses.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCourses.BackgroundColor = Color.FromArgb(18, 18, 19);
            dgvCourses.BorderStyle = BorderStyle.None;
            dgvCourses.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCourses.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(24, 24, 26);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(242, 242, 243);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(24, 24, 26);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(242, 242, 243);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvCourses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvCourses.ColumnHeadersHeight = 42;
            dgvCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(18, 18, 19);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(242, 242, 243);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(41, 41, 43);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(242, 242, 243);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvCourses.DefaultCellStyle = dataGridViewCellStyle3;
            dgvCourses.EnableHeadersVisualStyles = false;
            dgvCourses.GridColor = Color.FromArgb(41, 41, 43);
            dgvCourses.Location = new Point(25, 390);
            dgvCourses.MultiSelect = false;
            dgvCourses.Name = "dgvCourses";
            dgvCourses.ReadOnly = true;
            dgvCourses.RowHeadersVisible = false;
            dgvCourses.RowHeadersWidth = 51;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(18, 18, 19);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(242, 242, 243);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(41, 41, 43);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(242, 242, 243);
            dgvCourses.RowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvCourses.RowTemplate.Height = 38;
            dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCourses.Size = new Size(1050, 270);
            dgvCourses.TabIndex = 20;
            dgvCourses.CellClick += dgvCourses_CellClick;
            //dgvCourses.CellContentClick += dgvCourses_CellContentClick_1;
            // 
            // btnLessons
            // 
            btnLessons.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnLessons.BackColor = Color.FromArgb(28, 28, 29);
            btnLessons.Cursor = Cursors.Hand;
            btnLessons.FlatAppearance.BorderColor = Color.FromArgb(53, 53, 55);
            btnLessons.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 41, 43);
            btnLessons.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 45, 48);
            btnLessons.FlatStyle = FlatStyle.Flat;
            btnLessons.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnLessons.ForeColor = Color.FromArgb(242, 242, 243);
            btnLessons.Location = new Point(875, 675);
            btnLessons.Name = "btnLessons";
            btnLessons.Size = new Size(200, 38);
            btnLessons.TabIndex = 21;
            btnLessons.Text = "Manage Lessons  →";
            btnLessons.UseVisualStyleBackColor = false;
            btnLessons.Click += btnLessons_Click;
            // 
            // CoursesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 19);
            ClientSize = new Size(1100, 720);
            Controls.Add(pnlHeader);
            Controls.Add(pnlEditor);
            Controls.Add(lblCourses);
            Controls.Add(dgvCourses);
            Controls.Add(btnLessons);
            MinimumSize = new Size(900, 600);
            Name = "CoursesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BAYSANGUR - Courses";
            Load += CoursesForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlEditor.ResumeLayout(false);
            pnlEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

