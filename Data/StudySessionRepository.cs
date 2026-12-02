using Baysangur.Data;
using BAYSANGUR_V1._0.Model;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace BAYSANGUR_V1._0.Data
{
    public class StudySessionRepository
    {
        // =========================
        // STUDY SESSION CRUD
        // =========================

        // CREATE
        public int AddSession(StudySession session)
        {
            using (SqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
    INSERT INTO StudySessions (StartTime, EndTime, PausedSeconds)
    OUTPUT INSERTED.SessionID
    VALUES (@StartTime, @EndTime, @PausedSeconds)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StartTime", session.StartTime);

                    if (session.EndTime.HasValue)
                        command.Parameters.AddWithValue("@EndTime", session.EndTime.Value);
                    else
                        command.Parameters.AddWithValue("@EndTime", DBNull.Value);
                    command.Parameters.AddWithValue(
    "@PausedSeconds",
    session.PausedSeconds);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        // READ - Get all sessions
        public List<StudySession> GetAllSessions()
        {
            List<StudySession> sessions = new List<StudySession>();

            using (SqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT SessionID, StartTime, EndTime
                    FROM StudySessions
                    ORDER BY StartTime DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        sessions.Add(new StudySession
                        {
                            SessionID = Convert.ToInt32(reader["SessionID"]),
                            StartTime = Convert.ToDateTime(reader["StartTime"]),
                            EndTime = reader["EndTime"] == DBNull.Value
                                ? null
                                : Convert.ToDateTime(reader["EndTime"])
                        });
                    }
                }
            }

            return sessions;
        }

        // READ - Get one session
        public StudySession GetSessionByID(int sessionID)
        {
            using (SqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT SessionID, StartTime, EndTime
                    FROM StudySessions
                    WHERE SessionID = @SessionID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SessionID", sessionID);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new StudySession
                            {
                                SessionID = Convert.ToInt32(reader["SessionID"]),
                                StartTime = Convert.ToDateTime(reader["StartTime"]),
                                EndTime = reader["EndTime"] == DBNull.Value
                                    ? null
                                    : Convert.ToDateTime(reader["EndTime"])
                            };
                        }
                    }
                }
            }

            return null;
        }

        // UPDATE
        public void UpdateSession(StudySession session)
        {
            using (SqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
UPDATE StudySessions
SET StartTime = @StartTime,
    EndTime = @EndTime,
    PausedSeconds = @PausedSeconds
WHERE SessionID = @SessionID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SessionID", session.SessionID);
                    command.Parameters.AddWithValue("@StartTime", session.StartTime);

                    if (session.EndTime.HasValue)
                        command.Parameters.AddWithValue(
                            "@EndTime",
                            session.EndTime.Value);
                    else
                        command.Parameters.AddWithValue(
                            "@EndTime",
                            DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@PausedSeconds",
                        session.PausedSeconds);

                    command.ExecuteNonQuery();
                }
            }
        }

        // DELETE
        public void DeleteSession(int sessionID)
        {
            using (SqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                // Delete related lesson records first
                string deleteLessons = @"
                    DELETE FROM StudySessionLessons
                    WHERE SessionID = @SessionID";

                using (SqlCommand command = new SqlCommand(deleteLessons, connection))
                {
                    command.Parameters.AddWithValue("@SessionID", sessionID);
                    command.ExecuteNonQuery();
                }

                // Then delete the session
                string deleteSession = @"
                    DELETE FROM StudySessions
                    WHERE SessionID = @SessionID";

                using (SqlCommand command = new SqlCommand(deleteSession, connection))
                {
                    command.Parameters.AddWithValue("@SessionID", sessionID);
                    command.ExecuteNonQuery();
                }
            }
        }


        // =========================
        // SESSION LESSON CRUD
        // =========================

        // CREATE
        public void AddLessonToSession(StudySessionLesson sessionLesson)
        {
            using (SqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO StudySessionLessons
                    (SessionID, LessonID, DurationMinutes)
                    VALUES
                    (@SessionID, @LessonID, @DurationMinutes)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SessionID", sessionLesson.SessionID);
                    command.Parameters.AddWithValue("@LessonID", sessionLesson.LessonID);
                    command.Parameters.AddWithValue(
                        "@DurationMinutes",
                        sessionLesson.DurationMinutes
                    );

                    command.ExecuteNonQuery();
                }
            }
        }

        // READ
        public List<StudySessionLesson> GetLessonsForSession(int sessionID)
        {
            List<StudySessionLesson> lessons =
                new List<StudySessionLesson>();

            using (SqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT SessionID, LessonID, DurationMinutes
                    FROM StudySessionLessons
                    WHERE SessionID = @SessionID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SessionID", sessionID);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lessons.Add(new StudySessionLesson
                            {
                                SessionID = Convert.ToInt32(reader["SessionID"]),
                                LessonID = Convert.ToInt32(reader["LessonID"]),
                                DurationMinutes =
                                    Convert.ToInt32(reader["DurationMinutes"])
                            });
                        }
                    }
                }
            }

            return lessons;
        }

        // UPDATE
        public void UpdateLessonInSession(
            StudySessionLesson sessionLesson)
        {
            using (SqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
                    UPDATE StudySessionLessons
                    SET DurationMinutes = @DurationMinutes
                    WHERE SessionID = @SessionID
                    AND LessonID = @LessonID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@SessionID",
                        sessionLesson.SessionID);

                    command.Parameters.AddWithValue(
                        "@LessonID",
                        sessionLesson.LessonID);

                    command.Parameters.AddWithValue(
                        "@DurationMinutes",
                        sessionLesson.DurationMinutes);

                    command.ExecuteNonQuery();
                }
            }
        }

        // DELETE
        public void RemoveLessonFromSession(
            int sessionID,
            int lessonID)
        {
            using (SqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
                    DELETE FROM StudySessionLessons
                    WHERE SessionID = @SessionID
                    AND LessonID = @LessonID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SessionID", sessionID);
                    command.Parameters.AddWithValue("@LessonID", lessonID);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void AddLessonToSession(
    int sessionID,
    int lessonID,
    int durationMinutes)
        {
            using (SqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
            INSERT INTO StudySessionLessons
            (SessionID, LessonID, DurationMinutes)
            VALUES
            (@SessionID, @LessonID, @DurationMinutes)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SessionID", sessionID);
                    command.Parameters.AddWithValue("@LessonID", lessonID);
                    command.Parameters.AddWithValue(
                        "@DurationMinutes",
                        durationMinutes);

                    command.ExecuteNonQuery();
                }
            }
        }

        //Dashboard
        public int GetTodayStudyTimeSeconds()
        {
            int totalSeconds = 0;

            using (SqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT ISNULL(
                SUM(
                    DATEDIFF_BIG(MILLISECOND, StartTime, EndTime) / 1000
                    - PausedSeconds
                ),
                0
            )
            FROM StudySessions
            WHERE EndTime IS NOT NULL
              AND StartTime >= CAST(GETDATE() AS DATE)
              AND StartTime < DATEADD(DAY, 1, CAST(GETDATE() AS DATE))";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    totalSeconds = Convert.ToInt32(command.ExecuteScalar());
                }
            }

            return totalSeconds;
        }
        public DataTable GetWeeklyStudyTime()
        {
            DataTable table = new DataTable();

            using (SqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                CAST(StartTime AS DATE) AS StudyDate,
                SUM(
                    DATEDIFF_BIG(MILLISECOND, StartTime, EndTime) / 1000
                    - PausedSeconds
                ) AS TotalSeconds
            FROM StudySessions
            WHERE EndTime IS NOT NULL
              AND StartTime >= DATEADD(
                    DAY,
                    -(DATEPART(WEEKDAY, GETDATE()) - 2),
                    CAST(GETDATE() AS DATE)
                  )
              AND StartTime < DATEADD(
                    DAY,
                    7 - (DATEPART(WEEKDAY, GETDATE()) - 2),
                    CAST(GETDATE() AS DATE)
                  )
            GROUP BY CAST(StartTime AS DATE)
            ORDER BY StudyDate";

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