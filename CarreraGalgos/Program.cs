using System.Globalization;
using System.Text;

namespace CarreraGalgos;

internal static class Program
{
    
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8; // se utiliza para mostrar caracteres especiales como el símbolo de grados en la consola
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("es-AR");

        var catalogo = new CatalogoGalgos();
        MostrarCatalogo(catalogo.GalgosSinClonar);

        if (!SeleccionarParticipantes(catalogo))
            return;

        if (!ConfirmarLargada())
            return;
        
        var carrera = new Carrera(catalogo);
        List<Galgo> resultados = carrera.Ejecutar();

        // La tabla final solo se muestra si el usuario elige la opción S.
        if (ConsultarVerResultados())
            MostrarResultados(resultados);
    }

    // Permite seleccionar manualmente los diez galgos y clonarlos a medida que se eligen
    private static bool SeleccionarParticipantes(CatalogoGalgos catalogo)
    {
        //cuando se eligieron los 10 galgos sa sale del while y devolvemos true
        while (catalogo.GalgosClonados.Count < 10)
        {
            Console.Write($"Galgo {catalogo.GalgosClonados.Count + 1}/10 - Ranking: ");
            string? entrada = Console.ReadLine();

            if (entrada == null)
                return false;

            if (!int.TryParse(entrada, out int ranking))
            {
                Console.WriteLine("Ingresá un número entero.");
                continue;
            }

            string? error = catalogo.ClonarGalgo(ranking);
            Console.WriteLine(error ?? $"Seleccionado: {catalogo.GalgosClonados[^1].Nombre}");
        }

        return true;
    }

    // Espera la confirmación del usuario antes de comenzar la carrera.
    private static bool ConfirmarLargada()
    {
        Console.WriteLine("\nLos 10 galgos están listos. Presioná Enter para largar.");

        if (Console.ReadLine() == null)
            return false;

        if (!Console.IsOutputRedirected)
            Console.Clear();

        return true;
    }

    // Después de terminar la carrera permite ver los resultados o finalizar la simulación.
    private static bool ConsultarVerResultados()
    {
        Console.WriteLine("\nCARRERA FINALIZADA");
        Console.WriteLine("S - Ver resultados finales");
        Console.WriteLine("F - Finalizar simulación");

        while (true)
        {
            Console.Write("\nIngresá una opción (S/F): ");
            string? opcion = Console.ReadLine();

            if (opcion == null)
                return false;

            switch (opcion.Trim().ToUpperInvariant())
            {
                case "S":
                    return true;
                case "F":
                    return false;
                default:
                    Console.WriteLine("Opción incorrecta. Ingresá S o F.");
                    break;
            }
        }
    }

    // Muestra los 20 galgos originales con su nombre, peso y ranking.
    private static void MostrarCatalogo(List<PrototipoGalgo> listaCatalogo)
    {
        Console.WriteLine($"CARRERA DE GALGOS | {Carrera.DistanciaMeta} m");
        Console.WriteLine();
        Console.WriteLine($"{"Ranking",7} | {"Nombre",-14} | {"Peso (kg)",9}");

        foreach (PrototipoGalgo galgo in listaCatalogo)
            Console.WriteLine($"{galgo.Ranking,7} | {galgo.Nombre,-14} | {galgo.PesoKg,9:F1}");

        Console.WriteLine("\nElegí 10 galgos distintos ingresando su ranking.");
    }

    // Muestra el resultado de cada galgo en orden de llegada.
    private static void MostrarResultados(List<Galgo> resultados)
    {
        Console.WriteLine("\nRANKING DE LA CARRERA");
        Console.WriteLine();
        Console.WriteLine($"{"Posición de llegada",19} | {"Nombre del galgo",-16} | {"Ranking inicial",15} | {"Prioridad asignada",-18} | {"Tiempo total (s)",16} | {"Vel. prom. (m/s)",16}");

        foreach (Galgo galgo in resultados)
        {
            Console.WriteLine($"{galgo.PosicionLlegada,19} | {galgo.Nombre,-16} | {galgo.Ranking,15} | {galgo.Prioridad,-18} | {galgo.TiempoTotalSegundos,16:F3} | {galgo.VelocidadPromedio,16:F3}");
        }
    }
}

/*
Análisis final (pendiente de completar con las pruebas de esta versión)

Cómo apliqué Prototype:
PrototipoGalgo es la clase abstracta que contiene el nombre, el peso y el ranking,
y declara el método Clonar(). Galgo es el prototipo concreto que hereda de esa clase
y sobrescribe Clonar(). CatalogoGalgos es el cliente del patrón: cuando selecciono un
galgo por su ranking, busca el prototipo original y llama a Clonar().

El método crea un nuevo Galgo pasando this al constructor de copia privado. Ese
constructor llama a base(original) para copiar el nombre, el peso y el ranking en
PrototipoGalgo. El clon comienza con cero metros recorridos y sin puesto, tiempo ni
velocidad registrados. Luego se agrega a la lista de participantes.

Cada hilo recibe un galgo clonado distinto. Por eso los cambios en los datos de un
participante no modifican los datos de los demás ni los galgos originales del catálogo.

Cómo coordiné la carrera:
Antes de iniciar cada hilo se sortea una prioridad sin tener en cuenta el ranking.
Cada hilo avisa que está preparado disminuyendo el contador y se queda esperando la
señal de largada. Cuando el contador llega a cero, se inicia el cronómetro y se libera
la señal común para que todos puedan empezar a correr.

Durante la carrera se copia el progreso de los diez galgos aproximadamente cada 100 ms.
Se usa el mismo lock para la copia y para actualizar el estado de los galgos, así la consola
no lee datos mientras un hilo los modifica. Cuando un galgo llega a los 2.000 metros,
se guarda su tiempo y su velocidad promedio y se le asigna el siguiente puesto dentro
del lock, evitando puestos repetidos. Se mantiene visible su resultado mientras los demás corren.

Cuando todos tienen un puesto de llegada, Join() espera a que terminen los hilos antes
de devolver los resultados ordenados. El usuario puede decidir si desea ver esos resultados
o finalizar la simulación.

Comparación del ranking inicial, las prioridades y las posiciones de llegada:
Pendiente de realizar seis carreras con los galgos del ranking 1 al 10 y comparar los
resultados obtenidos en esta versión del trabajo final. El ranking no interviene en el
sorteo de prioridades ni en los avances de los galgos.

Análisis de Thread.Priority:
La prioridad es una indicación al sistema operativo para planificar la ejecución de los
hilos. No garantiza que un hilo termine antes que otro. En esta simulación también
intervienen el azar de los avances, los tiempos de espera y la planificación del sistema
operativo. El análisis de si los galgos de mayor prioridad tendieron a llegar antes se
completará a partir de los resultados de las nuevas pruebas.
*/
