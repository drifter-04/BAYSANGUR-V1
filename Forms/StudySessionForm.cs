using Baysangur.Models;
using BAYSANGUR_V1._0.Data;
using BAYSANGUR_V1._0.Model;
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

    public partial class StudySessionForm : Form
    {
        private System.Windows.Forms.Timer studyTimer;
        private DateTime sessionStartTime;
        private MainForm mainForm;
        private StudySessionRepository studySessionRepository =
    new StudySessionRepository();

        private LessonRepository lessonRepository = new LessonRepository();

        private int currentSessionID = 0;

        private bool isPaused = false;
        private TimeSpan pausedTime = TimeSpan.Zero;
        private DateTime pauseStartTime;
        public StudySessionForm(MainForm mainForm)
        {
            InitializeComponent();
            studyTimer = new System.Windows.Forms.Timer();
            studyTimer.Interval = 1000;
            studyTimer.Tick += StudyTimer_Tick;

            lblTimer.Text = "00:00:00";

            btnStop.Enabled = false;
            this.mainForm = mainForm;
            dgvLessons.Enabled = false;
            SetupLessonsGrid();
            LoadLessons();

        }
        private void SetupLessonsGrid()
        {
            dgvLessons.Columns.Clear();
            dgvLessons.AutoGenerateColumns = false;

            DataGridViewCheckBoxColumn selectColumn =
                new DataGridViewCheckBoxColumn();

            selectColumn.Name = "Select";
            selectColumn.HeaderText = "Select";

            DataGridViewTextBoxColumn courseColumn =
                new DataGridViewTextBoxColumn();

            courseColumn.Name = "CourseName";
            courseColumn.HeaderText = "Course";

            DataGridViewTextBoxColumn lessonColumn =
                new DataGridViewTextBoxColumn();

            lessonColumn.Name = "LessonName";
            lessonColumn.HeaderText = "Lesson";

            DataGridViewTextBoxColumn durationColumn =
                new DataGridViewTextBoxColumn();

            durationColumn.Name = "DurationMinutes";
            durationColumn.HeaderText = "Duration";

            DataGridViewTextBoxColumn lessonIDColumn =
                new DataGridViewTextBoxColumn();

            lessonIDColumn.Name = "LessonID";
            lessonIDColumn.HeaderText = "Lesson ID";
            lessonIDColumn.Visible = false;

            dgvLessons.Columns.Add(selectColumn);
            dgvLessons.Columns.Add(courseColumn);
            dgvLessons.Columns.Add(lessonColumn);
            dgvLessons.Columns.Add(durationColumn);
            dgvLessons.Columns.Add(lessonIDColumn);

            dgvLessons.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvLessons.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvLessons.MultiSelect = false;
            dgvLessons.AllowUserToAddRows = false;
            dgvLessons.RowHeadersVisible = false;
        }
        private void LoadLessons()
        {
            List<Lesson> lessons =
                lessonRepository.GetIncompleteLessonsFromActiveCourses();

            dgvLessons.Rows.Clear();

            foreach (Lesson lesson in lessons)
            {
                dgvLessons.Rows.Add(
                    false,
                    lesson.CourseName,
                    lesson.LessonName,
                    lesson.DurationMinutes,
                    lesson.LessonID
                );
            }
        }
        private void StudyTimer_Tick(object sender, EventArgs e)
        {
            TimeSpan elapsed =
                DateTime.Now - sessionStartTime - pausedTime;

            lblTimer.Text = elapsed.ToString(@"hh\:mm\:ss");
        }
        private void StudySessionForm_Load(object sender, EventArgs e)
        {

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            dgvLessons.Enabled = true;
            StudySession session = new StudySession
            {
                StartTime = DateTime.Now,
                EndTime = null
            };

            currentSessionID = studySessionRepository.AddSession(session);

            sessionStartTime = session.StartTime;
            pausedTime = TimeSpan.Zero;

            studyTimer.Start();

            btnStart.Enabled = false;
            btnStop.Enabled = true;

            isPaused = false;
            btnPauseResume.Text = "Pause";
            btnPauseResume.Enabled = true;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {

        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            studyTimer.Stop();

            // If the session is currently paused,
            // include the current pause duration
            if (isPaused)
            {
                pausedTime += DateTime.Now - pauseStartTime;
            }

            isPaused = false;

            btnPauseResume.Text = "Pause";
            btnPauseResume.Enabled = false;

            DateTime endTime = DateTime.Now;

            StudySession session = new StudySession
            {
                SessionID = currentSessionID,
                StartTime = sessionStartTime,
                EndTime = endTime,
                PausedSeconds = (int)pausedTime.TotalSeconds
            };

            studySessionRepository.UpdateSession(session);
            foreach (DataGridViewRow row in dgvLessons.Rows)
            {
                bool selected = Convert.ToBoolean(
                    row.Cells["Select"].Value);

                if (!selected)
                    continue;

                int lessonID = Convert.ToInt32(
                    row.Cells["LessonID"].Value);

                int duration = 0;

                if (row.Cells["DurationMinutes"].Value != null &&
                    row.Cells["DurationMinutes"].Value != DBNull.Value)
                {
                    duration = Convert.ToInt32(
                        row.Cells["DurationMinutes"].Value);
                }

                // Save lesson to this study session
                studySessionRepository.AddLessonToSession(
                    currentSessionID,
                    lessonID,
                    duration);

                // Mark lesson as completed
                lessonRepository.UpdateLessonCompletion(
                    lessonID,
                    true,
                    DateTime.Now);
            }

            btnStart.Enabled = true;
            btnStop.Enabled = false;

            MessageBox.Show("Study session saved successfully.");
        }

        private void btnPauseResume_Click(object sender, EventArgs e)
        {
            if (!isPaused)
            {
                // Pause
                studyTimer.Stop();

                pauseStartTime = DateTime.Now;

                isPaused = true;
                btnPauseResume.Text = "Resume";
                btnStop.Enabled = false;
            }
            else
            {
                // Resume
                pausedTime += DateTime.Now - pauseStartTime;

                studyTimer.Start();

                isPaused = false;
                btnPauseResume.Text = "Pause";
                btnStop.Enabled = true;
            }
        }

        private void lblTimer_Click(object sender, EventArgs e)
        {

        }
    }
}