using Baysangur.Data;
using BAYSANGUR_V1._0.Model;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using TaskModel = BAYSANGUR_V1._0.Model.Task;

namespace BAYSANGUR_V1._0.Data
{
    public class TaskRepository
    {
        // CREATE
        public void AddTask(TaskModel task)
        {
            string query = @"
                INSERT INTO Tasks
                (CourseID, LessonID, Title, Description, DueDate, Priority, IsCompleted)
                VALUES
                (@CourseID, @LessonID, @Title, @Description, @DueDate, @Priority, @IsCompleted)";

            using SqlConnection connection = Database.GetConnection();
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@CourseID",
                task.CourseID ?? (object)DBNull.Value);
            command.Parameters.AddWithValue(
                "@Title",
                task.Title);
            command.Parameters.AddWithValue(
                "@Description",
                task.Description ?? (object)DBNull.Value);
            command.Parameters.AddWithValue(
                "@DueDate",
                task.DueDate ?? (object)DBNull.Value);
            command.Parameters.AddWithValue(
                "@Priority",
                task.Priority);
            command.Parameters.AddWithValue(
                "@IsCompleted",
                task.IsCompleted);
            command.Parameters.AddWithValue(
                "@LessonID",
                 task.LessonID ?? (object)DBNull.Value);

            connection.Open();
            command.ExecuteNonQuery();
        }
        public List<TaskModel> GetTasks()
        {
            List<TaskModel> tasks = new List<TaskModel>();
            string query = @"
                SELECT
                    TaskID,
                    CourseID,
                    LessonID,
                    Title,
                    Description,
                    DueDate,
                    Priority,
                    IsCompleted
                FROM Tasks
                ORDER BY DueDate";

            using SqlConnection connection = Database.GetConnection();
            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                TaskModel task = new TaskModel
                {
                    TaskID = Convert.ToInt32(reader["TaskID"]),
                    CourseID = reader["CourseID"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(reader["CourseID"]),
                    LessonID = reader["LessonID"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(reader["LessonID"]),
                    Title = reader["Title"].ToString(),
                    Description = reader["Description"] == DBNull.Value
                        ? null
                        : reader["Description"].ToString(),
                    DueDate = reader["DueDate"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(reader["DueDate"]),
                    Priority = Convert.ToInt32(reader["Priority"]),
                    IsCompleted = Convert.ToBoolean(reader["IsCompleted"])
                };
                tasks.Add(task);
            }
            return tasks;
        }
        public void UpdateTask(TaskModel task)
        {
            string query = @"
                UPDATE Tasks
                SET
                    CourseID = @CourseID,
                    LessonID = @LessonID,
                    Title = @Title,
                    Description = @Description,
                    DueDate = @DueDate,
                    Priority = @Priority,
                    IsCompleted = @IsCompleted
                WHERE TaskID = @TaskID";

            using SqlConnection connection = Database.GetConnection();
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@TaskID",
                task.TaskID);
            command.Parameters.AddWithValue(
                "@CourseID",
                task.CourseID ?? (object)DBNull.Value);
            command.Parameters.AddWithValue(
                "@LessonID",
                task.LessonID ?? (object)DBNull.Value);
            command.Parameters.AddWithValue(
                "@Title",
                task.Title);
            command.Parameters.AddWithValue(
                "@Description",
                task.Description ?? (object)DBNull.Value);
            command.Parameters.AddWithValue(
                "@DueDate",
                task.DueDate ?? (object)DBNull.Value);
            command.Parameters.AddWithValue(
                "@Priority",
                task.Priority);
            command.Parameters.AddWithValue(
                "@IsCompleted",
                task.IsCompleted);

            connection.Open();
            command.ExecuteNonQuery();
        }
        public bool TaskExistsForLessonAndDate(int lessonID, DateTime date)
        {
            string query = @"
                SELECT COUNT(*)
                FROM Tasks
                WHERE LessonID = @LessonID
                AND CAST(DueDate AS DATE) = @Date";

            using SqlConnection connection = Database.GetConnection();
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LessonID", lessonID);
            command.Parameters.AddWithValue("@Date", date.Date);

            connection.Open();

            int count = Convert.ToInt32(command.ExecuteScalar());

            return count > 0;
        }
        public void DeleteTask(int taskID)
        {
            string query = @"
                DELETE FROM Tasks
                WHERE TaskID = @TaskID";

            using SqlConnection connection = Database.GetConnection();
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@TaskID",
                taskID);

            connection.Open();
            command.ExecuteNonQuery();
        }
        //Dashboard 
        public (int totalTasks, int completedTasks) GetTaskStatistics()
        {
            int totalTasks = 0;
            int completedTasks = 0;

            using (SqlConnection connection = Database.GetConnection())
            {
                connection.Open();

            //    string query = @"
            //SELECT
            //    COUNT(*) AS TotalTasks,
            //    SUM(CASE WHEN IsCompleted = 1 THEN 1 ELSE 0 END) AS CompletedTasks
            //FROM Tasks";
                string query = @"
            SELECT
                COUNT(*) AS TotalTasks,
                COALESCE(SUM(CASE WHEN IsCompleted = 1 THEN 1 ELSE 0 END), 0) AS CompletedTasks
            FROM Tasks";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            totalTasks = Convert.ToInt32(reader["TotalTasks"]);
                            completedTasks = Convert.ToInt32(reader["CompletedTasks"]);
                        }
                    }
                }
            }

            return (totalTasks, completedTasks);
        }
        public DataTable GetTodayTasks()
        {
            DataTable table = new DataTable();

            using (SqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                TaskID,
                Title,
                DueDate,
                Priority,
                IsCompleted
            FROM Tasks
            WHERE DueDate >= CAST(GETDATE() AS DATE)
              AND DueDate < DATEADD(DAY, 1, CAST(GETDATE() AS DATE))
            ORDER BY IsCompleted, Priority DESC";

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