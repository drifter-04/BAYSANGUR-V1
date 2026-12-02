
namespace BAYSANGUR_V1._0.Forms
{
    partial class StudySessionForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;

        private Panel pnlTimer;
        private Label lblTimer;

        private Button btnStart;
        private Button btnPauseResume;
        private Button btnStop;

        private Label lblLessons;
        private DataGridView dgvLessons;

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
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();

            pnlTimer = new Panel();
            lblTimer = new Label();

            btnStart = new Button();
            btnPauseResume = new Button();
            btnStop = new Button();

            lblLessons = new Label();
            dgvLessons = new DataGridView();

            pnlHeader.SuspendLayout();
            pnlTimer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLessons).BeginInit();
            SuspendLayout();

            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(9, 9, 10);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1100, 95);
            pnlHeader.TabIndex = 0;

            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(242, 242, 243);
            lblTitle.Location = new Point(30, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(260, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Study Session";

            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(176, 176, 180);
            lblSubtitle.Location = new Point(33, 60);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(324, 23);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Focus, study and track your learning time";

            // 
            // pnlTimer
            // 
            pnlTimer.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right;

            pnlTimer.BackColor =
                Color.FromArgb(24, 24, 26);

            pnlTimer.Controls.Add(lblTimer);

            pnlTimer.Location =
                new Point(25, 115);

            pnlTimer.Name =
                "pnlTimer";

            pnlTimer.Size =
                new Size(1050, 120);

            pnlTimer.TabIndex = 1;

            // 
            // lblTimer
            // 
            lblTimer.Dock =
                DockStyle.Fill;

            lblTimer.Font =
                new Font("Segoe UI", 32F, FontStyle.Bold);

            lblTimer.ForeColor =
                Color.FromArgb(242, 242, 243);

            lblTimer.Location =
                new Point(0, 0);

            lblTimer.Name =
                "lblTimer";

            lblTimer.Size =
                new Size(1050, 120);

            lblTimer.TabIndex = 0;

            lblTimer.Text =
                "00:00:00";

            lblTimer.TextAlign =
                ContentAlignment.MiddleCenter;

            lblTimer.Click +=
                lblTimer_Click;

            // 
            // btnStart
            // 
            btnStart.BackColor =
                Color.FromArgb(91, 124, 250);

            btnStart.FlatAppearance.BorderColor =
                Color.FromArgb(91, 124, 250);

            btnStart.FlatAppearance.BorderSize = 1;

            btnStart.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(109, 139, 255);

            btnStart.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(70, 94, 200);

            btnStart.FlatStyle =
                FlatStyle.Flat;

            btnStart.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            btnStart.ForeColor =
                Color.White;

            btnStart.Location =
                new Point(335, 250);

            btnStart.Name =
                "btnStart";

            btnStart.Size =
                new Size(130, 42);

            btnStart.TabIndex = 2;

            btnStart.Text =
                "Start";

            btnStart.UseVisualStyleBackColor =
                false;

            btnStart.Cursor =
                Cursors.Hand;

            btnStart.Click +=
                btnStart_Click;

            // 
            // btnPauseResume
            // 
            btnPauseResume.BackColor =
                Color.FromArgb(214, 166, 79);

            btnPauseResume.Enabled =
                false;

            btnPauseResume.FlatAppearance.BorderColor =
                Color.FromArgb(214, 166, 79);

            btnPauseResume.FlatAppearance.BorderSize = 1;

            btnPauseResume.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(226, 181, 94);

            btnPauseResume.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(174, 133, 61);

            btnPauseResume.FlatStyle =
                FlatStyle.Flat;

            btnPauseResume.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            btnPauseResume.ForeColor =
                Color.White;

            btnPauseResume.Location =
                new Point(485, 250);

            btnPauseResume.Name =
                "btnPauseResume";

            btnPauseResume.Size =
                new Size(130, 42);

            btnPauseResume.TabIndex = 3;

            btnPauseResume.Text =
                "Pause";

            btnPauseResume.UseVisualStyleBackColor =
                false;

            btnPauseResume.Cursor =
                Cursors.Hand;

            btnPauseResume.Click +=
                btnPauseResume_Click;

            // 
            // btnStop
            // 
            btnStop.BackColor =
                Color.FromArgb(224, 90, 90);

            btnStop.Enabled =
                false;

            btnStop.FlatAppearance.BorderColor =
                Color.FromArgb(224, 90, 90);

            btnStop.FlatAppearance.BorderSize = 1;

            btnStop.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(235, 108, 108);

            btnStop.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(175, 65, 65);

            btnStop.FlatStyle =
                FlatStyle.Flat;

            btnStop.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            btnStop.ForeColor =
                Color.White;

            btnStop.Location =
                new Point(635, 250);

            btnStop.Name =
                "btnStop";

            btnStop.Size =
                new Size(130, 42);

            btnStop.TabIndex = 4;

            btnStop.Text =
                "Stop";

            btnStop.UseVisualStyleBackColor =
                false;

            btnStop.Cursor =
                Cursors.Hand;

            btnStop.Click +=
                btnStop_Click;

            // 
            // lblLessons
            // 
            lblLessons.AutoSize = true;

            lblLessons.Font =
                new Font("Segoe UI", 15F, FontStyle.Bold);

            lblLessons.ForeColor =
                Color.FromArgb(242, 242, 243);

            lblLessons.Location =
                new Point(25, 315);

            lblLessons.Name =
                "lblLessons";

            lblLessons.Size =
                new Size(183, 35);

            lblLessons.TabIndex = 5;

            lblLessons.Text =
                "Select Lessons";

            // 
            // dgvLessons
            // 
            dgvLessons.AllowUserToAddRows =
                false;

            dgvLessons.AllowUserToDeleteRows =
                false;

            dgvLessons.AllowUserToResizeRows =
                false;

            dgvLessons.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dgvLessons.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvLessons.BackgroundColor =
                Color.FromArgb(18, 18, 19);

            dgvLessons.BorderStyle =
                BorderStyle.None;

            dgvLessons.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvLessons.GridColor =
                Color.FromArgb(41, 41, 43);

            dgvLessons.EnableHeadersVisualStyles =
                false;

            dgvLessons.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            dgvLessons.ColumnHeadersHeight =
                42;

            dgvLessons.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Header
            dgvLessons.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(24, 24, 26);

            dgvLessons.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(242, 242, 243);

            dgvLessons.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            dgvLessons.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvLessons.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(24, 24, 26);

            dgvLessons.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.FromArgb(242, 242, 243);

            // Normal rows
            dgvLessons.RowsDefaultCellStyle.BackColor =
                Color.FromArgb(18, 18, 19);

            dgvLessons.RowsDefaultCellStyle.ForeColor =
                Color.FromArgb(242, 242, 243);

            dgvLessons.RowsDefaultCellStyle.Font =
                new Font("Segoe UI", 9F);

            dgvLessons.RowsDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(41, 41, 43);

            dgvLessons.RowsDefaultCellStyle.SelectionForeColor =
                Color.FromArgb(242, 242, 243);

            // Alternating rows
            dgvLessons.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(28, 28, 29);

            dgvLessons.AlternatingRowsDefaultCellStyle.ForeColor =
                Color.FromArgb(242, 242, 243);

            dgvLessons.AlternatingRowsDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(41, 41, 43);

            dgvLessons.AlternatingRowsDefaultCellStyle.SelectionForeColor =
                Color.FromArgb(242, 242, 243);

            // Default cell style
            dgvLessons.DefaultCellStyle.BackColor =
                Color.FromArgb(18, 18, 19);

            dgvLessons.DefaultCellStyle.ForeColor =
                Color.FromArgb(242, 242, 243);

            dgvLessons.DefaultCellStyle.Font =
                new Font("Segoe UI", 9F);

            dgvLessons.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(41, 41, 43);

            dgvLessons.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(242, 242, 243);

            dgvLessons.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvLessons.DefaultCellStyle.WrapMode =
                DataGridViewTriState.False;

            // Row headers
            dgvLessons.RowHeadersVisible =
                false;

            dgvLessons.RowHeadersWidth =
                51;

            dgvLessons.RowTemplate.Height =
                38;

            dgvLessons.MultiSelect =
                false;

            dgvLessons.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvLessons.Location =
                new Point(25, 355);

            dgvLessons.Name =
                "dgvLessons";

            dgvLessons.Size =
                new Size(1050, 300);

            dgvLessons.TabIndex = 6;

            // 
            // StudySessionForm
            // 
            AutoScaleDimensions =
                new SizeF(8F, 20F);

            AutoScaleMode =
                AutoScaleMode.Font;

            BackColor =
                Color.FromArgb(18, 18, 19);

            ClientSize =
                new Size(1100, 720);

            Controls.Add(pnlHeader);
            Controls.Add(pnlTimer);
            Controls.Add(btnStart);
            Controls.Add(btnPauseResume);
            Controls.Add(btnStop);
            Controls.Add(lblLessons);
            Controls.Add(dgvLessons);

            MinimumSize =
                new Size(900, 600);

            Name =
                "StudySessionForm";

            StartPosition =
                FormStartPosition.CenterScreen;

            Text =
                "BAYSANGUR - Study Session";

            Load +=
                StudySessionForm_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();

            pnlTimer.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)dgvLessons).EndInit();

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
