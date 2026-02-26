using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniKonyvtarWPF.Models
{
	public class Konyv
	{
		public int KonyvId { get; set; }
		public string Szerzo { get; set; }
		public string Cim { get; set; }
		public int KinelVan { get; set; }
		public string OlvasoNev { get; set; }
		public DateTime? Mikortol { get; set; }

		public string Statusz
		{
			get
			{
				return KinelVan == 9999 ? "Bent" : $"Kint ({OlvasoNev})";
			}
		}
	}
}