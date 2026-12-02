
namespace BAYSANGUR_V1._0.Forms
{
    partial class LessonsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();

            dgvLessons = new DataGridView();
            LessonID = new DataGridViewTextBoxColumn();
            LessonName = new DataGridViewTextBoxColumn();
            DurationMinutes = new DataGridViewTextBoxColumn();
            IsCompleted = new DataGridViewCheckBoxColumn();

            txtBulkLessons = new TextBox();
            btnImportLessons = new Button();

            lblLessonName = new Label();
            txtLessonName = new TextBox();

            lblDuration = new Label();
            nudDuration = new NumericUpDown();
            chkNoDuration = new CheckBox();

            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();

            progressLessons = new ProgressBar();
            lblProgress = new Label();

            lblImport = new Label();
            lblEdit = new Label();

            btnBack = new Button();
            lblTotalCourseDuration = new Label();

            ((System.ComponentModel.ISupportInitialize)dgvLessons).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDuration).BeginInit();
            SuspendLayout();

            // 
            // dgvLessons
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(24, 24, 26);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(242, 242, 243);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(41, 41, 43);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(242, 242, 243);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;

            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(18, 18, 19);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(242, 242, 243);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(41, 41, 43);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(242, 242, 243);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;

            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(24, 24, 26);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(242, 242, 243);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(41, 41, 43);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(242, 242, 243);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;

            dgvLessons.AllowUserToAddRows = false;
            dgvLessons.AllowUserToDeleteRows = false;
            dgvLessons.AllowUserToResizeRows = false;
            dgvLessons.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLessons.BackgroundColor = Color.FromArgb(24, 24, 26);
            dgvLessons.BorderStyle = BorderStyle.None;
            dgvLessons.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLessons.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvLessons.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvLessons.ColumnHeadersHeight = 40;
            dgvLessons.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLessons.Columns.AddRange(new DataGridViewColumn[]
            {
                LessonID,
                LessonName,
                DurationMinutes,
                IsCompleted
            });
            dgvLessons.DefaultCellStyle = dataGridViewCellStyle2;
            dgvLessons.EnableHeadersVisualStyles = false;
            dgvLessons.GridColor = Color.FromArgb(41, 41, 43);
            dgvLessons.Location = new Point(25, 424);
            dgvLessons.MultiSelect = false;
            dgvLessons.Name = "dgvLessons";
            LessonID.ReadOnly = true;
            LessonName.ReadOnly = true;
            DurationMinutes.ReadOnly = true;
            IsCompleted.ReadOnly = false;
            dgvLessons.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvLessons.RowHeadersVisible = false;
            dgvLessons.RowHeadersWidth = 30;
            dgvLessons.RowTemplate.DefaultCellStyle = dataGridViewCellStyle2;
            dgvLessons.RowTemplate.Height = 38;
            dgvLessons.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLessons.Size = new Size(950, 356);
            dgvLessons.TabIndex = 9;
            dgvLessons.CellClick += dgvLessons_CellClick;
            dgvLessons.CellContentClick += dgvLessons_CellContentClick;
            dgvLessons.CellValueChanged += dgvLessons_CellContentClick;
            dgvLessons.CurrentCellDirtyStateChanged += dgvLessons_CurrentCellDirtyStateChanged;

            // 
            // LessonID
            // 
            LessonID.DataPropertyName = "LessonID";
            LessonID.HeaderText = "ID";
            LessonID.MinimumWidth = 6;
            LessonID.Name = "LessonID";
            LessonID.Visible = false;
            LessonID.Width = 125;

            // 
            // LessonName
            // 
            LessonName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            LessonName.DataPropertyName = "LessonName";
            LessonName.HeaderText = "Lesson Name";
            LessonName.MinimumWidth = 6;
            LessonName.Name = "LessonName";

            // 
            // DurationMinutes
            // 
            DurationMinutes.DataPropertyName = "DurationMinutes";
            DurationMinutes.HeaderText = "Duration (Minutes)";
            DurationMinutes.MinimumWidth = 6;
            DurationMinutes.Name = "DurationMinutes";
            DurationMinutes.Width = 180;

            // 
            // IsCompleted
            // 
            IsCompleted.DataPropertyName = "IsCompleted";
            IsCompleted.HeaderText = "Completed";
            IsCompleted.MinimumWidth = 6;
            IsCompleted.Name = "IsCompleted";
            IsCompleted.Width = 120;

            // 
            // txtBulkLessons
            // 
            txtBulkLessons.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBulkLessons.BackColor = Color.FromArgb(24, 24, 26);
            txtBulkLessons.BorderStyle = BorderStyle.FixedSingle;
            txtBulkLessons.Font = new Font("Segoe UI", 10F);
            txtBulkLessons.ForeColor = Color.FromArgb(242, 242, 243);
            txtBulkLessons.Location = new Point(25, 43);
            txtBulkLessons.Multiline = true;
            txtBulkLessons.Name = "txtBulkLessons";
            txtBulkLessons.ScrollBars = ScrollBars.Vertical;
            txtBulkLessons.Size = new Size(950, 130);
            txtBulkLessons.TabIndex = 0;

            // 
            // btnImportLessons
            // 
            btnImportLessons.BackColor = Color.FromArgb(91, 124, 250);
            btnImportLessons.Cursor = Cursors.Hand;
            btnImportLessons.FlatAppearance.BorderSize = 0;
            btnImportLessons.FlatAppearance.MouseDownBackColor = Color.FromArgb(82, 111, 225);
            btnImportLessons.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 139, 255);
            btnImportLessons.FlatStyle = FlatStyle.Flat;
            btnImportLessons.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnImportLessons.ForeColor = Color.FromArgb(255, 255, 255);
            btnImportLessons.Location = new Point(25, 188);
            btnImportLessons.Name = "btnImportLessons";
            btnImportLessons.Size = new Size(150, 40);
            btnImportLessons.TabIndex = 1;
            btnImportLessons.Text = "Import Lessons";
            btnImportLessons.UseVisualStyleBackColor = false;
            btnImportLessons.Click += btnImportLessons_Click;

            // 
            // lblLessonName
            // 
            lblLessonName.AutoSize = true;
            lblLessonName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLessonName.ForeColor = Color.FromArgb(242, 242, 243);
            lblLessonName.Location = new Point(25, 298);
            lblLessonName.Name = "lblLessonName";
            lblLessonName.Size = new Size(103, 20);
            lblLessonName.TabIndex = 3;
            lblLessonName.Text = "Lesson Name";

            // 
            // txtLessonName
            // 
            txtLessonName.BackColor = Color.FromArgb(24, 24, 26);
            txtLessonName.BorderStyle = BorderStyle.FixedSingle;
            txtLessonName.Font = new Font("Segoe UI", 10F);
            txtLessonName.ForeColor = Color.FromArgb(242, 242, 243);
            txtLessonName.Location = new Point(135, 293);
            txtLessonName.Name = "txtLessonName";
            txtLessonName.Size = new Size(350, 30);
            txtLessonName.TabIndex = 2;
            txtLessonName.TextChanged += textBox1_TextChanged;

            // 
            // lblDuration
            // 
            lblDuration.AutoSize = true;
            lblDuration.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDuration.ForeColor = Color.FromArgb(242, 242, 243);
            lblDuration.Location = new Point(520, 298);
            lblDuration.Name = "lblDuration";
            lblDuration.Size = new Size(71, 20);
            lblDuration.TabIndex = 4;
            lblDuration.Text = "Duration";

            // 
            // nudDuration
            // 
            nudDuration.BackColor = Color.FromArgb(24, 24, 26);
            nudDuration.BorderStyle = BorderStyle.FixedSingle;
            nudDuration.Font = new Font("Segoe UI", 10F);
            nudDuration.ForeColor = Color.FromArgb(242, 242, 243);
            nudDuration.Location = new Point(600, 293);
            nudDuration.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudDuration.Name = "nudDuration";
            nudDuration.Size = new Size(120, 30);
            nudDuration.TabIndex = 3;

            // 
            // chkNoDuration
            // 
            chkNoDuration.AutoSize = true;
            chkNoDuration.Cursor = Cursors.Hand;
            chkNoDuration.Font = new Font("Segoe UI", 9F);
            chkNoDuration.ForeColor = Color.FromArgb(176, 176, 180);
            chkNoDuration.Location = new Point(740, 296);
            chkNoDuration.Name = "chkNoDuration";
            chkNoDuration.Size = new Size(113, 24);
            chkNoDuration.TabIndex = 4;
            chkNoDuration.Text = "No Duration";
            chkNoDuration.UseVisualStyleBackColor = false;
            chkNoDuration.CheckedChanged += chkNoDuration_CheckedChanged;

            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(76, 175, 120);
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 135, 90);
            btnUpdate.FlatAppearance.MouseOverBackColor = Color.FromArgb(91, 190, 137);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(25, 343);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(110, 38);
            btnUpdate.TabIndex = 5;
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
            btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(145, 343);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 38);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;

            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(35, 35, 37);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(53, 53, 55);
            btnClear.FlatAppearance.BorderSize = 1;
            btnClear.FlatAppearance.MouseDownBackColor = Color.FromArgb(25, 25, 27);
            btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 45, 48);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClear.ForeColor = Color.FromArgb(210, 210, 214);
            btnClear.Location = new Point(265, 343);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(110, 38);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;


            // 
            // progressLessons
            // 
            progressLessons.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            progressLessons.Location = new Point(25, 398);
            progressLessons.Name = "progressLessons";
            progressLessons.Size = new Size(950, 20);
            progressLessons.Style = ProgressBarStyle.Continuous;
            progressLessons.TabIndex = 8;

            // 
            // lblProgress
            // 
            lblProgress.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblProgress.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblProgress.ForeColor = Color.FromArgb(176, 176, 180);
            lblProgress.Location = new Point(700, 351);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new Size(270, 25);
            lblProgress.TabIndex = 8;
            lblProgress.Text = "0 / 0 completed — 0%";
            lblProgress.TextAlign = ContentAlignment.MiddleRight;
            lblProgress.Click += lblProgress_Click;

            // 
            // lblImport
            // 
            lblImport.AutoSize = true;
            lblImport.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblImport.ForeColor = Color.FromArgb(242, 242, 243);
            lblImport.Location = new Point(25, 8);
            lblImport.Name = "lblImport";
            lblImport.Size = new Size(155, 28);
            lblImport.TabIndex = 0;
            lblImport.Text = "Import Lessons";

            // 
            // lblEdit
            // 
            lblEdit.AutoSize = true;
            lblEdit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEdit.ForeColor = Color.FromArgb(242, 242, 243);
            lblEdit.Location = new Point(25, 253);
            lblEdit.Name = "lblEdit";
            lblEdit.Size = new Size(147, 28);
            lblEdit.TabIndex = 2;
            lblEdit.Text = "Lesson Details";

            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnBack.BackColor = Color.FromArgb(35, 35, 37);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(53, 53, 55);
            btnBack.FlatAppearance.BorderSize = 1;
            btnBack.FlatAppearance.MouseDownBackColor = Color.FromArgb(25, 25, 27);
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 45, 48);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(242, 242, 243);
            btnBack.Location = new Point(25, 784);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(150, 40);
            btnBack.TabIndex = 20;
            btnBack.Text = "←  Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // lblTotalCourseDuration
            // 
            lblTotalCourseDuration.AutoSize = true;
            lblTotalCourseDuration.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalCourseDuration.ForeColor = Color.FromArgb(176, 176, 180);
            lblTotalCourseDuration.Location = new Point(467, 347);
            lblTotalCourseDuration.Name = "lblTotalCourseDuration";
            lblTotalCourseDuration.Size = new Size(301, 28);
            lblTotalCourseDuration.TabIndex = 21;
            lblTotalCourseDuration.Text = "Total Course Duration : hh:mm\r\n";
            lblTotalCourseDuration.Click += label1_Click;

            // 
            // LessonsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 19);
            ClientSize = new Size(1000, 836);
            Controls.Add(lblTotalCourseDuration);
            Controls.Add(lblImport);
            Controls.Add(txtBulkLessons);
            Controls.Add(btnImportLessons);
            Controls.Add(lblEdit);
            Controls.Add(lblLessonName);
            Controls.Add(txtLessonName);
            Controls.Add(lblDuration);
            Controls.Add(nudDuration);
            Controls.Add(chkNoDuration);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Controls.Add(lblProgress);
            Controls.Add(progressLessons);
            Controls.Add(dgvLessons);
            Controls.Add(btnBack);
            MinimumSize = new Size(850, 650);
            Name = "LessonsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BAYSANGUR - Lessons";
            Load += LessonsForm_Load;

            ((System.ComponentModel.ISupportInitialize)dgvLessons).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDuration).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvLessons;

        private DataGridViewTextBoxColumn LessonID;
        private DataGridViewTextBoxColumn LessonName;
        private DataGridViewTextBoxColumn DurationMinutes;
        private DataGridViewCheckBoxColumn IsCompleted;

        private TextBox txtBulkLessons;
        private Button btnImportLessons;

        private Label lblImport;
        private Label lblEdit;

        private Label lblLessonName;
        private TextBox txtLessonName;

        private NumericUpDown nudDuration;
        private Label lblDuration;
        private CheckBox chkNoDuration;

        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

        private ProgressBar progressLessons;
        private Label lblProgress;

        private Button btnBack;
        private Label lblTotalCourseDuration;
    }
}

