using System;
using System.Windows.Forms;
using BAYSANGUR.Models;
using BAYSANGUR.Data;
using BAYSANGUR_V1._0.Forms;

namespace BAYSANGUR_V1_0.Forms
{
    public partial class NotesForm : Form
    {
        private NoteRepository noteRepository = new NoteRepository();
        private int selectedNoteId = 0;
        private MainForm mainForm;
        public NotesForm(MainForm mainForm)
        {
            InitializeComponent();
        }

        private void NotesForm_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvNotes.DataSource = noteRepository.GetAllNotes();
            ClearFields();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Title is required!");
                return;
            }

            Note note = new Note
            {
                NoteID = selectedNoteId,
                Title = txtTitle.Text.Trim(),
                Content = txtContent.Text.Trim()
            };

            if (selectedNoteId == 0)
            {
                noteRepository.InsertNote(note);
            }
            else
            {
                noteRepository.UpdateNote(note);
            }

            RefreshGrid();
            MessageBox.Show("Note saved successfully!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedNoteId == 0)
            {
                MessageBox.Show("Please select a note to delete.");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this note?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                noteRepository.DeleteNote(selectedNoteId);
                RefreshGrid();
            }
        }

        private void dgvNotes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Note selectedNote = (Note)dgvNotes.Rows[e.RowIndex].DataBoundItem;

                selectedNoteId = selectedNote.NoteID;
                txtTitle.Text = selectedNote.Title;
                txtContent.Text = selectedNote.Content;
            }
        }

        private void ClearFields()
        {
            txtTitle.Clear();
            txtContent.Clear();
            selectedNoteId = 0;
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}