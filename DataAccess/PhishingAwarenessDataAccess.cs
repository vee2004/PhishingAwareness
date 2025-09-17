using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PhishingAwareness.Models;

namespace PhishingAwareness.DataAccess
{
    public class PhishingAwarenessDataAccess
    {
        private readonly DBManager _dbManager;

        public PhishingAwarenessDataAccess(DBManager dbManager)
        {
            _dbManager = dbManager;
        }

        private IEnumerable<T> ExecuteReader<T>(SqlCommand cmd, Func<SqlDataReader, T> map)
        {
            using (var con = _dbManager.GetConnection())
            {
                cmd.Connection = con;
                if (con.State != System.Data.ConnectionState.Open) con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        yield return map(reader);
                    }
                }
            }
        }

        public int GetVideoID(int instanceId)
        {
            var cmd = new SqlCommand("PhishingAwareness_GetVID") { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@InstanceId", instanceId);
            var vidParam = new SqlParameter("@VID", SqlDbType.Int) { Direction = ParameterDirection.Output };
            cmd.Parameters.Add(vidParam);

            _dbManager.ExecuteNonQuery(cmd);

            return (int)vidParam.Value;
        }

        public IEnumerable<VideoDetailsModel> GetVideoDetails(int vid, int masterId)
        {
            var cmd = new SqlCommand("PhishingAwareness_GetDetails") { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@VID", vid);
            cmd.Parameters.AddWithValue("@TOID", masterId);

            return ExecuteReader(cmd, reader => new VideoDetailsModel
            {
                VideoID = reader.GetInt32(reader.GetOrdinal("VideoID")),
                TOID = reader.GetInt32(reader.GetOrdinal("TOID")),
                Title = reader["Title"].ToString(),
                Url = reader["Url"].ToString()
            });
        }

        public void SaveUserInput(UserInputModel input)
        {
            var cmd = new SqlCommand("PhishingAwareness_InsertUpdate_UserInput") { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@InstanceID", input.InstanceID);
            cmd.Parameters.AddWithValue("@QID", input.QID);
            cmd.Parameters.AddWithValue("@AID", input.AnswerType);
            cmd.Parameters.AddWithValue("@TextAnswer", input.TextAnswer);
            cmd.Parameters.AddWithValue("@IsAgreed", input.IsAgreed);

            _dbManager.ExecuteNonQuery(cmd);
        }
    }
}