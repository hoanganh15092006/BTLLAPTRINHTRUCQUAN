using System;
using System.Data;
using System.Data.SqlClient;
using QLBanMayViTinh.Classes;

namespace QLBanMayViTinh.DAL
{
    public static class DatabaseHelper
    {
        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            return Functions.GetDataToTable(query, parameters);
        }

        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            Functions.Connect();
            using (SqlCommand cmd = new SqlCommand(query, Functions.Conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            Functions.Connect();
            using (SqlCommand cmd = new SqlCommand(query, Functions.Conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                return cmd.ExecuteScalar();
            }
        }

        public static DataTable ExecuteProcedure(string procedureName, SqlParameter[] parameters = null)
        {
            DataTable table = new DataTable();
            Functions.Connect();
            using (SqlCommand cmd = new SqlCommand(procedureName, Functions.Conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(table);
                }
            }
            return table;
        }

        public static int ExecuteProcedureNonQuery(string procedureName, SqlParameter[] parameters = null)
        {
            Functions.Connect();
            using (SqlCommand cmd = new SqlCommand(procedureName, Functions.Conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                return cmd.ExecuteNonQuery();
            }
        }
    }
}

