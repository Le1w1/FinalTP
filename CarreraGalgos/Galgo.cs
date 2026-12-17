namespace CarreraGalgos;

// Clase para representar al galgo y sus estadísticas de la carrera.
// Implementa la interfaz IPrototype para poder clonarlo.
public class Galgo : IPrototype
{
    // Estos datos son los que se usan en el catálogo.
    public int Ranking { get; }
    public string Nombre { get; }
    public decimal PesoKg { get; }

    // Estos datos se van actualizando durante la carrera.
    public int DistanciaRecorrida { get; set; }
    public ThreadPriority Prioridad { get; set; } = ThreadPriority.Normal;
    public int? PosicionLlegada { get; set; }
    public double? TiempoTotalSegundos { get; set; }
    public double? VelocidadPromedio { get; set; }

    // Constructor para crear el galgo original del catálogo.
    public Galgo(string nombre, decimal pesoKg, int ranking)
    {
        Nombre = nombre;
        PesoKg = pesoKg;
        Ranking = ranking;
    }

    // Constructor de copia: conserva los datos del original.
    // Los datos de la carrera se inicializan con sus valores iniciales.
    private Galgo(Galgo original)
    {
        Ranking = original.Ranking;
        Nombre = original.Nombre;
        PesoKg = original.PesoKg;
    }

    // Se crea un nuevo galgo pasando el galgo actual al constructor de copia.
    public Galgo Clonar()
    {
        return new Galgo(this);
    }
}
