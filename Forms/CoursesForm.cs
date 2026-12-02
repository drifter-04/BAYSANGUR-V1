using Baysangur.Data;
using Baysangur.Models;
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
    public partial class CoursesForm : Form
    {
        private CourseRepository repository = new CourseRepository();
        private int selectedCourseID = 0;
        private MainForm mainForm;
        public CoursesForm(MainForm mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
        }

        private void CoursesForm_Load(object sender, EventArgs e)
        {
            cmbStatus.Items.Add("Not Started");
            cmbStatus.Items.Add("In Progress");
            cmbStatus.Items.Add("Completed");
            cmbStatus.Items.Add("Paused");
            LoadCourses();
        }
        private void LoadCourses()
        {
            dgvCourses.DataSource = repository.GetCourses();
        }
        private void ClearFields()
        {
            txtCourseName.Clear();
            txtDescription.Clear();
            dtpStartDate.Value = DateTime.Now;
            cmbStatus.SelectedIndex = -1;
        }
        private void dgvCourses_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0)
                return;

            // Select the entire row
            dgvCourses.ClearSelection();
            dgvCourses.Rows[e.RowIndex].Selected = true;

            DataGridViewRow row = dgvCourses.Rows[e.RowIndex];

            // Save the selected CourseID
            selectedCourseID = Convert.ToInt32(row.Cells["CourseID"].Value);

            // Fill the controls
            txtCourseName.Text =
                row.Cells["CourseName"].Value?.ToString() ?? "";

            txtDescription.Text =
                row.Cells["Description"].Value?.ToString() ?? "";

            cmbStatus.Text =
                row.Cells["Status"].Value?.ToString() ?? "";

            // Start Date
            if (row.Cells["StartDate"].Value != DBNull.Value &&
                row.Cells["StartDate"].Value != null)
            {
                chkStartDate.Checked = true;

                dtpStartDate.Value =
                    Convert.ToDateTime(row.Cells["StartDate"].Value);
            }
            else
            {
                chkStartDate.Checked = false;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCourseName.Text))
            {
                MessageBox.Show("Course name is required.");
                return;
            }

            Course course = new Course
            {
                CourseName = txtCourseName.Text,
                Description = string.IsNullOrWhiteSpace(txtDescription.Text)
                    ? null
                    : txtDescription.Text,

                StartDate = chkStartDate.Checked
                    ? dtpStartDate.Value
                    : null,
                Status = cmbStatus.Text
            };

            repository.AddCourse(course);

            MessageBox.Show("Course added successfully!");

            LoadCourses();
            ClearFields();
        }

        private void dtpStartDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void chkStartDate_CheckedChanged(object sender, EventArgs e)
        {
            dtpStartDate.Enabled = chkStartDate.Checked;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (selectedCourseID == 0)
            {
                MessageBox.Show("Please select a course first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this course?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            repository.DeleteCourse(selectedCourseID);

            MessageBox.Show("Course deleted successfully!");

            LoadCourses();
            ClearFields();

            selectedCourseID = 0;

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCourseID == 0)
            {
                MessageBox.Show("Please select a course first.");
                return;
            }

            Course course = new Course
            {
                CourseID = selectedCourseID,
                CourseName = txtCourseName.Text,
                Description = string.IsNullOrWhiteSpace(txtDescription.Text)
                    ? null
                    : txtDescription.Text,

                StartDate = chkStartDate.Checked
                    ? dtpStartDate.Value
                    : null,

                Status = cmbStatus.Text
            };

            repository.UpdateCourse(course);

            MessageBox.Show("Course updated successfully!");

            LoadCourses();
            ClearFields();

            selectedCourseID = 0;
        }

        private void dgvCourses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnLessons_Click(object sender, EventArgs e)
        {
            if (selectedCourseID == 0)
            {
                MessageBox.Show("Please select a course first.");
                return;
            }

            LessonsForm form = new LessonsForm(mainForm, selectedCourseID);

            mainForm.OpenForm(form);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {

        }

        private void dgvCourses_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        //private void dgvCourses_SelectionChanged(object sender, DataGridViewCellEventArgs e)
        //{

        //    if (dgvCourses.CurrentRow == null)
        //        return;

        //    DataGridViewRow row = dgvCourses.CurrentRow;

        //    selectedCourseID = Convert.ToInt32(
        //        row.Cells["CourseID"].Value);

        //    txtCourseName.Text =
        //        row.Cells["CourseName"].Value?.ToString() ?? "";

        //    txtDescription.Text =
        //        row.Cells["Description"].Value?.ToString() ?? "";

        //    cmbStatus.Text =
        //        row.Cells["Status"].Value?.ToString() ?? "";

        //    if (row.Cells["StartDate"].Value != DBNull.Value &&
        //        row.Cells["StartDate"].Value != null)
        //    {
        //        chkStartDate.Checked = true;
        //        dtpStartDate.Value =
        //            Convert.ToDateTime(row.Cells["StartDate"].Value);
        //    }
        //    else
        //    {
        //        chkStartDate.Checked = false;
        //    }
        //}
    }
}
