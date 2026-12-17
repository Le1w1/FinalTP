namespace CarreraGalgos;

// Clase abstracta que contiene los datos comunes del prototipo y define el método de clonación.
public abstract class PrototipoGalgo
{
    public int Ranking { get; }
    public string Nombre { get; }
    public decimal PesoKg { get; }
    
    public abstract PrototipoGalgo Clonar();

    // son constructores protected porque solo las clases que heredan de PrototipoGalgo pueden acceder a ellos.
    
    // este el constructor para crear el galgo original del catálogo
    protected PrototipoGalgo(string nombre, decimal pesoKg, int ranking)
    {
        Nombre = nombre;
        PesoKg = pesoKg;
        Ranking = ranking;
    }




    // este constructor recibe por parametro el galgo original para inicializar sus datos en el nuevo Galgo clonado
    protected PrototipoGalgo(PrototipoGalgo original)
    {
        Ranking = original.Ranking;
        Nombre = original.Nombre;
        PesoKg = original.PesoKg;
    }
}
