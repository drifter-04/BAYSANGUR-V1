using Baysangur.Data;
using Baysangur.Models;
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAYSANGUR_V1._0.Data
{
    public class LessonRepository
    {
        public void AddLesson(Lesson lesson)
        {
            string query = @"insert into Lessons 
                    (CourseID,LessonName,DurationMinutes,IsCompleted,CompletedDate)
                    VALUES
                    (@CourseID,@LessonName,@DurationMinutes,@IsCompleted,@CompletedDate)";
            using SqlConnection connection = Database.GetConnection();
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CourseID", lesson.CourseID);
            command.Parameters.AddWithValue("@LessonName", lesson.LessonName);
            command.Parameters.AddWithValue("@DurationMinutes", (object?)lesson.DurationMinutes ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsCompleted", lesson.IsCompleted);
            command.Parameters.AddWithValue("@CompletedDate", (object?)lesson.CompletedDate ?? DBNull.Value);
            connection.Open();
            command.ExecuteNonQuery();
        }
        public List<Lesson> GetLessonsByCourseID(int CourseID)
        {
            List<Lesson> lesonss = new List<Lesson>();
            string query = "SELECT * FROM Lessons WHERE CourseID = @CourseID";
           
            using SqlConnection connection = Database.GetConnection();
            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CourseID", CourseID);
            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Lesson lesson = new Lesson();
                lesson.LessonID = (int)reader["LessonID"];
                lesson.CourseID = (int)reader["CourseID"];
                lesson.LessonName = reader["lessonName"].ToString();
                lesson.DurationMinutes = reader["DurationMinutes"] == DBNull.Value
                    ? null : (int)reader["DurationMinutes"];
                lesson.IsCompleted = (bool)reader["IsCompleted"];
                lesson.CompletedDate = reader["CompletedDate"] == DBNull.Value
                    ? null : (DateTime)reader["CompletedDate"];
                lesonss.Add(lesson);
            }
            return lesonss;
        }
        public void UpdateLesson(Lesson lesson)
        {
            string query = @"
                UPDATE Lessons
                SET
                CourseID = @CourseID,
                LessonName = @LessonName,
                DurationMinutes = @DurationMinutes,
                IsCompleted = @IsCompleted,
                CompletedDate = @CompletedDate
                WHERE LessonID = @LessonID";

            using SqlConnection connection = Database.GetConnection();
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LessonID", lesson.LessonID);
            command.Parameters.AddWithValue("@CourseID", lesson.CourseID);
            command.Parameters.AddWithValue("@LessonName", lesson.LessonName);
            command.Parameters.AddWithValue(
                "@DurationMinutes",
                (object?)lesson.DurationMinutes ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsCompleted", lesson.IsCompleted);
            command.Parameters.AddWithValue(
                "@CompletedDate",
                (object?)lesson.CompletedDate ?? DBNull.Value);

            connection.Open();
            command.ExecuteNonQuery();
        }
        public void UpdateLessonCompletion(int lessonID, bool isCompleted, DateTime? completedDate)
        {
            string query = @"
                UPDATE Lessons
                SET
                 IsCompleted = @IsCompleted,
                 CompletedDate = @CompletedDate
                WHERE LessonID = @LessonID";

            using SqlConnection connection = Database.GetConnection();
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LessonID", lessonID);
            command.Parameters.AddWithValue("@IsCompleted", isCompleted);
            command.Parameters.AddWithValue(
                "@CompletedDate",
                (object?)completedDate ?? DBNull.Value);

            connection.Open();
            command.ExecuteNonQuery();
        }
        public void UpdateLessonDetails(int lessonID, string lessonName, int? durationMinutes)
        {
            string query = @"
                UPDATE Lessons
                SET
                LessonName = @LessonName,
                DurationMinutes = @DurationMinutes
                WHERE LessonID = @LessonID";

            using SqlConnection connection = Database.GetConnection();
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LessonID", lessonID);
            command.Parameters.AddWithValue("@LessonName", lessonName);
            command.Parameters.AddWithValue(
                "@DurationMinutes",
                (object?)durationMinutes ?? DBNull.Value);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public List<Lesson> GetIncompleteLessonsFromActiveCourses()
        {
            List<Lesson> lessons = new List<Lesson>();

            string query = @"SELECT
    l.LessonID,
    l.CourseID,
    c.CourseName,
    l.LessonName,
    l.DurationMinutes,
    l.IsCompleted,
    l.CompletedDate
FROM Lessons l
INNER JOIN Courses c
    ON l.CourseID = c.CourseID
WHERE c.Status = 'In Progress'
  AND l.IsCompleted = 0
ORDER BY c.CourseName, l.LessonID";

            using SqlConnection connection = Database.GetConnection();
            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Lesson lesson = new Lesson
                {
                    LessonID = Convert.ToInt32(reader["LessonID"]),
                    CourseID = Convert.ToInt32(reader["CourseID"]),
                    CourseName = reader["CourseName"].ToString(),
                    LessonName = reader["LessonName"].ToString(),
                    DurationMinutes = reader["DurationMinutes"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(reader["DurationMinutes"]),
                    IsCompleted = Convert.ToBoolean(reader["IsCompleted"]),
                    CompletedDate = reader["CompletedDate"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(reader["CompletedDate"])

                };

                lessons.Add(lesson);
            }

            return lessons;
        }
        public void DeleteLesson(int lessonID)
        {
            string query = "DELETE FROM Lessons WHERE LessonID = @LessonID";

            using SqlConnection connection = Database.GetConnection();
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LessonID", lessonID);

            connection.Open();
            command.ExecuteNonQuery();
        }

        //dashborad 
        public (int totalLessons, int completedLessons) GetLessonStatistics()
        {
            int totalLessons = 0;
            int completedLessons = 0;

            using (SqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                COUNT(*) AS TotalLessons,
                COALESCE(
                    SUM(CASE WHEN IsCompleted = 1 THEN 1 ELSE 0 END),
                    0
                ) AS CompletedLessons
            FROM Lessons";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            totalLessons = Convert.ToInt32(reader["TotalLessons"]);
                            completedLessons = Convert.ToInt32(reader["CompletedLessons"]);
                        }
                    }
                }
            }

            return (totalLessons, completedLessons);
        }
        public Lesson GetNextIncompleteLesson()
        {
            Lesson lesson = null;

            using (SqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT TOP 1
                l.LessonID,
                l.CourseID,
                l.LessonName,
                l.DurationMinutes,
                l.IsCompleted,
                l.CompletedDate,
                c.CourseName
            FROM Lessons l
            INNER JOIN Courses c
                ON l.CourseID = c.CourseID
            WHERE l.IsCompleted = 0
              AND c.Status = 'In Progress'
            ORDER BY l.LessonID";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lesson = new Lesson();

                        lesson.LessonID =
                            Convert.ToInt32(reader["LessonID"]);

                        lesson.CourseID =
                            Convert.ToInt32(reader["CourseID"]);

                        lesson.LessonName =
                            reader["LessonName"].ToString();

                        lesson.DurationMinutes =
                            reader["DurationMinutes"] == DBNull.Value
                            ? null
                            : Convert.ToInt32(reader["DurationMinutes"]);

                        lesson.IsCompleted =
                            Convert.ToBoolean(reader["IsCompleted"]);

                        lesson.CompletedDate =
                            reader["CompletedDate"] == DBNull.Value
                            ? null
                            : Convert.ToDateTime(reader["CompletedDate"]);

                        lesson.CourseName =
                            reader["CourseName"].ToString();
                    }
                }
            }

            return lesson;
        }
    }
}
