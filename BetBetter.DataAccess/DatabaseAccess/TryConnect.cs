using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BetBetter.DataAccess.DatabaseAccess
{
    public class TryConnect
    {
        private SqlConnection? conn;
        public List<ConnectionState>? TryConnection(string? connectionString)
        {

            List<ConnectionState>? connStates = null;



            conn = new SqlConnection(connectionString);

            if (conn != null)

            {

                conn.Open();

                ConnectionState connState1 = conn.State;

                conn.Close();

                ConnectionState connState2 = conn.State;

                connStates = new List<ConnectionState>() {

                    connState1, connState2

                };

            }

            return connStates;

        }
    }
}
