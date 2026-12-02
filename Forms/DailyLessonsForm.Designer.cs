
using Baysangur.Models;

namespace BAYSANGUR_V1._0.Forms
{
    partial class DailyLessonsForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Label lblSubtitle;

        private Panel pnlLessons;

        private Label lblTitle;
        private DataGridView dgvLessons;

        private Button btnCreateTasks;
        private Button btnBack;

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
            lblHeaderTitle = new Label();
            lblSubtitle = new Label();

            pnlLessons = new Panel();
            lblTitle = new Label();
            dgvLessons = new DataGridView();

            btnCreateTasks = new Button();
            btnBack = new Button();

            pnlHeader.SuspendLayout();
            pnlLessons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLessons).BeginInit();
            SuspendLayout();

            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(9, 9, 10);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1100, 95);
            pnlHeader.TabIndex = 0;

            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(242, 242, 243);
            lblHeaderTitle.Location = new Point(30, 5);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(253, 50);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Daily Lessons";

            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(176, 176, 180);
            lblSubtitle.Location = new Point(33, 58);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(305, 23);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Select lessons from your active courses";

            // 
            // pnlLessons
            // 
            pnlLessons.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            pnlLessons.BackColor = Color.FromArgb(24, 24, 26);
            pnlLessons.Controls.Add(lblTitle);
            pnlLessons.Controls.Add(dgvLessons);
            pnlLessons.Location = new Point(25, 115);
            pnlLessons.Name = "pnlLessons";
            pnlLessons.Size = new Size(1050, 500);
            pnlLessons.TabIndex = 1;

            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(242, 242, 243);
            lblTitle.Location = new Point(25, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(199, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Today's Lessons";
            lblTitle.Click += label1_Click;

            // 
            // dgvLessons
            // 
            dgvLessons.AllowUserToAddRows = false;
            dgvLessons.AllowUserToDeleteRows = false;
            dgvLessons.AllowUserToResizeRows = false;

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

            dgvLessons.EnableHeadersVisualStyles = false;

            dgvLessons.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            dgvLessons.ColumnHeadersHeight = 42;

            dgvLessons.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Header styling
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

            dgvLessons.RowHeadersVisible = false;
            dgvLessons.RowHeadersWidth = 51;

            dgvLessons.RowTemplate.Height = 38;

            dgvLessons.MultiSelect = false;

            dgvLessons.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;


            dgvLessons.ReadOnly = false;

            dgvLessons.Location = new Point(25, 60);
            dgvLessons.Name = "dgvLessons";
            dgvLessons.Size = new Size(1000, 400);
            dgvLessons.TabIndex = 10;

            // 
            // btnCreateTasks
            // 
            btnCreateTasks.Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Right;

            btnCreateTasks.BackColor =
                Color.FromArgb(91, 124, 250);

            btnCreateTasks.FlatAppearance.BorderColor =
                Color.FromArgb(91, 124, 250);

            btnCreateTasks.FlatAppearance.BorderSize = 1;

            btnCreateTasks.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(70, 94, 200);

            btnCreateTasks.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(109, 139, 255);

            btnCreateTasks.FlatStyle =
                FlatStyle.Flat;

            btnCreateTasks.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            btnCreateTasks.ForeColor =
                Color.White;

            btnCreateTasks.Location =
                new Point(735, 635);

            btnCreateTasks.Name =
                "btnCreateTasks";

            btnCreateTasks.Size =
                new Size(180, 40);

            btnCreateTasks.TabIndex = 2;

            btnCreateTasks.Text =
                "Create Tasks";

            btnCreateTasks.UseVisualStyleBackColor =
                false;

            btnCreateTasks.Cursor =
                Cursors.Hand;

            btnCreateTasks.Click +=
                btnCreateTasks_Click;

            // 
            // btnBack
            // 
            btnBack.Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Right;

            btnBack.BackColor =
                Color.FromArgb(35, 35, 37);

            btnBack.FlatAppearance.BorderColor =
                Color.FromArgb(53, 53, 55);

            btnBack.FlatAppearance.BorderSize = 1;

            btnBack.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(28, 28, 30);

            btnBack.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(45, 45, 48);

            btnBack.FlatStyle =
                FlatStyle.Flat;

            btnBack.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            btnBack.ForeColor =
                Color.FromArgb(242, 242, 243);

            btnBack.Location =
                new Point(925, 635);

            btnBack.Name =
                "btnBack";

            btnBack.Size =
                new Size(150, 40);

            btnBack.TabIndex = 3;

            btnBack.Text =
                "Back";

            btnBack.UseVisualStyleBackColor =
                false;

            btnBack.Cursor =
                Cursors.Hand;

            btnBack.Click +=
                btnCancel_Click;

            // 
            // DailyLessonsForm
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
            Controls.Add(pnlLessons);
            Controls.Add(btnCreateTasks);
            Controls.Add(btnBack);

            MinimumSize =
                new Size(900, 600);

            Name =
                "DailyLessonsForm";

            StartPosition =
                FormStartPosition.CenterScreen;

            Text =
                "BAYSANGUR - Daily Lessons";

            Load +=
                DailyLessonsForm_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();

            pnlLessons.ResumeLayout(false);
            pnlLessons.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)dgvLessons).EndInit();

            ResumeLayout(false);
        }
    }
}
