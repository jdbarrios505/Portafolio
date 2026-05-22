using System;

namespace Tarea1
{
	class Program
	{
		static void Main()
		{
			// Credenciales (Tu estilo)
			string name = "Julián Barrios";
			int carne = 1216726;
			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine("Nombre: " + name + "\nCarné: " + carne);
			Console.ForegroundColor = ConsoleColor.White;
			Console.WriteLine("\nPresione ENTER para comenzar");
			Console.ReadLine();

			bool repetir = true;

			while (repetir)
			{
				Console.Clear();
				Console.ForegroundColor = ConsoleColor.DarkCyan;
				Console.WriteLine("=================================");
				Console.WriteLine("            Tarea 1             ");
				Console.WriteLine("=================================");
				Console.ForegroundColor = ConsoleColor.White;
				Console.WriteLine("1. Operaciones Matemáticas");
				Console.WriteLine("2. Detección de Hiatos");
				Console.WriteLine("3. Selector de Colores");
				Console.WriteLine("4. Salir del sistema");
				Console.Write("\nSeleccione una opción: ");
				string opcion = Console.ReadLine();

				switch (opcion)
				{
					case "1":
						Console.Clear();
						EjercicioMatematicas();
						Pausa();
						break;
					case "2":
						Console.Clear();
						EjercicioVocales();
						Pausa();
						break;
					case "3":
						Console.Clear();
						EjercicioArreglos();
						Pausa();
						break;
					case "4":
						repetir = false;
						break;
					default:
						Console.ForegroundColor = ConsoleColor.Red;
						Console.WriteLine("\nOpción ingresada no válida.");
						Console.ForegroundColor = ConsoleColor.White;
						Console.ReadLine();
						break;
				}
			}
		}

		static void EjercicioMatematicas()
		{
			Console.WriteLine("--- PROBLEMA 01: CÁLCULOS ---");
			Console.Write("Ingrese un número real: ");

			try
			{
				double valor = Convert.ToDouble(Console.ReadLine());

				Console.ForegroundColor = ConsoleColor.Cyan;

				if (valor < 0)
				{
					Console.WriteLine("Aviso: No existe raíz real de negativos.");
				}
				else
				{
					Console.WriteLine("La raíz cuadrada es: " + Math.Sqrt(valor));
				}

				Console.WriteLine("El número al cuadrado es: " + Math.Pow(valor, 2));
				Console.ForegroundColor = ConsoleColor.White;
			}
			catch (FormatException)
			{
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine("Error: El dato ingresado no es un número válido.");
				Console.ForegroundColor = ConsoleColor.White;
			}
		}

		static void EjercicioVocales()
		{
			Console.WriteLine("--- PROBLEMA 02: VOCALES ---");
			Console.Write("Ingrese una palabra para analizar: ");

			try
			{
				string texto = Console.ReadLine();

				if (string.IsNullOrEmpty(texto)) throw new NullReferenceException();

				string textoMinusculas = texto.ToLower();
				bool esHiato = false;

				for (int i = 0; i < textoMinusculas.Length - 1; i++)
				{
					char letraA = textoMinusculas[i];
					char letraB = textoMinusculas[i + 1];

					if (EsAbierta(letraA) && EsAbierta(letraB)) esHiato = true;
					else if (EsAbierta(letraA) && EsCerradaT(letraB)) esHiato = true;
					else if (EsCerradaT(letraA) && EsAbierta(letraB)) esHiato = true;
					else if (letraA == letraB && "aeiou".Contains(letraA.ToString())) esHiato = true;

					if (esHiato) break;
				}

				Console.ForegroundColor = ConsoleColor.Cyan;
				Console.WriteLine("\n¿Contiene hiato? " + esHiato);
				Console.ForegroundColor = ConsoleColor.White;
			}
			catch (NullReferenceException)
			{
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine("Aviso: El campo de texto no puede estar vacío.");
				Console.ForegroundColor = ConsoleColor.White;
			}
		}

		static void EjercicioArreglos()
		{
			Console.WriteLine("--- PROBLEMA 03: COLORES ---");

			string[] colores = { "Rojo", "Azul", "Amarillo", "Verde", "Blanco", "Violeta", "Naranja" };
			Console.Write("Ingrese un índice numérico (0-9): ");

			try
			{
				int indice = Convert.ToInt32(Console.ReadLine());

				if (indice < 0 || indice > 9)
				{
					Console.ForegroundColor = ConsoleColor.Yellow;
					Console.WriteLine("Aviso: El número está fuera del rango permitido (0-9).");
					Console.ForegroundColor = ConsoleColor.White;
				}
				else
				{
					Console.WriteLine("El color correspondiente es: " + colores[indice]);
				}
			}
			catch (FormatException)
			{
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine("Aviso: Debe ingresar un valor numérico entero.");
				Console.ForegroundColor = ConsoleColor.White;
			}
			catch (IndexOutOfRangeException)
			{
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine("Aviso: Esa posición no existe en la lista de colores.");
				Console.ForegroundColor = ConsoleColor.White;
			}
		}

		static bool EsAbierta(char c)
		{
			return "aeoáéó".Contains(c.ToString());
		}

		static bool EsCerradaT(char c)
		{
			return "íú".Contains(c.ToString());
		}

		static void Pausa()
		{
			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine("\nPresione ENTER para continuar...");
			Console.ForegroundColor = ConsoleColor.White;
			Console.ReadLine();
		}
	}
}