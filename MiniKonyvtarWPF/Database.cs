using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MySql.Data.MySqlClient;

namespace MiniKonyvtarWPF.Data
{
	public static class Database
	{
		public static string ConnectionString =
			"server=localhost;user=root;database=mini_konyvtar;port=3306;password=";

		public static MySqlConnection GetConnection()
		{
			return new MySqlConnection(ConnectionString);
		}
	}
}