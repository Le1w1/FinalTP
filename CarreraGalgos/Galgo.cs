namespace CarreraGalgos;

// Clase para representar al galgo y sus estadísticas de la carrera.
// Hereda de PrototipoGalgo para conservar los datos comunes y definir su clonación.
public class Galgo : PrototipoGalgo
{
    // Estos datos se van actualizando durante la carrera.
    public int DistanciaRecorrida { get; set; }
    public ThreadPriority Prioridad { get; set; } = ThreadPriority.Normal;
    public int? PosicionLlegada { get; set; }
    public double? TiempoTotalSegundos { get; set; }
    public double? VelocidadPromedio { get; set; }

    // Constructor para crear el galgo original del catálogo.
    public Galgo(string nombre, decimal pesoKg, int ranking)
        : base(nombre, pesoKg, ranking)
    {
    }

    // Constructor de copia: conserva los datos del original.
    // Los datos de la carrera se inicializan con sus valores iniciales.
    private Galgo(Galgo original) : base(original)
    {
    }

    // Se crea un nuevo galgo pasando el galgo actual al constructor de copia.
    public override PrototipoGalgo Clonar()
    {
        return new Galgo(this);
    }
}
