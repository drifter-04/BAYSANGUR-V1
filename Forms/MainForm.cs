using BAYSANGUR_V1_0.Forms;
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
  
    public partial class MainForm : Form
    {
        private StudySessionForm activeStudySession = null;
        public MainForm()
        {
            InitializeComponent();
            btnCourses.Click += btnCourses_Click;
            btnDashboard.Click += btnDashboard_Click;
            OpenForm(new DashboardForm(this));
        }
        public void OpenForm(Form form)
        {
            pnlContent.Controls.Clear();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(form);

            form.Show();
        }
        private void btnCourses_Click(object sender, EventArgs e)
        {
            OpenForm(new CoursesForm(this));
        }

        private void btnTasks_Click(object sender, EventArgs e)
        {

            OpenForm(new TaskForm(this));
        }
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();
            OpenForm(new DashboardForm(this));
        }

        private void btnStudy_Click(object sender, EventArgs e)
        {
            // ONLY create a new Study Session if one doesn't already exist
            if (activeStudySession == null || activeStudySession.IsDisposed)
            {
                activeStudySession = new StudySessionForm(this);
            }

            // Load the existing, ticking session back into the panel
            OpenForm(activeStudySession);
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnNotes_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();
            OpenForm(new NotesForm(this));
        }
    }
}
