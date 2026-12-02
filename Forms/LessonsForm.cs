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
    public partial class LessonsForm : Form
    {
        private int courseID;
        private LessonRepository repository = new LessonRepository();
        private int selectedLessonID = -1;
        private bool selectedLessonIsCompleted;
        private DateTime? selectedLessonCompletedDate;
        private MainForm mainForm;
        public LessonsForm(MainForm mainForm, int courseID)
        {
            InitializeComponent();
            this.courseID = courseID;
            this.mainForm = mainForm;
            dgvLessons.AutoGenerateColumns = false;
            lblTotalCourseDuration.Text =  CalcTotalCourseDuration();

        }
        private void LoadLessons()
        {
            List<Lesson> lessons =
                repository.GetLessonsByCourseID(courseID);

            dgvLessons.DataSource = lessons;
            UpdateProgress();
        }
        private string CalcTotalCourseDuration()
        {
            int totalCourseDuration = 0;

            List<Lesson> lessons =
                repository.GetLessonsByCourseID(courseID);

            foreach (Lesson lesson in lessons)
            {
                if (lesson.DurationMinutes != null)
                    totalCourseDuration += lesson.DurationMinutes.Value;
            }

            int hours = totalCourseDuration / 60;
            int minutes = totalCourseDuration % 60;

            return $"Total Course Duration-{hours:D2}:{minutes:D2}-h";
        }
        private void lblDescription_Click(object sender, EventArgs e)
        {

        }
        private void dgvCourses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void txtDescription_TextChanged(object sender, EventArgs e)
        {

        }
        private void dgvLessons_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvLessons.Columns[e.ColumnIndex].Name == "IsCompleted")
            {
                int lessonID = Convert.ToInt32(
                    dgvLessons.Rows[e.RowIndex].Cells["LessonID"].Value
                );

                bool isCompleted = Convert.ToBoolean(
                    dgvLessons.Rows[e.RowIndex].Cells["IsCompleted"].Value
                );

                DateTime? completedDate = isCompleted
                    ? DateTime.Now
                    : null;

                repository.UpdateLessonCompletion(
                    lessonID,
                    isCompleted,
                    completedDate
                );

                UpdateProgress();
            }
        }
        private void LessonsForm_Load(object sender, EventArgs e)
        {
            LoadLessons();
        }
        private void btnImportLessons_Click(object sender, EventArgs e)
        {
            string[] lines = txtBulkLessons.Lines;

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string lessonText = line.Trim();

                // Remove "Lesson 1:", "Lesson 2:", etc.
                int colonIndex = lessonText.IndexOf(':');

                if (colonIndex >= 0)
                {
                    lessonText = lessonText.Substring(colonIndex + 1).Trim();
                }

                int? duration = null;
                string lessonName = lessonText;

                // Look for " - "
                int dashIndex = lessonText.LastIndexOf(" - ");

                if (dashIndex >= 0)
                {
                    lessonName = lessonText.Substring(0, dashIndex).Trim();

                    string durationText =
                        lessonText.Substring(dashIndex + 3).Trim();

                    // Remove "min" / "minutes"
                    durationText = durationText
                        .Replace("minutes", "")
                        .Replace("minute", "")
                        .Replace("min", "")
                        .Trim();

                    if (int.TryParse(durationText, out int minutes))
                    {
                        duration = minutes;
                    }
                }

                Lesson lesson = new Lesson
                {
                    CourseID = courseID,
                    LessonName = lessonName,
                    DurationMinutes = duration,
                    IsCompleted = false,
                    CompletedDate = null
                };

                repository.AddLesson(lesson);
                // We'll temporarily add it to the grid.
                // Database saving comes later.
            }
            LoadLessons();
        }
        private void dgvLessons_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvLessons.IsCurrentCellDirty)
            {
                dgvLessons.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void dgvLessons_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            selectedLessonID = Convert.ToInt32(
              dgvLessons.Rows[e.RowIndex].Cells["LessonID"].Value
            );
            txtLessonName.Text =
                dgvLessons.Rows[e.RowIndex].Cells["LessonName"].Value?.ToString();

            object durationValue =
                dgvLessons.Rows[e.RowIndex].Cells["DurationMinutes"].Value;

            if (durationValue == DBNull.Value || durationValue == null)
            {
                chkNoDuration.Checked = true;
                nudDuration.Value = 0;
            }
            else
            {
                chkNoDuration.Checked = false;
                nudDuration.Value = Convert.ToDecimal(durationValue);
            }
            selectedLessonIsCompleted = Convert.ToBoolean(
                 dgvLessons.Rows[e.RowIndex].Cells["IsCompleted"].Value
            );

        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {

            if (selectedLessonID == -1)
            {
                MessageBox.Show("Please select a lesson first.");
                return;
            }

            Lesson lesson = new Lesson
            {
                LessonID = selectedLessonID,
                CourseID = courseID,
                LessonName = txtLessonName.Text,
                DurationMinutes = chkNoDuration.Checked
                     ? null
                     : (int)nudDuration.Value,
                IsCompleted = selectedLessonIsCompleted,
                CompletedDate = selectedLessonCompletedDate
            };

            repository.UpdateLessonDetails(lesson.LessonID, lesson.LessonName, lesson.DurationMinutes);

            LoadLessons();

            MessageBox.Show("Lesson updated successfully.");
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedLessonID == -1)
            {
                MessageBox.Show("Please select a lesson first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this lesson?",
                "Delete Lesson",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                repository.DeleteLesson(selectedLessonID);

                LoadLessons();

                MessageBox.Show("Lesson deleted successfully.");
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            selectedLessonID = -1;

            txtLessonName.Clear();
            nudDuration.Value = 0;

            dgvLessons.ClearSelection();
        }
        private void chkNoDuration_CheckedChanged(object sender, EventArgs e)
        {

            nudDuration.Enabled = !chkNoDuration.Checked;

        }
        private void UpdateProgress()
        {
            int totalLessons = dgvLessons.Rows.Count;
            int completedLessons = 0;

            foreach (DataGridViewRow row in dgvLessons.Rows)
            {
                if (Convert.ToBoolean(row.Cells["IsCompleted"].Value))
                {
                    completedLessons++;
                }
            }

            if (totalLessons == 0)
            {
                progressLessons.Value = 0;
                lblProgress.Text = "Progress: 0%";
                return;
            }

            int progress = (completedLessons * 100) / totalLessons;

            progressLessons.Value = progress;
            lblProgress.Text =
                $"{completedLessons} / {totalLessons} completed — {progress}%";
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            CoursesForm form = new CoursesForm(mainForm);
            mainForm.OpenForm(form);
        }

        private void lblProgress_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }

}
