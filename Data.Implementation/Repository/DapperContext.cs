using Microsoft.Data.SqlClient;
using System.Data;

namespace Data.Implementation.Repository
{
	public class DapperContext(string connectionString)
	{
		#region Fields
		private readonly string _connectionString = connectionString;
		#endregion

		#region DB Connection
		public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
		#endregion
	}
}
