using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dolgozok
{
    class Dolgozo
    {
		public string Nev { get; set; }
		public string Beosztas { get; set; }
		public string Email { get; set; }
		public string Telefonszam { get; set; }
		public string Fizetes { get; set; }
		public string Nem { get; set; }

		public override string? ToString()
		{
			return $"{Nev}";
		}
	}
}
