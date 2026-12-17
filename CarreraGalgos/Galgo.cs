namespace CarreraGalgos;

// Clase para representar al galgo y sus estadísticas de la carrera.
// Hereda de PrototipoGalgo para conservar los datos comunes y definir su clonación.
public class Galgo : PrototipoGalgo
{
    // Estos datos se van actualizando durante la carrera.
    public int DistanciaRecorrida { get; set; }
    public ThreadPriority Prioridad { get; set; } 
    public int? PosicionLlegada { get; set; }
    public double? TiempoTotalSegundos { get; set; }
    public double? VelocidadPromedio { get; set; }

    // Constructor para el galgo original del catálogo
    public Galgo(string nombre, decimal pesoKg, int ranking) : base(nombre, pesoKg, ranking)
    {    }

    // Constructor que le pasa a la clase base el galgo original para clonar sus datos.
    private Galgo(Galgo original) : base(original)
    {    }

    public override PrototipoGalgo Clonar()
    {
        return new Galgo(this); //se le pasa al constructor el galgo original para copiar sus datos
    }
}
