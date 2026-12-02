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
using TaskModel = BAYSANGUR_V1._0.Model.Task;
namespace BAYSANGUR_V1._0.Forms
{
    public partial class DailyLessonsForm : Form
    {
        private LessonRepository lessonRepository = new LessonRepository();
        private TaskRepository taskRepository = new TaskRepository();
        private MainForm mainForm;
        public DailyLessonsForm(MainForm mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
            SetupGrid();
            LoadLessons();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void DailyLessonsForm_Load(object sender, EventArgs e)
        {

        }
        private void SetupGrid()
        {
            dgvLessons.Columns.Clear();
            dgvLessons.AutoGenerateColumns = false;

            DataGridViewCheckBoxColumn selectColumn = new DataGridViewCheckBoxColumn();
            selectColumn.Name = "Select";
            selectColumn.HeaderText = "Select";

            DataGridViewTextBoxColumn courseColumn = new DataGridViewTextBoxColumn();
            courseColumn.Name = "CourseName";
            courseColumn.HeaderText = "Course";

            DataGridViewTextBoxColumn lessonColumn = new DataGridViewTextBoxColumn();
            lessonColumn.Name = "LessonName";
            lessonColumn.HeaderText = "Lesson";

            DataGridViewTextBoxColumn durationColumn = new DataGridViewTextBoxColumn();
            durationColumn.Name = "DurationMinutes";
            durationColumn.HeaderText = "Duration";

            DataGridViewTextBoxColumn lessonIDColumn = new DataGridViewTextBoxColumn();
            lessonIDColumn.Name = "LessonID";
            lessonIDColumn.HeaderText = "Lesson ID";
            lessonIDColumn.Visible = false;

            DataGridViewTextBoxColumn courseIDColumn = new DataGridViewTextBoxColumn();
            courseIDColumn.Name = "CourseID";
            courseIDColumn.HeaderText = "Course ID";
            courseIDColumn.Visible = false;

            dgvLessons.Columns.Add(selectColumn);
            dgvLessons.Columns.Add(courseColumn);
            dgvLessons.Columns.Add(lessonColumn);
            dgvLessons.Columns.Add(durationColumn);
            dgvLessons.Columns.Add(lessonIDColumn);
            dgvLessons.Columns.Add(courseIDColumn);
            dgvLessons.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLessons.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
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
                    lesson.LessonID,
                    lesson.CourseID
                );
            }
        }

        private void btnCreateTasks_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvLessons.Rows)
            {
                bool selected = Convert.ToBoolean(row.Cells["Select"].Value);

                if (!selected)
                    continue;

                int lessonID = Convert.ToInt32(row.Cells["LessonID"].Value);
                int courseID = Convert.ToInt32(row.Cells["CourseID"].Value);
                string lessonName = row.Cells["LessonName"].Value.ToString();

                if (taskRepository.TaskExistsForLessonAndDate(lessonID, DateTime.Today))
                {
                    continue;
                }
                TaskModel task = new TaskModel
                {
                    CourseID = courseID,
                    LessonID = lessonID,
                    Title = "Study: " + lessonName,
                    Description = null,
                    DueDate = DateTime.Today,
                    Priority = 2,
                    IsCompleted = false
                };

                taskRepository.AddTask(task);
            }

            MessageBox.Show("Tasks created successfully.");
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            TaskForm form= new TaskForm(mainForm);
            mainForm.OpenForm(form);
        }
    }
}
