namespace CarreraGalgos;

// Clase abstracta que contiene los datos comunes del prototipo y define el método de clonación.
public abstract class PrototipoGalgo
{
    public int Ranking { get; }
    public string Nombre { get; }
    public decimal PesoKg { get; }

    // Constructor para crear el prototipo original del catálogo.
    protected PrototipoGalgo(string nombre, decimal pesoKg, int ranking)
    {
        Nombre = nombre;
        PesoKg = pesoKg;
        Ranking = ranking;
    }

    // Constructor de copia: conserva los datos del prototipo original.
    protected PrototipoGalgo(PrototipoGalgo original)
    {
        Ranking = original.Ranking;
        Nombre = original.Nombre;
        PesoKg = original.PesoKg;
    }

    // Cada clase concreta define cómo clonarse.
    public abstract PrototipoGalgo Clonar();
}
