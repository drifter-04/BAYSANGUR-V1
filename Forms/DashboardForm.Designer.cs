namespace BAYSANGUR_V1._0.Forms
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;

        private Panel pnlStudyTime;
        private Label lblStudyTimeTitle;
        private Label lblStudyTime;

        private Panel pnlLessons;
        private Label lblLessonsTitle;
        private Label lblLessons;

        private Panel pnlTasks;
        private Label lblTasksTitle;
        private Label lblTasks;

        private Panel pnlContinue;
        private Label lblContinueTitle;
        private Label lblCurrentLesson;
        private Button btnStartSession;

        private Panel pnlTodayTasks;
        private Label lblTodayTasksTitle;
        private DataGridView dgvTodayTasks;

        private Panel pnlActiveCourses;
        private Label lblActiveCoursesTitle;
        private DataGridView dgvActiveCourses;

        private Panel pnlWeeklyStudy;
        private Label lblWeeklyStudyTitle;

        private TableLayoutPanel tlpMain;
        private TableLayoutPanel tlpSummary;
        private TableLayoutPanel tlpData;
        private TableLayoutPanel tlpContinue;
        private TableLayoutPanel tlpTodayTasks;
        private TableLayoutPanel tlpActiveCourses;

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
            tlpMain = new TableLayoutPanel();
            tlpSummary = new TableLayoutPanel();
            pnlStudyTime = new Panel();
            lblStudyTime = new Label();
            lblStudyTimeTitle = new Label();
            pnlLessons = new Panel();
            lblLessons = new Label();
            lblLessonsTitle = new Label();
            pnlTasks = new Panel();
            lblTasks = new Label();
            lblTasksTitle = new Label();
            pnlContinue = new Panel();
            tlpContinue = new TableLayoutPanel();
            lblContinueTitle = new Label();
            lblCurrentLesson = new Label();
            btnStartSession = new Button();
            tlpData = new TableLayoutPanel();
            pnlTodayTasks = new Panel();
            tlpTodayTasks = new TableLayoutPanel();
            lblTodayTasksTitle = new Label();
            dgvTodayTasks = new DataGridView();
            pnlActiveCourses = new Panel();
            tlpActiveCourses = new TableLayoutPanel();
            lblActiveCoursesTitle = new Label();
            dgvActiveCourses = new DataGridView();
            pnlWeeklyStudy = new Panel();
            lblWeeklyStudyTitle = new Label();
            pnlHeader = new Panel();
            lblAppSubtitle = new Label();
            tlpMain.SuspendLayout();
            tlpSummary.SuspendLayout();
            pnlStudyTime.SuspendLayout();
            pnlLessons.SuspendLayout();
            pnlTasks.SuspendLayout();
            pnlContinue.SuspendLayout();
            tlpContinue.SuspendLayout();
            tlpData.SuspendLayout();
            pnlTodayTasks.SuspendLayout();
            tlpTodayTasks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTodayTasks).BeginInit();
            pnlActiveCourses.SuspendLayout();
            tlpActiveCourses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvActiveCourses).BeginInit();
            pnlWeeklyStudy.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // tlpMain
            // 
            tlpMain.BackColor = Color.FromArgb(18, 18, 19);
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(tlpSummary, 0, 0);
            tlpMain.Controls.Add(pnlContinue, 0, 1);
            tlpMain.Controls.Add(tlpData, 0, 2);
            tlpMain.Controls.Add(pnlWeeklyStudy, 0, 3);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 56);
            tlpMain.Margin = new Padding(0);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(24);
            tlpMain.RowCount = 4;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 270F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(1100, 819);
            tlpMain.TabIndex = 0;
            tlpMain.Paint += tlpMain_Paint_1;
            // 
            // tlpSummary
            // 
            tlpSummary.ColumnCount = 3;
            tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3334F));
            tlpSummary.Controls.Add(pnlStudyTime, 0, 0);
            tlpSummary.Controls.Add(pnlLessons, 1, 0);
            tlpSummary.Controls.Add(pnlTasks, 2, 0);
            tlpSummary.Dock = DockStyle.Fill;
            tlpSummary.Location = new Point(24, 24);
            tlpSummary.Margin = new Padding(0);
            tlpSummary.Name = "tlpSummary";
            tlpSummary.RowCount = 1;
            tlpSummary.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSummary.Size = new Size(1052, 112);
            tlpSummary.TabIndex = 1;
            // 
            // pnlStudyTime
            // 
            pnlStudyTime.BackColor = Color.FromArgb(24, 24, 26);
            pnlStudyTime.BorderStyle = BorderStyle.FixedSingle;
            pnlStudyTime.Controls.Add(lblStudyTime);
            pnlStudyTime.Controls.Add(lblStudyTimeTitle);
            pnlStudyTime.Dock = DockStyle.Fill;
            pnlStudyTime.Location = new Point(0, 0);
            pnlStudyTime.Margin = new Padding(0, 0, 8, 0);
            pnlStudyTime.Name = "pnlStudyTime";
            pnlStudyTime.Padding = new Padding(16);
            pnlStudyTime.Size = new Size(342, 112);
            pnlStudyTime.TabIndex = 0;
            // 
            // lblStudyTime
            // 
            lblStudyTime.AutoSize = true;
            lblStudyTime.Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold);
            lblStudyTime.ForeColor = Color.FromArgb(91, 124, 250);
            lblStudyTime.Location = new Point(16, 45);
            lblStudyTime.Name = "lblStudyTime";
            lblStudyTime.Size = new Size(150, 47);
            lblStudyTime.TabIndex = 1;
            lblStudyTime.Text = "00:00:00";
            // 
            // lblStudyTimeTitle
            // 
            lblStudyTimeTitle.AutoSize = true;
            lblStudyTimeTitle.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblStudyTimeTitle.ForeColor = Color.FromArgb(176, 176, 180);
            lblStudyTimeTitle.Location = new Point(16, 15);
            lblStudyTimeTitle.Name = "lblStudyTimeTitle";
            lblStudyTimeTitle.Size = new Size(170, 25);
            lblStudyTimeTitle.TabIndex = 0;
            lblStudyTimeTitle.Text = "Today's Study Time";
            // 
            // pnlLessons
            // 
            pnlLessons.BackColor = Color.FromArgb(24, 24, 26);
            pnlLessons.BorderStyle = BorderStyle.FixedSingle;
            pnlLessons.Controls.Add(lblLessons);
            pnlLessons.Controls.Add(lblLessonsTitle);
            pnlLessons.Dock = DockStyle.Fill;
            pnlLessons.Location = new Point(354, 0);
            pnlLessons.Margin = new Padding(4, 0, 4, 0);
            pnlLessons.Name = "pnlLessons";
            pnlLessons.Padding = new Padding(16);
            pnlLessons.Size = new Size(342, 112);
            pnlLessons.TabIndex = 1;
            // 
            // lblLessons
            // 
            lblLessons.AutoSize = true;
            lblLessons.Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold);
            lblLessons.ForeColor = Color.FromArgb(91, 124, 250);
            lblLessons.Location = new Point(16, 45);
            lblLessons.Name = "lblLessons";
            lblLessons.Size = new Size(92, 47);
            lblLessons.TabIndex = 0;
            lblLessons.Text = "0 / 0";
            // 
            // lblLessonsTitle
            // 
            lblLessonsTitle.AutoSize = true;
            lblLessonsTitle.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblLessonsTitle.ForeColor = Color.FromArgb(176, 176, 180);
            lblLessonsTitle.Location = new Point(16, 15);
            lblLessonsTitle.Name = "lblLessonsTitle";
            lblLessonsTitle.Size = new Size(174, 25);
            lblLessonsTitle.TabIndex = 1;
            lblLessonsTitle.Text = "Lessons Completed";
            // 
            // pnlTasks
            // 
            pnlTasks.BackColor = Color.FromArgb(24, 24, 26);
            pnlTasks.BorderStyle = BorderStyle.FixedSingle;
            pnlTasks.Controls.Add(lblTasks);
            pnlTasks.Controls.Add(lblTasksTitle);
            pnlTasks.Dock = DockStyle.Fill;
            pnlTasks.Location = new Point(708, 0);
            pnlTasks.Margin = new Padding(8, 0, 0, 0);
            pnlTasks.Name = "pnlTasks";
            pnlTasks.Padding = new Padding(16);
            pnlTasks.Size = new Size(344, 112);
            pnlTasks.TabIndex = 2;
            // 
            // lblTasks
            // 
            lblTasks.AutoSize = true;
            lblTasks.Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold);
            lblTasks.ForeColor = Color.FromArgb(91, 124, 250);
            lblTasks.Location = new Point(16, 45);
            lblTasks.Name = "lblTasks";
            lblTasks.Size = new Size(92, 47);
            lblTasks.TabIndex = 0;
            lblTasks.Text = "0 / 0";
            // 
            // lblTasksTitle
            // 
            lblTasksTitle.AutoSize = true;
            lblTasksTitle.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblTasksTitle.ForeColor = Color.FromArgb(176, 176, 180);
            lblTasksTitle.Location = new Point(16, 15);
            lblTasksTitle.Name = "lblTasksTitle";
            lblTasksTitle.Size = new Size(151, 25);
            lblTasksTitle.TabIndex = 1;
            lblTasksTitle.Text = "Tasks Completed";
            // 
            // pnlContinue
            // 
            pnlContinue.BackColor = Color.FromArgb(24, 24, 26);
            pnlContinue.BorderStyle = BorderStyle.FixedSingle;
            pnlContinue.Controls.Add(tlpContinue);
            pnlContinue.Dock = DockStyle.Fill;
            pnlContinue.Location = new Point(24, 144);
            pnlContinue.Margin = new Padding(0, 8, 0, 8);
            pnlContinue.Name = "pnlContinue";
            pnlContinue.Size = new Size(1052, 84);
            pnlContinue.TabIndex = 2;
            // 
            // tlpContinue
            // 
            tlpContinue.ColumnCount = 2;
            tlpContinue.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpContinue.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tlpContinue.Controls.Add(lblContinueTitle, 0, 0);
            tlpContinue.Controls.Add(lblCurrentLesson, 0, 1);
            tlpContinue.Controls.Add(btnStartSession, 1, 1);
            tlpContinue.Dock = DockStyle.Fill;
            tlpContinue.Location = new Point(0, 0);
            tlpContinue.Margin = new Padding(0);
            tlpContinue.Name = "tlpContinue";
            tlpContinue.Padding = new Padding(18, 10, 18, 10);
            tlpContinue.RowCount = 2;
            tlpContinue.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tlpContinue.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpContinue.Size = new Size(1050, 82);
            tlpContinue.TabIndex = 0;
            // 
            // lblContinueTitle
            // 
            tlpContinue.SetColumnSpan(lblContinueTitle, 2);
            lblContinueTitle.Dock = DockStyle.Fill;
            lblContinueTitle.Font = new Font("Segoe UI Semibold", 13.5F, FontStyle.Bold);
            lblContinueTitle.ForeColor = Color.FromArgb(242, 242, 243);
            lblContinueTitle.Location = new Point(21, 10);
            lblContinueTitle.Name = "lblContinueTitle";
            lblContinueTitle.Size = new Size(1008, 28);
            lblContinueTitle.TabIndex = 0;
            lblContinueTitle.Text = "Continue Studying";
            lblContinueTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCurrentLesson
            // 
            lblCurrentLesson.AutoEllipsis = true;
            lblCurrentLesson.Dock = DockStyle.Fill;
            lblCurrentLesson.Font = new Font("Segoe UI", 10.5F);
            lblCurrentLesson.ForeColor = Color.FromArgb(176, 176, 180);
            lblCurrentLesson.Location = new Point(18, 40);
            lblCurrentLesson.Margin = new Padding(0, 2, 12, 0);
            lblCurrentLesson.Name = "lblCurrentLesson";
            lblCurrentLesson.Size = new Size(852, 32);
            lblCurrentLesson.TabIndex = 1;
            lblCurrentLesson.Text = "No lesson selected";
            lblCurrentLesson.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnStartSession
            // 
            btnStartSession.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnStartSession.BackColor = Color.FromArgb(91, 124, 250);
            btnStartSession.Cursor = Cursors.Hand;
            btnStartSession.FlatAppearance.BorderSize = 0;
            btnStartSession.FlatAppearance.MouseDownBackColor = Color.FromArgb(70, 92, 190);
            btnStartSession.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 139, 255);
            btnStartSession.FlatStyle = FlatStyle.Flat;
            btnStartSession.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnStartSession.ForeColor = Color.FromArgb(242, 242, 243);
            btnStartSession.Location = new Point(902, 39);
            btnStartSession.Margin = new Padding(8, 1, 0, 0);
            btnStartSession.MinimumSize = new Size(120, 36);
            btnStartSession.Name = "btnStartSession";
            btnStartSession.Size = new Size(130, 36);
            btnStartSession.TabIndex = 2;
            btnStartSession.Text = "Start Session";
            btnStartSession.UseVisualStyleBackColor = false;
            btnStartSession.Click += btnStartSession_Click_1;
            // 
            // tlpData
            // 
            tlpData.ColumnCount = 2;
            tlpData.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpData.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpData.Controls.Add(pnlTodayTasks, 0, 0);
            tlpData.Controls.Add(pnlActiveCourses, 1, 0);
            tlpData.Dock = DockStyle.Fill;
            tlpData.Location = new Point(24, 236);
            tlpData.Margin = new Padding(0);
            tlpData.Name = "tlpData";
            tlpData.RowCount = 1;
            tlpData.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpData.Size = new Size(1052, 270);
            tlpData.TabIndex = 3;
            // 
            // pnlTodayTasks
            // 
            pnlTodayTasks.BackColor = Color.FromArgb(24, 24, 26);
            pnlTodayTasks.BorderStyle = BorderStyle.FixedSingle;
            pnlTodayTasks.Controls.Add(tlpTodayTasks);
            pnlTodayTasks.Dock = DockStyle.Fill;
            pnlTodayTasks.Location = new Point(0, 0);
            pnlTodayTasks.Margin = new Padding(0, 0, 6, 0);
            pnlTodayTasks.Name = "pnlTodayTasks";
            pnlTodayTasks.Size = new Size(520, 270);
            pnlTodayTasks.TabIndex = 0;
            // 
            // tlpTodayTasks
            // 
            tlpTodayTasks.ColumnCount = 1;
            tlpTodayTasks.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTodayTasks.Controls.Add(lblTodayTasksTitle, 0, 0);
            tlpTodayTasks.Controls.Add(dgvTodayTasks, 0, 1);
            tlpTodayTasks.Dock = DockStyle.Fill;
            tlpTodayTasks.Location = new Point(0, 0);
            tlpTodayTasks.Margin = new Padding(0);
            tlpTodayTasks.Name = "tlpTodayTasks";
            tlpTodayTasks.Padding = new Padding(16);
            tlpTodayTasks.RowCount = 2;
            tlpTodayTasks.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpTodayTasks.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTodayTasks.Size = new Size(518, 268);
            tlpTodayTasks.TabIndex = 0;
            // 
            // lblTodayTasksTitle
            // 
            lblTodayTasksTitle.Dock = DockStyle.Fill;
            lblTodayTasksTitle.Font = new Font("Segoe UI Semibold", 13.5F, FontStyle.Bold);
            lblTodayTasksTitle.ForeColor = Color.FromArgb(242, 242, 243);
            lblTodayTasksTitle.Location = new Point(19, 16);
            lblTodayTasksTitle.Name = "lblTodayTasksTitle";
            lblTodayTasksTitle.Size = new Size(480, 42);
            lblTodayTasksTitle.TabIndex = 0;
            lblTodayTasksTitle.Text = "Today's Tasks";
            lblTodayTasksTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvTodayTasks
            // 
            dgvTodayTasks.ColumnHeadersHeight = 29;
            dgvTodayTasks.Dock = DockStyle.Fill;
            dgvTodayTasks.Enabled = false;
            dgvTodayTasks.Location = new Point(19, 61);
            dgvTodayTasks.Name = "dgvTodayTasks";
            dgvTodayTasks.RowHeadersWidth = 51;
            dgvTodayTasks.Size = new Size(480, 188);
            dgvTodayTasks.TabIndex = 1;
            // 
            // pnlActiveCourses
            // 
            pnlActiveCourses.BackColor = Color.FromArgb(24, 24, 26);
            pnlActiveCourses.BorderStyle = BorderStyle.FixedSingle;
            pnlActiveCourses.Controls.Add(tlpActiveCourses);
            pnlActiveCourses.Dock = DockStyle.Fill;
            pnlActiveCourses.Location = new Point(532, 0);
            pnlActiveCourses.Margin = new Padding(6, 0, 0, 0);
            pnlActiveCourses.Name = "pnlActiveCourses";
            pnlActiveCourses.Size = new Size(520, 270);
            pnlActiveCourses.TabIndex = 1;
            // 
            // tlpActiveCourses
            // 
            tlpActiveCourses.ColumnCount = 1;
            tlpActiveCourses.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpActiveCourses.Controls.Add(lblActiveCoursesTitle, 0, 0);
            tlpActiveCourses.Controls.Add(dgvActiveCourses, 0, 1);
            tlpActiveCourses.Dock = DockStyle.Fill;
            tlpActiveCourses.Location = new Point(0, 0);
            tlpActiveCourses.Margin = new Padding(0);
            tlpActiveCourses.Name = "tlpActiveCourses";
            tlpActiveCourses.Padding = new Padding(16);
            tlpActiveCourses.RowCount = 2;
            tlpActiveCourses.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpActiveCourses.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpActiveCourses.Size = new Size(518, 268);
            tlpActiveCourses.TabIndex = 0;
            // 
            // lblActiveCoursesTitle
            // 
            lblActiveCoursesTitle.Dock = DockStyle.Fill;
            lblActiveCoursesTitle.Font = new Font("Segoe UI Semibold", 13.5F, FontStyle.Bold);
            lblActiveCoursesTitle.ForeColor = Color.FromArgb(242, 242, 243);
            lblActiveCoursesTitle.Location = new Point(19, 16);
            lblActiveCoursesTitle.Name = "lblActiveCoursesTitle";
            lblActiveCoursesTitle.Size = new Size(480, 42);
            lblActiveCoursesTitle.TabIndex = 0;
            lblActiveCoursesTitle.Text = "Active Courses";
            lblActiveCoursesTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvActiveCourses
            // 
            dgvActiveCourses.ColumnHeadersHeight = 29;
            dgvActiveCourses.Dock = DockStyle.Fill;
            dgvActiveCourses.Location = new Point(19, 61);
            dgvActiveCourses.Name = "dgvActiveCourses";
            dgvActiveCourses.RowHeadersWidth = 51;
            dgvActiveCourses.Size = new Size(480, 188);
            dgvActiveCourses.TabIndex = 1;
            // 
            // pnlWeeklyStudy
            // 
            pnlWeeklyStudy.BackColor = Color.FromArgb(24, 24, 26);
            pnlWeeklyStudy.BorderStyle = BorderStyle.FixedSingle;
            pnlWeeklyStudy.Controls.Add(lblWeeklyStudyTitle);
            pnlWeeklyStudy.Dock = DockStyle.Fill;
            pnlWeeklyStudy.Location = new Point(24, 514);
            pnlWeeklyStudy.Margin = new Padding(0, 8, 0, 0);
            pnlWeeklyStudy.Name = "pnlWeeklyStudy";
            pnlWeeklyStudy.Size = new Size(1052, 281);
            pnlWeeklyStudy.TabIndex = 4;
            // 
            // lblWeeklyStudyTitle
            // 
            lblWeeklyStudyTitle.Dock = DockStyle.Top;
            lblWeeklyStudyTitle.Font = new Font("Segoe UI Semibold", 13.5F, FontStyle.Bold);
            lblWeeklyStudyTitle.ForeColor = Color.FromArgb(242, 242, 243);
            lblWeeklyStudyTitle.Location = new Point(0, 0);
            lblWeeklyStudyTitle.Name = "lblWeeklyStudyTitle";
            lblWeeklyStudyTitle.Padding = new Padding(16, 4, 16, 0);
            lblWeeklyStudyTitle.Size = new Size(1050, 44);
            lblWeeklyStudyTitle.TabIndex = 0;
            lblWeeklyStudyTitle.Text = "Weekly Study Time";
            lblWeeklyStudyTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(9, 9, 10);
            pnlHeader.Controls.Add(lblAppSubtitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1100, 56);
            pnlHeader.TabIndex = 1;
            pnlHeader.Paint += pnlHeader_Paint_2;
            // 
            // lblAppSubtitle
            // 
            lblAppSubtitle.AutoSize = true;
            lblAppSubtitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAppSubtitle.ForeColor = Color.FromArgb(119, 119, 124);
            lblAppSubtitle.Location = new Point(24, 12);
            lblAppSubtitle.Name = "lblAppSubtitle";
            lblAppSubtitle.Size = new Size(262, 31);
            lblAppSubtitle.TabIndex = 3;
            lblAppSubtitle.Text = "Study & Life Management";
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 19);
            ClientSize = new Size(1100, 875);
            Controls.Add(tlpMain);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(900, 738);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BAYSANGUR - Dashboard";
            Load += DashboardForm_Load;
            tlpMain.ResumeLayout(false);
            tlpSummary.ResumeLayout(false);
            pnlStudyTime.ResumeLayout(false);
            pnlStudyTime.PerformLayout();
            pnlLessons.ResumeLayout(false);
            pnlLessons.PerformLayout();
            pnlTasks.ResumeLayout(false);
            pnlTasks.PerformLayout();
            pnlContinue.ResumeLayout(false);
            tlpContinue.ResumeLayout(false);
            tlpData.ResumeLayout(false);
            pnlTodayTasks.ResumeLayout(false);
            tlpTodayTasks.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTodayTasks).EndInit();
            pnlActiveCourses.ResumeLayout(false);
            tlpActiveCourses.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvActiveCourses).EndInit();
            pnlWeeklyStudy.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        // ================================================================
        // DARK DATAGRIDVIEW CONFIGURATION
        // ================================================================

        private void ConfigureDataGridView(DataGridView grid)
        {
            grid.BackgroundColor =
                Color.FromArgb(
                    18,
                    18,
                    19);

            grid.BorderStyle =
                BorderStyle.None;

            grid.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            grid.AllowUserToAddRows =
                false;

            grid.AllowUserToDeleteRows =
                false;

            grid.AllowUserToResizeRows =
                false;

            grid.AllowUserToResizeColumns =
                true;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;

            grid.EnableHeadersVisualStyles =
                false;

            grid.GridColor =
                Color.FromArgb(
                    41,
                    41,
                    43);

            grid.ReadOnly =
                true;

            grid.RowHeadersVisible =
                false;

            grid.MultiSelect =
                false;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            // ------------------------------------------------------------
            // HEADER
            // ------------------------------------------------------------

            grid.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(
                    24,
                    24,
                    26);

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(
                    242,
                    242,
                    243);

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Segoe UI Semibold",
                    9.5F,
                    FontStyle.Bold);

            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(
                    24,
                    24,
                    26);

            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.FromArgb(
                    242,
                    242,
                    243);

            grid.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(
                    8,
                    0,
                    8,
                    0);

            grid.ColumnHeadersHeight =
                36;

            grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // ------------------------------------------------------------
            // NORMAL ROWS
            // ------------------------------------------------------------

            grid.DefaultCellStyle.BackColor =
                Color.FromArgb(
                    18,
                    18,
                    19);

            grid.DefaultCellStyle.ForeColor =
                Color.FromArgb(
                    242,
                    242,
                    243);

            grid.DefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    9.5F,
                    FontStyle.Regular);

            grid.DefaultCellStyle.Padding =
                new Padding(
                    8,
                    0,
                    8,
                    0);

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(
                    41,
                    41,
                    43);

            grid.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(
                    242,
                    242,
                    243);

            grid.DefaultCellStyle.WrapMode =
                DataGridViewTriState.False;

            // ------------------------------------------------------------
            // ALTERNATING ROWS
            // ------------------------------------------------------------

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(
                    28,
                    28,
                    29);

            grid.AlternatingRowsDefaultCellStyle.ForeColor =
                Color.FromArgb(
                    242,
                    242,
                    243);

            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(
                    41,
                    41,
                    43);

            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor =
                Color.FromArgb(
                    242,
                    242,
                    243);

            // ------------------------------------------------------------
            // ROWS
            // ------------------------------------------------------------

            grid.RowTemplate.Height =
                36;
        }
        private Label lblAppSubtitle;
    }
}