using System;
using static System.Runtime.InteropServices.JavaScript.JSType;
class Program
{
	static void Main()
	{
		//Credenciales
		string name = "Julián Barrios";
		int carne = 1216726;
		Console.WriteLine("Nombre: " + name + "\nCarné: " + carne);
		Console.ForegroundColor = ConsoleColor.Green;
		Console.WriteLine("\n" + "\nPresione ENTER para comenzar");
		Console.ForegroundColor = ConsoleColor.White;
		Console.ReadLine();

		//Problema No.01
		Console.WriteLine("Problema No.01");
		int i = 1;
		while (i <= 20)
		{
			if (i % 2 == 0)
			{
				Console.ForegroundColor = ConsoleColor.Cyan;
			}
			else
			{
				Console.ForegroundColor = ConsoleColor.Green;
			}
			Console.Write(" " + i);
			i++;
		}
		Console.ForegroundColor = ConsoleColor.Blue;
		Console.WriteLine("\n" + "\nPresione ENTER para continuar");
		Console.ForegroundColor = ConsoleColor.White;
		Console.ReadLine();

		//Problema No.02
		Console.WriteLine("Problema No.02");
		bool valid = false;
		int num;
		//este while es solo para mantener en bucle hasta que se ingrese un valor valido
		while (!valid)
		{
			Console.WriteLine("Ingrese un numero natural mayor que 0");
			string entrada = Console.ReadLine();
			//Esto verifica que se haya ingresado unn numero valido
			valid = int.TryParse(entrada, out num);
			if (num > 0 && valid)
			{
				//Codigo principal
				int div = 1;
				Console.WriteLine("\nLos divisores son:");
				do
				{
					if (num % div == 0)
					{
						Console.Write(" " + div);
					} div++;
				} while (div <= num);
			}
			else
			{
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine("\nNo ingreso un numero valido, intentelo denuevo\n");
				Console.ForegroundColor = ConsoleColor.White;
			}
		}
		Console.ForegroundColor = ConsoleColor.Blue;
		Console.WriteLine("\n" + "\nPresione ENTER para continuar");
		Console.ForegroundColor = ConsoleColor.White;
		Console.ReadLine();

		//Problema No.03
		Console.WriteLine("Problema No.03");
		bool valido = false;
		int n;
		while (!valido)
		{
			Console.WriteLine("Ingrese un número entero para la cantidad de elementos");
			string entry = Console.ReadLine();
			valido = int.TryParse(entry, out n);
			if (valid & n >= 0)
			{
				Console.WriteLine($"\nLos primeros {n} elementos de la serie Fibonacci son:");

				int a = 0;
				int b = 1; 

				for (int e = 0; e < n; e++)
				{
					Console.Write(a + " ");
					int temporal = a + b;
					a = b;
					b = temporal;
				}
			}
			else
			{
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine("\nNo ingreso un numero valido, intentelo denuevo\n");
				Console.ForegroundColor = ConsoleColor.White;
			}
		}
		Console.ForegroundColor = ConsoleColor.Blue;
		Console.WriteLine("\n" + "\nPresione ENTER para continuar");
		Console.ForegroundColor = ConsoleColor.White;
		Console.ReadLine();

		//Problema No.04
		Console.WriteLine("Problema No.04");
		Console.WriteLine("Tablas de multiplicar del 1 al 12");

		int t = 1;
		while (t <= 12)
		{
			Console.WriteLine("\nTabla del " + t);
				for (int x = 1; x <= 10; x++)
			{
				Console.WriteLine(t + " x " + x + " = " + t*x);
			}
			t++;
		}
		Console.ForegroundColor = ConsoleColor.Green;
		Console.WriteLine("\n" + "\nPresione ENTER para finalizar");
		Console.ForegroundColor = ConsoleColor.White;
		Console.ReadLine();
	}
}