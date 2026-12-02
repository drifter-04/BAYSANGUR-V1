using Baysangur.Data;
using Microsoft.Data.SqlClient;
using Baysangur.Models;

namespace BAYSANGUR_V1._0
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TestDeleteCourse();
        }
        private void TestCourses()
        {
            CourseRepository repository = new CourseRepository();

            // 1. Create a test course
            Course course = new Course
            {
                CourseName = "ADO.NET",
                Description = "Learning ADO.NET",
                StartDate = DateTime.Now,
                Status = "In Progress"
            };

            // 2. Add it to the database
            repository.AddCourse(course);

            // 3. Get all courses
            List<Course> courses = repository.GetCourses();

            // 4. Display them
            foreach (Course c in courses)
            {
                MessageBox.Show(
                    $"ID: {c.CourseID}\n" +
                    $"Name: {c.CourseName}\n" +
                    $"Description: {c.Description}\n" +
                    $"Status: {c.Status}"
                );
            }
        }
        private void TestUpdateCourse()
        {
            CourseRepository repository = new CourseRepository();

            Course course = new Course
            {
                CourseID = 1, // ID of the ADO.NET course we created
                CourseName = "ADO.NET Updated",
                Description = "Learning ADO.NET with C#",
                StartDate = DateTime.Now,
                Status = "Completed"
            };

            repository.UpdateCourse(course);

            MessageBox.Show("Course updated successfully!");
        }
        private void TestDeleteCourse()
        {
            CourseRepository repository = new CourseRepository();

            repository.DeleteCourse(1);

            MessageBox.Show("Course deleted successfully!");
        }

        private void dgvCourses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvCourses.Rows[e.RowIndex];

            txtCourseName.Text = row.Cells["CourseName"].Value?.ToString();
            txtDescription.Text = row.Cells["Description"].Value?.ToString();

            if (row.Cells["StartDate"].Value != DBNull.Value &&
                row.Cells["StartDate"].Value != null)
            {
                dtpStartDate.Value = Convert.ToDateTime(
                    row.Cells["StartDate"].Value);
            }

            cmbStatus.Text = row.Cells["Status"].Value?.ToString();
        }
    }
}
