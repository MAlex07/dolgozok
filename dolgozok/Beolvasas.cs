using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dolgozok
{
    class Beolvasas
    {
		public List<Dolgozo> Betolt(string fajlNev)
		{
			var dolgozok = new List<Dolgozo>();


			var sorok = File.ReadAllLines(fajlNev);

			for (int i = 1; i < sorok.Length; i++)
			{
				var mezok = sorok[i].Split(';');
				

				dolgozok.Add(new Dolgozo
				{
					Nev = mezok[0],
					Beosztas = mezok[1],
					Email = mezok[2],
					Telefonszam = mezok[3],
					Fizetes = mezok[4],
					Nem = mezok[5]
				});
			}

			return dolgozok;
		}
	}
}
