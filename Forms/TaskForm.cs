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
using TaskModel = BAYSANGUR_V1._0.Model.Task;
using BAYSANGUR_V1._0.Model;

namespace BAYSANGUR_V1._0.Forms
{
    public partial class TaskForm : Form
    {
        private TaskRepository taskRepository = new TaskRepository();
        private int selectedTaskID = -1;
        private MainForm mainForm;
        public TaskForm(MainForm mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
            cmbPriority.Items.Add("Low");
            cmbPriority.Items.Add("Medium");
            cmbPriority.Items.Add("High");

            cmbPriority.SelectedIndex = 1;
            LoadTasks();

        }
        private void LoadTasks()
        {
            dgvTasks.DataSource = taskRepository.GetTasks();

            dgvTasks.Columns["TaskID"].Visible = false;

            dgvTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTasks.MultiSelect = false;
            dgvTasks.ReadOnly = false;
            dgvTasks.AllowUserToAddRows = false;

            dgvTasks.Columns["Title"].ReadOnly = true;
            dgvTasks.Columns["Description"].ReadOnly = true;
            dgvTasks.Columns["DueDate"].ReadOnly = true;
            dgvTasks.Columns["Priority"].ReadOnly = true;
            dgvTasks.Columns["IsCompleted"].ReadOnly = false;
        }

        private void TaskForm_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a task title.");
                txtTitle.Focus();
                return;
            }
            if (cmbPriority.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a priority.");
                cmbPriority.Focus();
                return;
            }
            TaskModel task = new TaskModel
            {
                Title = txtTitle.Text,
                Description = txtDescription.Text,
                DueDate = dtpDueDate.Value,
                Priority = cmbPriority.SelectedIndex + 1,
                IsCompleted = chkCompleted.Checked
            };

            taskRepository.AddTask(task);

            LoadTasks();
        }
        private void dgvTasks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvTasks.Rows[e.RowIndex];
            selectedTaskID = Convert.ToInt32(row.Cells["TaskID"].Value);

            txtTitle.Text = row.Cells["Title"].Value?.ToString();
            txtDescription.Text = row.Cells["Description"].Value?.ToString();

            if (row.Cells["DueDate"].Value != DBNull.Value &&
                row.Cells["DueDate"].Value != null)
            {
                dtpDueDate.Value = Convert.ToDateTime(row.Cells["DueDate"].Value);
            }

            int priority = Convert.ToInt32(row.Cells["Priority"].Value);
            cmbPriority.SelectedIndex = priority - 1;

            chkCompleted.Checked = Convert.ToBoolean(row.Cells["IsCompleted"].Value);
        }

        private void dgvTasks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedTaskID == -1)
            {
                MessageBox.Show("Please select a task first.");
                return;
            }
            if (cmbPriority.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a priority.");
                cmbPriority.Focus();
                return;
            }
            TaskModel task = new TaskModel
            {
                TaskID = selectedTaskID,
                Title = txtTitle.Text,
                Description = txtDescription.Text,
                DueDate = dtpDueDate.Value,
                Priority = cmbPriority.SelectedIndex + 1,
                IsCompleted = chkCompleted.Checked
            };

            taskRepository.UpdateTask(task);

            LoadTasks();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedTaskID == -1)
            {
                MessageBox.Show("Please select a task first.");
                return;
            }

            taskRepository.DeleteTask(selectedTaskID);

            LoadTasks();

            selectedTaskID = -1;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTitle.Clear();
            txtDescription.Clear();

            dtpDueDate.Value = DateTime.Now;

            cmbPriority.SelectedIndex = 1;

            chkCompleted.Checked = false;

            selectedTaskID = -1;

            dgvTasks.ClearSelection();
        }

        private void dgvTasks_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvTasks.Columns[e.ColumnIndex].Name != "IsCompleted")
                return;

            DataGridViewRow row = dgvTasks.Rows[e.RowIndex];

            TaskModel task = new TaskModel
            {
                TaskID = Convert.ToInt32(row.Cells["TaskID"].Value),

                Title = row.Cells["Title"].Value?.ToString(),

                Description = row.Cells["Description"].Value == DBNull.Value
                    ? null
                    : row.Cells["Description"].Value?.ToString(),

                DueDate = row.Cells["DueDate"].Value == DBNull.Value
                    ? null
                    : Convert.ToDateTime(row.Cells["DueDate"].Value),

                Priority = Convert.ToInt32(row.Cells["Priority"].Value),

                IsCompleted = Convert.ToBoolean(row.Cells["IsCompleted"].Value)
            };

            taskRepository.UpdateTask(task);
        }

        private void dgvTasks_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvTasks.IsCurrentCellDirty)
            {
                dgvTasks.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void lblPriority_Click(object sender, EventArgs e)
        {

        }

        private void cmbPriority_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnDailyLessons_Click(object sender, EventArgs e)
        {
            DailyLessonsForm form = new DailyLessonsForm(mainForm);

            mainForm.OpenForm(form);
           
        }
    }
}
