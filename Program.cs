using System;

// Clase Personal
class Personal
{
    public int Id { get; set; }
    public string Nombre { get; set; } =  "";
    public string Grado { get; set; } =  "";
    public void MostrarDatos()
    {
        Console.WriteLine($"ID: {Id} - Nombre: {Nombre} -  Grado: {Grado}");
    }
}

// Clase Equipo
class Equipo
{
    public int Id { get; set; }
    public string Tipo { get; set; } =  "";
    public string Marca { get; set; } =  "";
    public string Estado { get; set; } =  "";

    public void MostrarEquipo()
    {
        Console.WriteLine($"ID: {Id} - Tipo: {Tipo} - Marca: {Marca} - Estado: {Estado}");
    }
}

// Clase Asignacion
class Asignacion
{
    public int Id { get; set; }
    public Personal Persona { get; set; }
    public Equipo Equipo { get; set; }
    public DateTime Fecha { get; set; }

    public void MostrarAsignacion()
    {
        Console.WriteLine("=== ASIGNACIÓN ===");
        Persona.MostrarDatos();
        Equipo.MostrarEquipo();
        Console.WriteLine($"Fecha: {Fecha.ToShortDateString()}");
    }
}

// Programa principal
class Program
{
    static void Main(string[] args)
    {
        // Crear personal
        Personal p1 = new Personal
        {
            Id = 1,
            Nombre = "Rodrigo",
            Grado = "Cabo"
        };
        Personal p2 = new Personal
        {
            Id = 2,
            Nombre = "María",
            Grado = "Soldado"
        }; 


        // Crear equipo
        Equipo e1 = new Equipo
        {
            Id = 101,
            Tipo = "Notebook",
            Marca = "HP",
            Estado = "Disponible"
        };

        Equipo e2 = new Equipo
        {
            Id = 102,
            Tipo = "Notebook",
            Marca = "Lenovo",
            Estado = "En reparación"
        };

        // Crear asignación
        Asignacion a1 = new Asignacion
        {
            Id = 1,
            Persona = p1,
            Equipo = e1,
            Fecha = DateTime.Now
        };

        Asignacion a2 = new Asignacion
        {
            Id = 2,
            Persona = p2,
            Equipo = e2,
            Fecha = DateTime.Now
        };


        // Mostrar datos
        a1.MostrarAsignacion();
        a2.MostrarAsignacion();
    }
}