namespace CarreraGalgos;

// clase concreta para representar al galgo y sus estadísticas de la carrera.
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





    // Constructor que le pasa a la clase base el galgo original por parametro asi le asigna los valores al galgo clonado.
    private Galgo(Galgo original) : base(original)
    {
        DistanciaRecorrida = 0;
        Prioridad = ThreadPriority.Lowest;
        PosicionLlegada = null;
        TiempoTotalSegundos = 0;
        VelocidadPromedio = 0;
    }

    public override PrototipoGalgo Clonar()
    {
        // se crea un galgo que sera el clonado
        // el this hace referencia al galgo original que se esta clonando, se lo pasa como parametro al constructor privado para que copie sus datos al galgo nuevo clonado
        return new Galgo(this); 
    }
}
