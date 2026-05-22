using System;

namespace MyApp
{
	internal class Program
	{
		static void Main(string[] args)
		{
			double capital = 1000;
			double tasa = 0.05;
			double intereses = 0;
			double abonos = 0;

			for (int mes = 1; mes <= 12 && capital > 0; mes++)
			{
				intereses = capital * tasa;

				double cuota = 100;

				abonos = abonos + cuota;

				capital = capital - (cuota - intereses);

				Console.WriteLine("Mes " + mes + " - Capital restante: " + capital);
			}

			Console.WriteLine("Fin del programa. Presiona una tecla para salir...");
			Console.ReadKey();
		}
	}
}