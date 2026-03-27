using System;
using System.Collections.Generic;
/*
M11

Toteuta funktio keys(p, q, e, n, d), joka palauttaa julkisen ja yksityisen avaimen
RSA-salaukseen. Parametrit n ja d ovat paluuarvoja.

Palautetut avaimet ovat Kpub=(n, e) ja Kpriv=(n, d), jossa n, e, d ovat positiivisia
kokonaislukuja.

Jos käytät aiempien tehtävien ratkaisuja, niin kopio lähdekoodit tähän 
tiedostoon. Älä koeta käyttää niin moduleina.
*/

using System.Diagnostics;
using System.Numerics;

namespace Lukuteoria
{
	class MyProgram
	{
		public static ulong GCD(ulong a, ulong b)
		{
			while (b != 0)
			{
				ulong temp = b;
				b = a % b;
				a = temp;
			}
			return a;
		}

		public static ulong ModInverse(ulong a, ulong m)
		{
			long aa = (long)a;
			long mm = (long)m;
			long m0 = mm;
			long x0 = 0, x1 = 1;

			if (mm == 1)
				return 0;

			while (aa > 1)
			{
				long q = aa / mm;

				long temp = mm;
				mm = aa % mm;
				aa = temp;

				temp = x0;
				x0 = x1 - q * x0;
				x1 = temp;
			}

			if (x1 < 0)
				x1 += m0;

			return (ulong)x1;
		}

		public static void keys(ulong p, ulong q, ulong e, ref ulong n, ref ulong d)
		{
			//Your code here
			n = p * q;
			ulong phi = (p - 1) * (q - 1);
			if (GCD(phi, e) != 1)
			{
				throw new ArgumentException("e pitää olla yhteisalkuinen phi:n kanssa");
			}
			d = ModInverse(e, phi);
		}

		/*
		static void Main() {
			ulong n=0;
			ulong d=0;
			ulong e=0;

			e=7;
			keys(17, 13, e, ref n, ref d);
			var Kpub=(n, e);
			var Kpriv=(n, d);
			//Console.WriteLine(Kpub);
			//Console.WriteLine(Kpriv); 
    		Trace.Assert(Kpub==(221, 7));
    		Trace.Assert(Kpriv==(221, 55));

			e=3;
			try {
				keys(17, 13, e, ref n, ref d);
				Console.WriteLine("ERROR: syt(13-1, 3)=3, exception not generated!");
				Trace.Assert(false);
			} catch {
				//Console.WriteLine("Got exception, ok...");
				//Test went ok...
			}

			e=17;
			keys(12601, 6043, e, ref n, ref d);
			Kpub=(n, e);
			Kpriv=(n, d);
			//Console.WriteLine(Kpub);
			//Console.WriteLine(Kpriv);
    		Trace.Assert(Kpub==(76147843, 17));
    		Trace.Assert(Kpriv==(76147843, 17912753));
		}
		*/
	}
}
