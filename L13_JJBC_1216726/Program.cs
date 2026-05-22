using System;
class Program
{
	static void Main()
	{
		//EJERCICIO 1 - Conceptos Clave
		Console.ForegroundColor = ConsoleColor.DarkCyan;
		Console.WriteLine("======== Ejercicio 1 ========\n");
		Console.ForegroundColor = ConsoleColor.White;

		Console.WriteLine("Clase: Plantilla o molde que define la estructura y comportamiento de un objeto.");
		Console.WriteLine("Objeto: Instancia especifica de una clase que existe en memoria.");
		Console.WriteLine("Atributo: Variable que representa las caracteristicas o datos de un objeto.");
		Console.WriteLine("Metodo: Funcion que define las acciones o comportamientos que un objeto puede realizar.");
		Console.WriteLine("Constructor de Clase: Metodo especial que se ejecuta al crear un objeto para inicializar sus atributos.");
		Console.WriteLine("Programacion orientada a Objetos: Paradigma de programacion basado en la creacion de clases y objetos para modelar la realidad.");
		Console.WriteLine("Abstraccion: Proceso de identificar las caracteristicas esenciales de un objeto y ocultar los detalles complejos innecesarios.");

		Console.ForegroundColor = ConsoleColor.Green;
		Console.WriteLine("\nPresione ENTER para continuar\n");
		Console.ReadLine();
		Console.Clear();
		Console.ForegroundColor = ConsoleColor.White;

		//EJERCICIO 2 - Asignación de atributos y métodos
		Console.ForegroundColor = ConsoleColor.DarkCyan;
		Console.WriteLine("======== Ejercicio 2 ========\n");
		Console.ForegroundColor = ConsoleColor.White;

		Console.WriteLine("-- Sistema de biblioteca universitario --");
		Console.WriteLine("Clase: Libro");
		Console.WriteLine("Atributos: string titulo, string autor, bool alquilado");
		Console.WriteLine("Metodos: Alquilar(), Devolver(), Buscar()\n");

		Console.WriteLine("-- Sistema de hotel --");
		Console.WriteLine("Clase: HabitacionHotel");
		Console.WriteLine("Atributos: int numero, string tipo, double precioNoche, bool disponible");
		Console.WriteLine("Metodos: Reservar(), Liberar(), MostrarInfo()\n");

		Console.WriteLine("-- Sistema de parqueo --");
		Console.WriteLine("Clase: Vehiculo");
		Console.WriteLine("Atributos: string placa, string marca, DateTime horaIngreso");
		Console.WriteLine("Metodos: Ingresar(), Salir()");
		Console.WriteLine("Clase: Estacionamiento");
		Console.WriteLine("Atributos: int capacidadMaxima, int espaciosOcupados, double tarifaHora");
		Console.WriteLine("Metodos: RegistrarIngreso(), RegistrarSalida(), CalcularTicket()\n");

		Console.WriteLine("-- Portal academico universitario --");
		Console.WriteLine("Clase: Estudiante");
		Console.WriteLine("Atributos: int carne, string nombre, double saldo");
		Console.WriteLine("Metodos: Inscribirse(), PagarGasto()");
		Console.WriteLine("Clase: Curso");
		Console.WriteLine("Atributos: string codigo, string nombre, int cupoMaximo");
		Console.WriteLine("Metodos: AsignarEstudiante(), CalcularLogistica()");

		Console.ForegroundColor = ConsoleColor.Green;
		Console.WriteLine("\nPresione ENTER para continuar\n");
		Console.ReadLine();
		Console.Clear();
		Console.ForegroundColor = ConsoleColor.White;

		//EJERCICIO 3 - Creación Conceptual de clases
		Console.ForegroundColor = ConsoleColor.DarkCyan;
		Console.WriteLine("======== Ejercicio 3 ========\n");
		Console.ForegroundColor = ConsoleColor.White;

		Console.WriteLine("-- Inciso 1: Zoológico --");
		Console.WriteLine("Clase: Zoologico");
		Console.WriteLine("Atributos: string nombre, string pais");
		Console.WriteLine("Metodos: SeleccionarZoológico(), ListarAnimales()");
		Console.WriteLine("Clase: Animal");
		Console.WriteLine("Atributos: string nombre, string caracteristicasFisicas, string clasificacionAlimenticia, string dieta, DateTime ultimaFechaAlimentacion");
		Console.WriteLine("Metodos: MostrarCaracteristicas(), Alimentar()\n");

		Console.WriteLine("-- Inciso 2: Salas de Cine --");
		Console.WriteLine("Clase: Pelicula");
		Console.WriteLine("Atributos: string titulo, string sinopsis, string avance, int duracion");
		Console.WriteLine("Metodos: MostrarSinopsis(), ReproducirAvance()");
		Console.WriteLine("Clase: Sala");
		Console.WriteLine("Atributos: int numeroSala, int asientosDisponibles, int capacidadMaxima, string[] horarios");
		Console.WriteLine("Metodos: ConsultarHorarios(), ComprarBoleto(), MostrarInfo()\n");

		Console.WriteLine("-- Inciso 3: Sede de Gimnasio --");
		Console.WriteLine("Clase: Membresia");
		Console.WriteLine("Atributos: string tipo, double precio, bool accesoMultipleSedes");
		Console.WriteLine("Metodos: CambiarTipo()");
		Console.WriteLine("Clase: Sede");
		Console.WriteLine("Atributos: string ubicacion, int capacidadMaxima, int afluenciaActual");
		Console.WriteLine("Metodos: RegistrarIngreso(), RegistrarSalida(), VerificarCapacidad()");
		Console.WriteLine("Clase: Afiliado");
		Console.WriteLine("Atributos: string nombre, Membresia membresiaActual, Sede sedeActual");
		Console.WriteLine("Metodos: Entrenar(), CambiarSede()\n");

		Console.WriteLine("-- Inciso 4: Torneo de Futbol --");
		Console.WriteLine("Clase: Jugador");
		Console.WriteLine("Atributos: int numero, string posicion, bool cuotaPagada, int tarjetasRojas, bool esCapitan, bool lesionado");
		Console.WriteLine("Metodos: PagarCuota(), RecibirTarjetaRoja(), AsignarComoCapitan()");
		Console.WriteLine("Clase: Equipo");
		Console.WriteLine("Atributos: string nombre, List<Jugador> jugadores, int partidosNoPresentados, int golesFavor, int golesEnContra");
		Console.WriteLine("Metodos: RegistrarJugador(), VerificarMinimoJugadores(), DesignarNuevoCapitan(), DescalificarEquipo(), CalcularDiferenciaGoles()");
		Console.WriteLine("Clase: Torneo");
		Console.WriteLine("Atributos: List<Equipo> equipos");
		Console.WriteLine("Metodos: DeterminarGanador(), DeterminarMasGoles()");

		Console.ForegroundColor = ConsoleColor.Green;
		Console.WriteLine("\nPresione ENTER para continuar\n");
		Console.ReadLine();
		Console.Clear();
		Console.ForegroundColor = ConsoleColor.White;
	}
}