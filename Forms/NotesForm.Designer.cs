namespace BAYSANGUR_V1_0.Forms
{
    partial class NotesForm
    {
        private System.ComponentModel.IContainer components = null;

        // Visual Layout Controls
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblMainTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlEditor;
        private System.Windows.Forms.Label lblTitleLabel;
        private System.Windows.Forms.Label lblContentLabel;
        private System.Windows.Forms.Label lblNotesList;

        // Existing Interactive Controls
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtContent;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dgvNotes;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblMainTitle = new Label();
            lblSubtitle = new Label();
            pnlEditor = new Panel();
            lblTitleLabel = new Label();
            txtTitle = new TextBox();
            lblContentLabel = new Label();
            txtContent = new TextBox();
            btnSave = new Button();
            btnDelete = new Button();
            lblNotesList = new Label();
            dgvNotes = new DataGridView();
            pnlHeader.SuspendLayout();
            pnlEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNotes).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(9, 9, 10);
            pnlHeader.Controls.Add(lblMainTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1100, 95);
            pnlHeader.TabIndex = 0;
            pnlHeader.Paint += pnlHeader_Paint;
            // 
            // lblMainTitle
            // 
            lblMainTitle.AutoSize = true;
            lblMainTitle.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblMainTitle.ForeColor = Color.FromArgb(242, 242, 243);
            lblMainTitle.Location = new Point(30, 4);
            lblMainTitle.Name = "lblMainTitle";
            lblMainTitle.Size = new Size(121, 50);
            lblMainTitle.TabIndex = 0;
            lblMainTitle.Text = "Notes";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(176, 176, 180);
            lblSubtitle.Location = new Point(33, 58);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(337, 23);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Capture your thoughts and study concepts";
            // 
            // pnlEditor
            // 
            pnlEditor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEditor.BackColor = Color.FromArgb(24, 24, 26);
            pnlEditor.BorderStyle = BorderStyle.FixedSingle;
            pnlEditor.Controls.Add(lblTitleLabel);
            pnlEditor.Controls.Add(txtTitle);
            pnlEditor.Controls.Add(lblContentLabel);
            pnlEditor.Controls.Add(txtContent);
            pnlEditor.Controls.Add(btnSave);
            pnlEditor.Controls.Add(btnDelete);
            pnlEditor.Location = new Point(25, 115);
            pnlEditor.Name = "pnlEditor";
            pnlEditor.Size = new Size(1050, 237);
            pnlEditor.TabIndex = 1;
            // 
            // lblTitleLabel
            // 
            lblTitleLabel.AutoSize = true;
            lblTitleLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblTitleLabel.ForeColor = Color.FromArgb(242, 242, 243);
            lblTitleLabel.Location = new Point(25, 25);
            lblTitleLabel.Name = "lblTitleLabel";
            lblTitleLabel.Size = new Size(85, 23);
            lblTitleLabel.TabIndex = 0;
            lblTitleLabel.Text = "Note Title";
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
            // lblContentLabel
            // 
            lblContentLabel.AutoSize = true;
            lblContentLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblContentLabel.ForeColor = Color.FromArgb(242, 242, 243);
            lblContentLabel.Location = new Point(345, 25);
            lblContentLabel.Name = "lblContentLabel";
            lblContentLabel.Size = new Size(72, 23);
            lblContentLabel.TabIndex = 2;
            lblContentLabel.Text = "Content";
            // 
            // txtContent
            // 
            txtContent.BackColor = Color.FromArgb(28, 28, 29);
            txtContent.BorderStyle = BorderStyle.FixedSingle;
            txtContent.Font = new Font("Segoe UI", 10F);
            txtContent.ForeColor = Color.FromArgb(242, 242, 243);
            txtContent.Location = new Point(345, 50);
            txtContent.Multiline = true;
            txtContent.Name = "txtContent";
            txtContent.ScrollBars = ScrollBars.Vertical;
            txtContent.Size = new Size(675, 163);
            txtContent.TabIndex = 3;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(91, 124, 250);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(70, 94, 200);
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 139, 255);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(25, 152);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 38);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(224, 90, 90);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatAppearance.MouseDownBackColor = Color.FromArgb(175, 65, 65);
            btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 108, 108);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(145, 152);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 38);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // lblNotesList
            // 
            lblNotesList.AutoSize = true;
            lblNotesList.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lblNotesList.ForeColor = Color.FromArgb(242, 242, 243);
            lblNotesList.Location = new Point(25, 355);
            lblNotesList.Name = "lblNotesList";
            lblNotesList.Size = new Size(140, 35);
            lblNotesList.TabIndex = 2;
            lblNotesList.Text = "Your Notes";
            // 
            // dgvNotes
            // 
            dgvNotes.AllowUserToAddRows = false;
            dgvNotes.AllowUserToDeleteRows = false;
            dgvNotes.AllowUserToResizeRows = false;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(28, 28, 29);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(242, 242, 243);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(41, 41, 43);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(242, 242, 243);
            dgvNotes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvNotes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvNotes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNotes.BackgroundColor = Color.FromArgb(18, 18, 19);
            dgvNotes.BorderStyle = BorderStyle.None;
            dgvNotes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvNotes.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(24, 24, 26);
            dataGridViewCellStyle6.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(242, 242, 243);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(24, 24, 26);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(242, 242, 243);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dgvNotes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dgvNotes.ColumnHeadersHeight = 42;
            dgvNotes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(18, 18, 19);
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle7.ForeColor = Color.FromArgb(242, 242, 243);
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(41, 41, 43);
            dataGridViewCellStyle7.SelectionForeColor = Color.FromArgb(242, 242, 243);
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
            dgvNotes.DefaultCellStyle = dataGridViewCellStyle7;
            dgvNotes.EnableHeadersVisualStyles = false;
            dgvNotes.GridColor = Color.FromArgb(41, 41, 43);
            dgvNotes.Location = new Point(25, 390);
            dgvNotes.MultiSelect = false;
            dgvNotes.Name = "dgvNotes";
            dgvNotes.ReadOnly = true;
            dgvNotes.RowHeadersVisible = false;
            dgvNotes.RowHeadersWidth = 51;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(18, 18, 19);
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = Color.FromArgb(242, 242, 243);
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(41, 41, 43);
            dataGridViewCellStyle8.SelectionForeColor = Color.FromArgb(242, 242, 243);
            dgvNotes.RowsDefaultCellStyle = dataGridViewCellStyle8;
            dgvNotes.RowTemplate.Height = 38;
            dgvNotes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNotes.Size = new Size(1050, 300);
            dgvNotes.TabIndex = 6;
            dgvNotes.CellClick += dgvNotes_CellDoubleClick;
            // 
            // NotesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 19);
            ClientSize = new Size(1100, 720);
            Controls.Add(lblNotesList);
            Controls.Add(dgvNotes);
            Controls.Add(pnlEditor);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(900, 600);
            Name = "NotesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BAYSANGUR - Notes";
            Load += NotesForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlEditor.ResumeLayout(false);
            pnlEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNotes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}