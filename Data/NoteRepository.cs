
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using BAYSANGUR.Models;
using Baysangur.Data;

namespace BAYSANGUR.Data
{
    public class NoteRepository
    {
        public List<Note> GetAllNotes()
        {
            List<Note> notes = new List<Note>();

            using (SqlConnection con = Database.GetConnection())
            {
                string query = "SELECT NoteID, Title, [Content], CreatedDate FROM Notes ORDER BY CreatedDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            notes.Add(new Note
                            {
                                NoteID = Convert.ToInt32(reader["NoteID"]),
                                Title = reader["Title"].ToString(),
                                Content = reader["Content"] == DBNull.Value ? null : reader["Content"].ToString(),
                                CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                            });
                        }
                    }
                }
            }

            return notes;
        }

        public void InsertNote(Note note)
        {
            using (SqlConnection con = Database.GetConnection())
            {
                string query = "INSERT INTO Notes (Title, [Content], CreatedDate) VALUES (@Title, @Content, @CreatedDate)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Title", note.Title);
                    cmd.Parameters.AddWithValue("@Content", string.IsNullOrWhiteSpace(note.Content) ? (object)DBNull.Value : note.Content);
                    cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateNote(Note note)
        {
            using (SqlConnection con = Database.GetConnection())
            {
                string query = "UPDATE Notes SET Title = @Title, [Content] = @Content WHERE NoteID = @NoteID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@NoteID", note.NoteID);
                    cmd.Parameters.AddWithValue("@Title", note.Title);
                    cmd.Parameters.AddWithValue("@Content", string.IsNullOrWhiteSpace(note.Content) ? (object)DBNull.Value : note.Content);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteNote(int noteId)
        {
            using (SqlConnection con = Database.GetConnection())
            {
                string query = "DELETE FROM Notes WHERE NoteID = @NoteID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@NoteID", noteId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
