using Microsoft.Data.SqlClient;

namespace PROJECT
{
    internal class SqlDatadapter
    {
        private string query;
        private SqlConnection con;

        public SqlDatadapter(string query, SqlConnection con)
        {
            this.query = query;
            this.con = con;
        }

        public static implicit operator SqlDataAdapter(SqlDatadapter v)
        {
            throw new NotImplementedException();
        }
    }
}