namespace CarreraGalgos;

// clase que contiene los galgos originales y los clones que van a participar en la carrera
public class CatalogoGalgos
{
    //lista de los galgos originales del tipo PrototipoGalgo que solo contiene los galgos con sus atributos que no se van a modificar
    public List<PrototipoGalgo> GalgosOriginales { get; } = new()
    {
        new Galgo("Relámpago", 31.8m, 1),
        new Galgo("Centella", 28.4m, 2),
        new Galgo("Vendaval", 32.2m, 3),
        new Galgo("Flecha", 27.9m, 4),
        new Galgo("Huracán", 33.1m, 5),
        new Galgo("Sombra", 29.6m, 6),
        new Galgo("Trueno", 34.0m, 7),
        new Galgo("Brisa", 26.8m, 8),
        new Galgo("Cometa", 30.5m, 9),
        new Galgo("Rayo", 31.2m, 10),
        new Galgo("Aurora", 28.1m, 11),
        new Galgo("Vértigo", 32.6m, 12),
        new Galgo("Eclipse", 30.9m, 13),
        new Galgo("Tormenta", 29.3m, 14),
        new Galgo("Fénix", 33.4m, 15),
        new Galgo("Niebla", 27.5m, 16),
        new Galgo("Zafiro", 30.1m, 17),
        new Galgo("Ícaro", 31.6m, 18),
        new Galgo("Duna", 26.9m, 19),
        new Galgo("Meteoro", 32.0m, 20)
    };

    //lista de galgos clonados del tipo Galgo para poder acceder a los atributos que se van a ir actualizando durante la carrera.
    public List<Galgo> GalgosClonados { get; } = new();


    // busca el galgo orginial por su ranking, verifica que no esta repetido y lo clona. Si todo anduvo bien devuelve null, sino devuelve un mensaje de error.
    public string? ClonarGalgo(int ranking)
    {
        PrototipoGalgo? prototipo = GalgosOriginales.FirstOrDefault(g => g.Ranking == ranking); //se obtiene un galgo original de la lista de GalgosOriginales del tipo Galgo

        if (prototipo == null)
            return "El ranking debe corresponder a un galgo del catálogo.";

        if (GalgosClonados.Any(g => g.Ranking == ranking))
            return "Ese galgo ya fue seleccionado.";

        //el prototipo es tipo Galgo, por lo que se ejecuta el clonar sobreescrito en la clase Galgo, devolviendo un objeto PrototipoGalgo que se lo castea a Galgo para
        //poder acceder a sus propiedades específicos y poder guardarlo en la lista de GalgosClonados
        var clon = (Galgo)prototipo.Clonar();
        GalgosClonados.Add(clon);
        return null;
    }
}
