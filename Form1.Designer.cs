namespace BAYSANGUR_V1._0
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCourseName = new Label();
            txtCourseName = new TextBox();
            txtDescription = new TextBox();
            lblDescription = new Label();
            txtStartDate = new TextBox();
            lblStartDate = new Label();
            dtpStartDate = new DateTimePicker();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            dgvCourses = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).BeginInit();
            SuspendLayout();
            // 
            // lblCourseName
            // 
            lblCourseName.AutoSize = true;
            lblCourseName.Location = new Point(277, 30);
            lblCourseName.Name = "lblCourseName";
            lblCourseName.Size = new Size(50, 20);
            lblCourseName.TabIndex = 0;
            lblCourseName.Text = "label1";
            // 
            // txtCourseName
            // 
            txtCourseName.Location = new Point(351, 30);
            txtCourseName.Name = "txtCourseName";
            txtCourseName.Size = new Size(125, 27);
            txtCourseName.TabIndex = 1;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(351, 82);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(125, 27);
            txtDescription.TabIndex = 3;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(277, 82);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(50, 20);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "label1";
            // 
            // txtStartDate
            // 
            txtStartDate.Location = new Point(351, 132);
            txtStartDate.Name = "txtStartDate";
            txtStartDate.Size = new Size(125, 27);
            txtStartDate.TabIndex = 5;
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Location = new Point(277, 132);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(50, 20);
            lblStartDate.TabIndex = 4;
            lblStartDate.Text = "label1";
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(259, 182);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(250, 27);
            dtpStartDate.TabIndex = 6;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(176, 239);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(50, 20);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "label1";
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(246, 231);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(151, 28);
            cmbStatus.TabIndex = 8;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(155, 306);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "button1";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(287, 306);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "button2";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(427, 306);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "button3";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(287, 364);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 12;
            btnClear.Text = "button1";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // dgvCourses
            // 
            dgvCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCourses.Location = new Point(191, 399);
            dgvCourses.Name = "dgvCourses";
            dgvCourses.RowHeadersWidth = 51;
            dgvCourses.Size = new Size(300, 188);
            dgvCourses.TabIndex = 13;
            dgvCourses.CellContentClick += dgvCourses_CellContentClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 673);
            Controls.Add(dgvCourses);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(cmbStatus);
            Controls.Add(lblStatus);
            Controls.Add(dtpStartDate);
            Controls.Add(txtStartDate);
            Controls.Add(lblStartDate);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(txtCourseName);
            Controls.Add(lblCourseName);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCourses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCourseName;
        private TextBox txtCourseName;
        private TextBox txtDescription;
        private Label lblDescription;
        private TextBox txtStartDate;
        private Label lblStartDate;
        private DateTimePicker dtpStartDate;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private DataGridView dgvCourses;
    }
}
