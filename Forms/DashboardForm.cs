using Baysangur.Data;
using Baysangur.Models;
using BAYSANGUR_V1._0.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace BAYSANGUR_V1._0.Forms
{
    public partial class DashboardForm : Form
    {
        private LessonRepository lessonRepository = new LessonRepository();
        private TaskRepository taskRepository = new TaskRepository();
        private StudySessionRepository studySessionRepository = new StudySessionRepository();
        private CourseRepository courseRepository = new CourseRepository();
        private DataTable weeklyStudyData;
        private Lesson currentLesson;
        private MainForm mainForm;
        public DashboardForm(MainForm mainForm)
        {
            InitializeComponent();
            btnStartSession.Click += btnStartSession_Click;
            this.mainForm = mainForm;
            dgvActiveCourses.CellPainting += dgvActiveCourses_CellPainting;
            dgvTodayTasks.CellFormatting += dgvTodayTasks_CellFormatting;
            LoadLessonStatistics();
            LoadTaskStatistics();
            LoadStudyTime();
            LoadActiveCourses();
            LoadTodayTasks();
            LoadWeeklyStudyTime();
            LoadContinueStudying();

        }
        private void btnStartSession_Click(object sender, EventArgs e)
        {
            StudySessionForm studySessionForm = new StudySessionForm(mainForm);
            mainForm.OpenForm(studySessionForm);

        }
        private void LoadContinueStudying()
        {
            currentLesson = lessonRepository.GetNextIncompleteLesson();

            if (currentLesson == null)
            {
                lblCurrentLesson.Text = "No incomplete lessons";
                btnStartSession.Enabled = false;
                return;
            }

            lblCurrentLesson.Text =
                $"{currentLesson.CourseName} - {currentLesson.LessonName}";

            btnStartSession.Enabled = true;
        }
        private void LoadWeeklyStudyTime()
        {
            weeklyStudyData =
                studySessionRepository.GetWeeklyStudyTime();

            pnlWeeklyStudy.Paint += pnlWeeklyStudy_Paint;

            pnlWeeklyStudy.Invalidate();
        }
        private void pnlWeeklyStudy_Paint(
    object sender,
    PaintEventArgs e)
        {
            if (weeklyStudyData == null)
                return;

            Graphics g = e.Graphics;

            int chartLeft = 45;
            int chartBottom = pnlWeeklyStudy.Height - 35;
            int chartTop = 50;
            int chartHeight = chartBottom - chartTop;

            int chartWidth = pnlWeeklyStudy.Width - chartLeft - 20;

            int barWidth = 30;
            int gap = (chartWidth - (barWidth * 7)) / 8;

            double maxSeconds = 0;

            foreach (DataRow row in weeklyStudyData.Rows)
            {
                double seconds =
                    Convert.ToDouble(row["TotalSeconds"]);

                if (seconds > maxSeconds)
                    maxSeconds = seconds;
            }

            // Give the chart some room even when study time is small.
            if (maxSeconds < 3600)
                maxSeconds = 3600;

            // Round the maximum up to a nice hour value.
            maxSeconds =
                Math.Ceiling(maxSeconds / 3600) * 3600;

            // Draw horizontal grid lines.
            int gridLines = 4;

            for (int i = 0; i <= gridLines; i++)
            {
                int y =
                    chartBottom -
                    (int)(chartHeight * (i / (double)gridLines));

                using (Pen pen =
                       new Pen(Color.LightGray))
                {
                    g.DrawLine(
                        pen,
                        chartLeft,
                        y,
                        pnlWeeklyStudy.Width - 20,
                        y);
                }

                int minutes =
                    (int)(maxSeconds / 60 * (i / (double)gridLines));

                string label;

                if (minutes >= 60)
                {
                    int hours = minutes / 60;
                    int remainingMinutes = minutes % 60;

                    label = remainingMinutes == 0
                        ? $"{hours}h"
                        : $"{hours}h {remainingMinutes}m";
                }
                else
                {
                    label = $"{minutes}m";
                }

                TextRenderer.DrawText(
                    g,
                    label,
                    pnlWeeklyStudy.Font,
                    new Rectangle(
                        0,
                        y - 10,
                        chartLeft - 5,
                        20),
                    Color.Gray,
                    TextFormatFlags.Right);
            }

            string[] days =
            {
        "Mon", "Tue", "Wed", "Thu",
        "Fri", "Sat", "Sun"
    };

            for (int i = 0; i < 7; i++)
            {
                DateTime day =
                    DateTime.Today.AddDays(
                        -(int)DateTime.Today.DayOfWeek + 1 + i);

                double seconds = 0;

                foreach (DataRow row in weeklyStudyData.Rows)
                {
                    DateTime studyDate =
                        Convert.ToDateTime(row["StudyDate"]);

                    if (studyDate.Date == day.Date)
                    {
                        seconds =
                            Convert.ToDouble(row["TotalSeconds"]);

                        break;
                    }
                }

                int barHeight =
                    (int)((seconds / maxSeconds) * chartHeight);

                int x =
                    chartLeft +
                    gap +
                    i * (barWidth + gap);

                int y =
                    chartBottom - barHeight;

                // Draw bar
                if (barHeight > 0)
                {
                    using (Brush brush =
                           new SolidBrush(
                               Color.FromArgb(99, 102, 241)))
                    {
                        g.FillRectangle(
                            brush,
                            x,
                            y,
                            barWidth,
                            barHeight);
                    }
                }

                // Duration above bar
                if (seconds > 0)
                {
                    TimeSpan time =
                        TimeSpan.FromSeconds(seconds);

                    string duration;

                    if (time.TotalHours >= 1)
                    {
                        duration =
                            $"{(int)time.TotalHours}h";

                        if (time.Minutes > 0)
                            duration += $" {time.Minutes}m";
                    }
                    else
                    {
                        duration =
                            $"{time.Minutes}m";
                    }

                    TextRenderer.DrawText(
                        g,
                        duration,
                        pnlWeeklyStudy.Font,
                        new Rectangle(
                            x - 15,
                            y - 22,
                            barWidth + 30,
                            20),
                        Color.Black,
                        TextFormatFlags.HorizontalCenter);
                }

                // Day name
                TextRenderer.DrawText(
                    g,
                    days[i],
                    pnlWeeklyStudy.Font,
                    new Rectangle(
                        x - 10,
                        chartBottom + 5,
                        barWidth + 20,
                        20),
                    Color.Black,
                    TextFormatFlags.HorizontalCenter);
            }
        }
        private void LoadTaskStatistics()
        {
            var statistics = taskRepository.GetTaskStatistics();

            lblTasks.Text =
                $"{statistics.completedTasks} / {statistics.totalTasks}";
        }
        private void LoadActiveCourses()
        {
            DataTable courses = courseRepository.GetActiveCourses();

            dgvActiveCourses.DataSource = courses;

            dgvActiveCourses.Columns["Course"].HeaderText = "Course";
            dgvActiveCourses.Columns["Progress"].HeaderText = "Progress";

            dgvActiveCourses.Columns["Progress"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            dgvActiveCourses.RowTemplate.Height = 35;

            ApplyDarkGridStyle(dgvActiveCourses);
        }
        private void ApplyDarkGridStyle(DataGridView grid)
        {
            grid.BackgroundColor =
                Color.FromArgb(18, 18, 19);

            grid.BorderStyle =
                BorderStyle.None;

            grid.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            grid.GridColor =
                Color.FromArgb(41, 41, 43);

            grid.EnableHeadersVisualStyles =
                false;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(24, 24, 26);

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(242, 242, 243);

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Segoe UI Semibold",
                    9.5F,
                    FontStyle.Bold);

            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(24, 24, 26);

            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.FromArgb(242, 242, 243);

            grid.ColumnHeadersHeight =
                36;

            grid.DefaultCellStyle.BackColor =
                Color.FromArgb(18, 18, 19);

            grid.DefaultCellStyle.ForeColor =
                Color.FromArgb(242, 242, 243);

            grid.DefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    9.5F,
                    FontStyle.Regular);

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(41, 41, 43);

            grid.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(242, 242, 243);

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(28, 28, 29);

            grid.AlternatingRowsDefaultCellStyle.ForeColor =
                Color.FromArgb(242, 242, 243);

            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(41, 41, 43);

            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor =
                Color.FromArgb(242, 242, 243);

            grid.RowHeadersVisible =
                false;

            grid.AllowUserToAddRows =
                false;

            grid.AllowUserToDeleteRows =
                false;

            grid.AllowUserToResizeRows =
                false;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.MultiSelect =
                false;

            grid.ReadOnly =
                true;

            grid.RowTemplate.Height =
                36;
        }
        private void dgvActiveCourses_CellPainting(
    object sender,
    DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvActiveCourses.Columns[e.ColumnIndex].Name != "Progress")
                return;

            if (e.Value == null)
                return;

            int progress = Convert.ToInt32(e.Value);

            e.PaintBackground(e.CellBounds, true);

            Rectangle barRectangle = new Rectangle(
                e.CellBounds.X + 5,
                e.CellBounds.Y + 8,
                e.CellBounds.Width - 10,
                e.CellBounds.Height - 16);

            using (Brush backgroundBrush =
                   new SolidBrush(Color.FromArgb(229, 231, 235)))
            {
                e.Graphics.FillRectangle(
                    backgroundBrush,
                    barRectangle);
            }

            int progressWidth =
                (int)(barRectangle.Width * (progress / 100.0));

            if (progressWidth > 0)
            {
                Rectangle progressRectangle = new Rectangle(
                    barRectangle.X,
                    barRectangle.Y,
                    progressWidth,
                    barRectangle.Height);

                using (Brush progressBrush =
                       new SolidBrush(Color.FromArgb(99, 102, 241)))
                {
                    e.Graphics.FillRectangle(
                        progressBrush,
                        progressRectangle);
                }
            }

            TextRenderer.DrawText(
                e.Graphics,
                progress + "%",
                e.CellStyle.Font,
                e.CellBounds,
                Color.Black,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter);

            e.Handled = true;
        }
        private void LoadTodayTasks()
        {
            DataTable tasks = taskRepository.GetTodayTasks();

            dgvTodayTasks.DataSource = tasks;
            dgvTodayTasks.Columns["TaskID"].Visible = false;
            dgvTodayTasks.Columns["DueDate"].Visible = false;
            dgvTodayTasks.Columns["Priority"].Visible = false;
            dgvTodayTasks.Columns["IsCompleted"].Visible = false;
            ApplyDarkGridStyle(dgvTodayTasks);
        }
        private void dgvTodayTasks_CellFormatting(
    object sender,
    DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            bool isCompleted = Convert.ToBoolean(
                dgvTodayTasks.Rows[e.RowIndex]
                    .Cells["IsCompleted"]
                    .Value
            );

            if (isCompleted)
            {
                e.CellStyle.Font = new Font(
                    e.CellStyle.Font,
                    FontStyle.Strikeout
                );
            }
        }
        private void LoadLessonStatistics()
        {
            var statistics = lessonRepository.GetLessonStatistics();

            lblLessons.Text = $"{statistics.completedLessons} / {statistics.totalLessons}";
        }
        private void LoadStudyTime()
        {
            int totalSeconds =
    studySessionRepository.GetTodayStudyTimeSeconds();

            TimeSpan studyTime =
                TimeSpan.FromSeconds(totalSeconds);

            lblStudyTime.Text =
                studyTime.ToString(@"hh\:mm\:ss");
        }
        private void DashboardForm_Load(object sender, EventArgs e)
        {

        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlHeader_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void tlpMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tlpMain_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void pnlHeader_Paint_2(object sender, PaintEventArgs e)
        {

        }

        private void btnStartSession_Click_1(object sender, EventArgs e)
        {

        }

        private void lblAppName_Click(object sender, EventArgs e)
        {

        }
    }
}
