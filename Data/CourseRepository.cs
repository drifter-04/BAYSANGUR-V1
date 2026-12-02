using Baysangur.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Baysangur.Data
{
    public class CourseRepository
    {
        public void AddCourse(Course course)
        {
            string query = @"
                INSERT INTO Courses
                    (CourseName, Description, StartDate, Status)
                VALUES
                    (@CourseName, @Description, @StartDate, @Status)";

            using SqlConnection connection = Database.GetConnection();
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CourseName", course.CourseName);
            command.Parameters.AddWithValue("@Description",
                (object?)course.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@StartDate",
                (object?)course.StartDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@Status", course.Status);

            connection.Open();
            command.ExecuteNonQuery();
        }
        public List<Course> GetCourses()
        {
            List<Course> courses = new List<Course>();

            string query = "SELECT * FROM Courses";

            using SqlConnection connection = Database.GetConnection();
            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Course course = new Course();

                course.CourseID = (int)reader["CourseID"];
                course.CourseName = reader["CourseName"].ToString();
                course.Description = reader["Description"] == DBNull.Value
                    ? null
                    : reader["Description"].ToString();
                course.StartDate = reader["StartDate"] == DBNull.Value
                    ? null
                    : (DateTime)reader["StartDate"];
                course.Status = reader["Status"].ToString();
                courses.Add(course);
            }
            return courses;
        }
        public void UpdateCourse(Course course)
        {
            string query = @"
           UPDATE Courses
           SET CourseName = @CourseName,
             Description = @Description,
              StartDate = @StartDate,
              Status = @Status
           WHERE CourseID = @CourseID";

            using SqlConnection connection = Database.GetConnection();
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CourseID", course.CourseID);
            command.Parameters.AddWithValue("@CourseName", course.CourseName);
            command.Parameters.AddWithValue("@Description",
                (object?)course.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@StartDate",
                (object?)course.StartDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@Status", course.Status);

            connection.Open();
            command.ExecuteNonQuery();
        }
        //public void DeleteCourse(int courseID)
        //{
        //    //Delete Tasks related to this course 
        //    string query = "DELETE FROM Courses WHERE CourseID = @CourseID";


        //    query = "DELETE FROM Courses WHERE CourseID = @CourseID";

        //    using SqlConnection connection = Database.GetConnection();
        //    using SqlCommand command = new SqlCommand(query, connection);

        //    command.Parameters.AddWithValue("@CourseID", courseID);

        //    connection.Open();
        //    command.ExecuteNonQuery();
        //}
        public void DeleteCourse(int courseID)
        {
            using SqlConnection connection = Database.GetConnection();

            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                // Delete tasks related to this course
                string deleteTasksQuery = @"
            DELETE FROM Tasks
            WHERE CourseID = @CourseID";

                using (SqlCommand command = new SqlCommand(deleteTasksQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue("@CourseID", courseID);
                    command.ExecuteNonQuery();
                }

                // Delete study sessions related to lessons in this course
                string deleteSessionsQuery = @"
            DELETE FROM StudySessionLessons
            WHERE LessonID IN
            (
                SELECT LessonID
                FROM Lessons
                WHERE CourseID = @CourseID
            )";

                using (SqlCommand command = new SqlCommand(deleteSessionsQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue("@CourseID", courseID);
                    command.ExecuteNonQuery();
                }

                // Delete lessons belonging to this course
                string deleteLessonsQuery = @"
            DELETE FROM Lessons
            WHERE CourseID = @CourseID";

                using (SqlCommand command = new SqlCommand(deleteLessonsQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue("@CourseID", courseID);
                    command.ExecuteNonQuery();
                }

                // Finally delete the course
                string deleteCourseQuery = @"
            DELETE FROM Courses
            WHERE CourseID = @CourseID";

                using (SqlCommand command = new SqlCommand(deleteCourseQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue("@CourseID", courseID);
                    command.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        //Dashboared
        public DataTable GetActiveCourses()
        {
            DataTable table = new DataTable();

            using (SqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                c.CourseName AS Course,
                CAST(
                    CASE
                        WHEN COUNT(l.LessonID) = 0 THEN 0
                        ELSE
                            SUM(CASE WHEN l.IsCompleted = 1 THEN 1 ELSE 0 END) * 100.0
                            / COUNT(l.LessonID)
                    END
                AS INT) AS Progress
            FROM Courses c
            LEFT JOIN Lessons l
                ON c.CourseID = l.CourseID
            WHERE c.Status = 'In Progress'
            GROUP BY c.CourseID, c.CourseName
            ORDER BY c.CourseName";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(table);
                }
            }

            return table;
        }
    }

}