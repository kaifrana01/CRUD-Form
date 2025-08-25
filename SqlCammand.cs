using System;
using System.Data.SqlClient;

namespace CRUDForm2
{
    internal class SqlCammand
    {
        internal object parameters;
        private string v;
        private SqlConnection con;

        public SqlCammand(string v, SqlConnection con)
        {
            this.v = v;
            this.con = con;
        }

        internal void ExecuteNonQuery()
        {
            throw new NotImplementedException();
        }
    }
}