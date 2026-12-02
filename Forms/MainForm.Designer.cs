
namespace BAYSANGUR_V1._0.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlSidebar;
        private Panel pnlContent;

        private Button btnDashboard;
        private Button btnCourses;
        private Button btnTasks;
        private Button btnStudy;
        private Button btnNotes;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            pnlSidebar = new Panel();
            pictureBox1 = new PictureBox();
            btnDashboard = new Button();
            btnCourses = new Button();
            btnTasks = new Button();
            btnStudy = new Button();
            btnNotes = new Button();
            pnlContent = new Panel();
            pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(9, 9, 10);
            pnlSidebar.Controls.Add(pictureBox1);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(btnCourses);
            pnlSidebar.Controls.Add(btnTasks);
            pnlSidebar.Controls.Add(btnStudy);
            pnlSidebar.Controls.Add(btnNotes);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(250, 750);
            pnlSidebar.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(13, 11);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(222, 77);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnDashboard.BackColor = Color.FromArgb(41, 41, 43);
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 41, 43);
            btnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 35, 37);
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.FromArgb(242, 242, 243);
            btnDashboard.Location = new Point(16, 112);
            btnDashboard.Margin = new Padding(0);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(12, 0, 8, 0);
            btnDashboard.Size = new Size(218, 38);
            btnDashboard.TabIndex = 2;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnCourses
            // 
            btnCourses.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnCourses.BackColor = Color.FromArgb(9, 9, 10);
            btnCourses.Cursor = Cursors.Hand;
            btnCourses.FlatAppearance.BorderSize = 0;
            btnCourses.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 41, 43);
            btnCourses.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 35, 37);
            btnCourses.FlatStyle = FlatStyle.Flat;
            btnCourses.Font = new Font("Segoe UI", 10F);
            btnCourses.ForeColor = Color.FromArgb(176, 176, 180);
            btnCourses.Location = new Point(16, 158);
            btnCourses.Margin = new Padding(0);
            btnCourses.Name = "btnCourses";
            btnCourses.Padding = new Padding(12, 0, 8, 0);
            btnCourses.Size = new Size(218, 38);
            btnCourses.TabIndex = 3;
            btnCourses.Text = "Courses";
            btnCourses.TextAlign = ContentAlignment.MiddleLeft;
            btnCourses.UseVisualStyleBackColor = false;
            // 
            // btnTasks
            // 
            btnTasks.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnTasks.BackColor = Color.FromArgb(9, 9, 10);
            btnTasks.Cursor = Cursors.Hand;
            btnTasks.FlatAppearance.BorderSize = 0;
            btnTasks.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 41, 43);
            btnTasks.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 35, 37);
            btnTasks.FlatStyle = FlatStyle.Flat;
            btnTasks.Font = new Font("Segoe UI", 10F);
            btnTasks.ForeColor = Color.FromArgb(176, 176, 180);
            btnTasks.Location = new Point(16, 204);
            btnTasks.Margin = new Padding(0);
            btnTasks.Name = "btnTasks";
            btnTasks.Padding = new Padding(12, 0, 8, 0);
            btnTasks.Size = new Size(218, 38);
            btnTasks.TabIndex = 4;
            btnTasks.Text = "Tasks";
            btnTasks.TextAlign = ContentAlignment.MiddleLeft;
            btnTasks.UseVisualStyleBackColor = false;
            btnTasks.Click += btnTasks_Click;
            // 
            // btnStudy
            // 
            btnStudy.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnStudy.BackColor = Color.FromArgb(9, 9, 10);
            btnStudy.Cursor = Cursors.Hand;
            btnStudy.FlatAppearance.BorderSize = 0;
            btnStudy.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 41, 43);
            btnStudy.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 35, 37);
            btnStudy.FlatStyle = FlatStyle.Flat;
            btnStudy.Font = new Font("Segoe UI", 10F);
            btnStudy.ForeColor = Color.FromArgb(176, 176, 180);
            btnStudy.Location = new Point(16, 250);
            btnStudy.Margin = new Padding(0);
            btnStudy.Name = "btnStudy";
            btnStudy.Padding = new Padding(12, 0, 8, 0);
            btnStudy.Size = new Size(218, 38);
            btnStudy.TabIndex = 5;
            btnStudy.Text = "Study Sessions";
            btnStudy.TextAlign = ContentAlignment.MiddleLeft;
            btnStudy.UseVisualStyleBackColor = false;
            btnStudy.Click += btnStudy_Click;
            // 
            // btnNotes
            // 
            btnNotes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnNotes.BackColor = Color.FromArgb(9, 9, 10);
            btnNotes.Cursor = Cursors.Hand;
            btnNotes.FlatAppearance.BorderSize = 0;
            btnNotes.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 41, 43);
            btnNotes.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 35, 37);
            btnNotes.FlatStyle = FlatStyle.Flat;
            btnNotes.Font = new Font("Segoe UI", 10F);
            btnNotes.ForeColor = Color.FromArgb(176, 176, 180);
            btnNotes.Location = new Point(16, 296);
            btnNotes.Margin = new Padding(0);
            btnNotes.Name = "btnNotes";
            btnNotes.Padding = new Padding(12, 0, 8, 0);
            btnNotes.Size = new Size(218, 38);
            btnNotes.TabIndex = 6;
            btnNotes.Text = "Notes";
            btnNotes.TextAlign = ContentAlignment.MiddleLeft;
            btnNotes.UseVisualStyleBackColor = false;
            btnNotes.Click += btnNotes_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(18, 18, 19);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(250, 0);
            pnlContent.Margin = new Padding(0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1094, 750);
            pnlContent.TabIndex = 0;
            pnlContent.Paint += pnlContent_Paint;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 19);
            ClientSize = new Size(1344, 750);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(1000, 650);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BAYSANGUR";
            pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }
        private PictureBox pictureBox1;
    }
}

