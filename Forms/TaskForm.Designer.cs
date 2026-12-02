
namespace BAYSANGUR_V1._0.Forms
{
    partial class TaskForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Label lblSubtitle;

        private Panel pnlEditor;

        private Label lblTitle;
        private TextBox txtTitle;

        private Label lblDescription;
        private TextBox txtDescription;

        private Label lblDueDate;
        private DateTimePicker dtpDueDate;

        private Label lblPriority;
        private ComboBox cmbPriority;

        private CheckBox chkCompleted;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnDailyLessons;

        private Label lblTasks;
        private DataGridView dgvTasks;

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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();

            pnlHeader = new Panel();
            lblHeaderTitle = new Label();
            lblSubtitle = new Label();

            pnlEditor = new Panel();

            lblTitle = new Label();
            txtTitle = new TextBox();

            lblDescription = new Label();
            txtDescription = new TextBox();

            lblDueDate = new Label();
            dtpDueDate = new DateTimePicker();

            lblPriority = new Label();
            cmbPriority = new ComboBox();

            chkCompleted = new CheckBox();

            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnDailyLessons = new Button();

            lblTasks = new Label();
            dgvTasks = new DataGridView();

            pnlHeader.SuspendLayout();
            pnlEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTasks).BeginInit();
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
            lblHeaderTitle.Location = new Point(30, 4);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(114, 50);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Tasks";

            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(176, 176, 180);
            lblSubtitle.Location = new Point(33, 60);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(343, 23);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Manage your tasks and daily study activities";

            // 
            // pnlEditor
            // 
            pnlEditor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEditor.BackColor = Color.FromArgb(24, 24, 26);
            pnlEditor.Controls.Add(lblTitle);
            pnlEditor.Controls.Add(txtTitle);
            pnlEditor.Controls.Add(lblDescription);
            pnlEditor.Controls.Add(txtDescription);
            pnlEditor.Controls.Add(lblDueDate);
            pnlEditor.Controls.Add(dtpDueDate);
            pnlEditor.Controls.Add(lblPriority);
            pnlEditor.Controls.Add(cmbPriority);
            pnlEditor.Controls.Add(chkCompleted);
            pnlEditor.Controls.Add(btnAdd);
            pnlEditor.Controls.Add(btnUpdate);
            pnlEditor.Controls.Add(btnDelete);
            pnlEditor.Controls.Add(btnClear);
            pnlEditor.Controls.Add(btnDailyLessons);
            pnlEditor.Location = new Point(25, 115);
            pnlEditor.Name = "pnlEditor";
            pnlEditor.Size = new Size(1050, 220);
            pnlEditor.TabIndex = 1;

            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(242, 242, 243);
            lblTitle.Location = new Point(25, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(46, 23);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Title";

            // 
            // txtTitle
            // 
            txtTitle.BackColor = Color.FromArgb(28, 28, 29);
            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.Font = new Font("Segoe UI", 11F);
            txtTitle.ForeColor = Color.FromArgb(242, 242, 243);
            txtTitle.Location = new Point(25, 50);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(300, 32);
            txtTitle.TabIndex = 1;

            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDescription.ForeColor = Color.FromArgb(242, 242, 243);
            lblDescription.Location = new Point(345, 25);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(102, 23);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Description";

            // 
            // txtDescription
            // 
            txtDescription.BackColor = Color.FromArgb(28, 28, 29);
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Font = new Font("Segoe UI", 10F);
            txtDescription.ForeColor = Color.FromArgb(242, 242, 243);
            txtDescription.Location = new Point(345, 50);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(350, 65);
            txtDescription.TabIndex = 3;

            // 
            // lblDueDate
            // 
            lblDueDate.AutoSize = true;
            lblDueDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDueDate.ForeColor = Color.FromArgb(242, 242, 243);
            lblDueDate.Location = new Point(725, 25);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(85, 23);
            lblDueDate.TabIndex = 4;
            lblDueDate.Text = "Due Date";

            // 
            // dtpDueDate
            // 
            dtpDueDate.CalendarForeColor = Color.FromArgb(242, 242, 243);
            dtpDueDate.CalendarMonthBackground = Color.FromArgb(24, 24, 26);
            dtpDueDate.CalendarTitleBackColor = Color.FromArgb(91, 124, 250);
            dtpDueDate.CalendarTitleForeColor = Color.White;
            dtpDueDate.Font = new Font("Segoe UI", 9F);
            dtpDueDate.Location = new Point(725, 50);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(280, 27);
            dtpDueDate.TabIndex = 5;

            // 
            // lblPriority
            // 
            lblPriority.AutoSize = true;
            lblPriority.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPriority.ForeColor = Color.FromArgb(242, 242, 243);
            lblPriority.Location = new Point(25, 105);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new Size(70, 23);
            lblPriority.TabIndex = 6;
            lblPriority.Text = "Priority";

            // 
            // cmbPriority
            // 
            cmbPriority.BackColor = Color.FromArgb(28, 28, 29);
            cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPriority.FlatStyle = FlatStyle.Flat;
            cmbPriority.Font = new Font("Segoe UI", 10F);
            cmbPriority.ForeColor = Color.FromArgb(242, 242, 243);
            cmbPriority.Items.AddRange(new object[] { "Low", "Medium", "High" });
            cmbPriority.Location = new Point(25, 130);
            cmbPriority.Name = "cmbPriority";
            cmbPriority.Size = new Size(180, 31);
            cmbPriority.TabIndex = 7;
            cmbPriority.SelectedIndexChanged += cmbPriority_SelectedIndexChanged;

            // 
            // chkCompleted
            // 
            chkCompleted.AutoSize = true;
            chkCompleted.Cursor = Cursors.Hand;
            chkCompleted.Font = new Font("Segoe UI", 10F);
            chkCompleted.ForeColor = Color.FromArgb(176, 176, 180);
            chkCompleted.Location = new Point(225, 134);
            chkCompleted.Name = "chkCompleted";
            chkCompleted.Size = new Size(116, 27);
            chkCompleted.TabIndex = 8;
            chkCompleted.Text = "Completed";
            chkCompleted.UseVisualStyleBackColor = false;

            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(91, 124, 250);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatAppearance.MouseDownBackColor = Color.FromArgb(70, 94, 200);
            btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 139, 255);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(345, 135);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 38);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;

            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(76, 175, 120);
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 135, 90);
            btnUpdate.FlatAppearance.MouseOverBackColor = Color.FromArgb(91, 190, 137);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(465, 135);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(110, 38);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;

            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(224, 90, 90);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatAppearance.MouseDownBackColor = Color.FromArgb(175, 65, 65);
            btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 108, 108);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(585, 135);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 38);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;

            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(35, 35, 37);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(53, 53, 55);
            btnClear.FlatAppearance.BorderSize = 1;
            btnClear.FlatAppearance.MouseDownBackColor = Color.FromArgb(25, 25, 27);
            btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 45, 48);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClear.ForeColor = Color.FromArgb(242, 242, 243);
            btnClear.Location = new Point(705, 135);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(110, 38);
            btnClear.TabIndex = 12;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;

            // 
            // btnDailyLessons
            // 
            btnDailyLessons.BackColor = Color.FromArgb(41, 41, 43);
            btnDailyLessons.Cursor = Cursors.Hand;
            btnDailyLessons.FlatAppearance.BorderColor = Color.FromArgb(53, 53, 55);
            btnDailyLessons.FlatAppearance.BorderSize = 1;
            btnDailyLessons.FlatAppearance.MouseDownBackColor = Color.FromArgb(31, 31, 33);
            btnDailyLessons.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 53, 56);
            btnDailyLessons.FlatStyle = FlatStyle.Flat;
            btnDailyLessons.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDailyLessons.ForeColor = Color.FromArgb(242, 242, 243);
            btnDailyLessons.Location = new Point(825, 135);
            btnDailyLessons.Name = "btnDailyLessons";
            btnDailyLessons.Size = new Size(180, 38);
            btnDailyLessons.TabIndex = 13;
            btnDailyLessons.Text = "Daily Lessons";
            btnDailyLessons.UseVisualStyleBackColor = false;
            btnDailyLessons.Click += btnDailyLessons_Click;

            // 
            // lblTasks
            // 
            lblTasks.AutoSize = true;
            lblTasks.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTasks.ForeColor = Color.FromArgb(242, 242, 243);
            lblTasks.Location = new Point(25, 355);
            lblTasks.Name = "lblTasks";
            lblTasks.Size = new Size(137, 35);
            lblTasks.TabIndex = 2;
            lblTasks.Text = "Your Tasks";

            // 
            // dgvTasks
            // 
            dgvTasks.AllowUserToAddRows = false;
            dgvTasks.AllowUserToDeleteRows = false;
            dgvTasks.AllowUserToResizeRows = false;
            dgvTasks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            dgvTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvTasks.BackgroundColor = Color.FromArgb(24, 24, 26);
            dgvTasks.BorderStyle = BorderStyle.None;

            dgvTasks.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTasks.GridColor = Color.FromArgb(41, 41, 43);

            dgvTasks.EnableHeadersVisualStyles = false;
            dgvTasks.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvTasks.ColumnHeadersHeight = 42;
            dgvTasks.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // HEADER
            dgvTasks.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(24, 24, 26);

            dgvTasks.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(242, 242, 243);

            dgvTasks.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            dgvTasks.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvTasks.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(24, 24, 26);

            dgvTasks.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.FromArgb(242, 242, 243);

            // NORMAL CELLS
            dgvTasks.DefaultCellStyle.BackColor =
                Color.FromArgb(18, 18, 19);

            dgvTasks.DefaultCellStyle.ForeColor =
                Color.FromArgb(242, 242, 243);

            dgvTasks.DefaultCellStyle.Font =
                new Font("Segoe UI", 9F);

            dgvTasks.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(41, 41, 43);

            dgvTasks.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(242, 242, 243);

            dgvTasks.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            // ALTERNATING ROWS
            dgvTasks.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(28, 28, 29);

            dgvTasks.AlternatingRowsDefaultCellStyle.ForeColor =
                Color.FromArgb(242, 242, 243);

            dgvTasks.AlternatingRowsDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(41, 41, 43);

            dgvTasks.AlternatingRowsDefaultCellStyle.SelectionForeColor =
                Color.FromArgb(242, 242, 243);

            // ROW HEADERS
            dgvTasks.RowHeadersVisible = false;
            dgvTasks.RowHeadersWidth = 51;

            dgvTasks.RowTemplate.Height = 38;

            dgvTasks.MultiSelect = false;
            dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTasks.ReadOnly = true;

            dgvTasks.Location = new Point(25, 390);
            dgvTasks.Name = "dgvTasks";
            dgvTasks.Size = new Size(1050, 270);
            dgvTasks.TabIndex = 20;

            // EVENTS
            dgvTasks.CellClick += dgvTasks_CellClick;
            dgvTasks.CellContentClick += dgvTasks_CellContentClick;
            dgvTasks.CellValueChanged += dgvTasks_CellValueChanged;
            dgvTasks.CurrentCellDirtyStateChanged += dgvTasks_CurrentCellDirtyStateChanged;
            // 
            // TaskForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 19);
            ClientSize = new Size(1100, 720);
            Controls.Add(pnlHeader);
            Controls.Add(pnlEditor);
            Controls.Add(lblTasks);
            Controls.Add(dgvTasks);
            MinimumSize = new Size(900, 600);
            Name = "TaskForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BAYSANGUR - Tasks";
            Load += TaskForm_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlEditor.ResumeLayout(false);
            pnlEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTasks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
