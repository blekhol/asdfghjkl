using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MiniKonyvtarWPF.Data;
using MiniKonyvtarWPF.Models;
using MySql.Data.MySqlClient;

namespace MiniKonyvtarWPF
{
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();
			KonyvekBetoltese();
		}

		private void KonyvekBetoltese()
		{
			List<Konyv> lista = new List<Konyv>();

			using (var conn = Database.GetConnection())
			{
				conn.Open();

				string query = @"SELECT k.konyv_id, k.szerzo, k.cim,
                                k.kinel_van, k.mikortol,
                                o.nev
                                FROM konyv k
                                LEFT JOIN olvaso o
                                ON k.kinel_van = o.olvaso_id";

				MySqlCommand cmd = new MySqlCommand(query, conn);
				MySqlDataReader reader = cmd.ExecuteReader();

				while (reader.Read())
				{
					lista.Add(new Konyv
					{
						KonyvId = reader.GetInt32("konyv_id"),
						Szerzo = reader.GetString("szerzo"),
						Cim = reader.GetString("cim"),
						KinelVan = reader.GetInt32("kinel_van"),
						OlvasoNev = reader["nev"]?.ToString(),
						Mikortol = reader["mikortol"] as DateTime?
					});
				}
			}

			KonyvGrid.ItemsSource = lista;
		}

		private void Frissites_Click(object sender, RoutedEventArgs e)
		{
			KonyvekBetoltese();
		}

		private void Torles_Click(object sender, RoutedEventArgs e)
		{
			if (KonyvGrid.SelectedItem is Konyv konyv)
			{
				using (var conn = Database.GetConnection())
				{
					conn.Open();
					var cmd = new MySqlCommand("DELETE FROM konyv WHERE konyv_id=@id", conn);
					cmd.Parameters.AddWithValue("@id", konyv.KonyvId);
					cmd.ExecuteNonQuery();
				}

				KonyvekBetoltese();
			}
		}

		private void Kolcsonzes_Click(object sender, RoutedEventArgs e)
		{
			if (KonyvGrid.SelectedItem is Konyv konyv)
			{
				using (var conn = Database.GetConnection())
				{
					conn.Open();
					var cmd = new MySqlCommand(
						"UPDATE konyv SET kinel_van=2, mikortol=NOW() WHERE konyv_id=@id",
						conn);

					cmd.Parameters.AddWithValue("@id", konyv.KonyvId);
					cmd.ExecuteNonQuery();
				}

				KonyvekBetoltese();
			}
		}

		private void Visszahozas_Click(object sender, RoutedEventArgs e)
		{
			if (KonyvGrid.SelectedItem is Konyv konyv)
			{
				using (var conn = Database.GetConnection())
				{
					conn.Open();
					var cmd = new MySqlCommand(
						"UPDATE konyv SET kinel_van=9999, mikortol=NULL WHERE konyv_id=@id",
						conn);

					cmd.Parameters.AddWithValue("@id", konyv.KonyvId);
					cmd.ExecuteNonQuery();
				}

				KonyvekBetoltese();
			}
		}

		private void Kesok_Click(object sender, RoutedEventArgs e)
		{
			MessageBox.Show("a");
		}

		private void UjKonyv_Click(object sender, RoutedEventArgs e)
		{
			MessageBox.Show("a");
		}
	}
}