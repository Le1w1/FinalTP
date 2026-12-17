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
        MostrarCatalogo(catalogo.GalgosOriginales);

        if (!SeleccionarParticipantes(catalogo))
            return;

        if (!ConfirmarInicioCarrera())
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
        //Cuando se eligieron los 10 galgos sa sale del while y devolvemos true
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

    // solicita la confirmación del usuario antes de iniciar la simulación.
    private static bool ConfirmarInicioCarrera()
    {
        Console.WriteLine("\nLos 10 galgos están seleccionados. Presiona Enter para iniciar la simulacion de la carrera.");
        if (Console.ReadLine() == null)
            return false;
        if (!Console.IsOutputRedirected)
            Console.Clear();
        return true;
    }

    // al terminar la carrera se pueden ver los resultados o se finaliza la simulación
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

    // muestra los 20 galgos originales con su nombre, peso y ranking
    private static void MostrarCatalogo(List<PrototipoGalgo> listaCatalogo)
    {
        Console.WriteLine($"CARRERA DE GALGOS | {2000} m");
        Console.WriteLine();
        Console.WriteLine($"{"Ranking",7} | {"Nombre",-14} | {"Peso (kg)",9}");

        foreach (PrototipoGalgo galgo in listaCatalogo)
            Console.WriteLine($"{galgo.Ranking,7} | {galgo.Nombre,-14} | {galgo.PesoKg,9:F1}");

        Console.WriteLine("\nElegí 10 galgos distintos ingresando su ranking.");
    }

    // muestra el resultado de cada galgo en orden de llegada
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
Análisis final 

## 1. Aplicacion del patron Prototype e independencia de los clones

Para aplicar el patron Prototype, cree una clase abstracta llamada "PrototipoGalgo", en la cual defini los atributos que van a tener 
todos los prototipos del catalogo y el metodo abstracto "Clonar()". Luego, cree la clase concreta "Galgo", que hereda de clase PrototipoGlgo 
e implementa el metodo clonar(). 

Cuando se selecciona un galgo mediante su ranking, se busca el galgo original dentro del catálogo y se realiza una clonacion mediante 
el metodo "Clonar()". Este metodo de la clase "Galgo" utiliza un constructor privado que le pasa a la clase base "PrototipoGalgo" el galgo original 
para copiar los datos y crear un nuevo objeto con los mismos datos del galgo original.

Asi cada galgo que participa en la carrera es un objeto clonado e independiente. Esto permite que cada hilo modifique los atributos de
su propio galgo clonado, como la distancia recorrida, el tiempo total y la posicion de llegada, sin modificar los datos de los galgos originales 
del catalogo ni los de los demás participantes.



## 2. Coordinacion de la largada, actualizacion del progreso y registro de las posiciones de llegada

Para la carrera, cree un hilo para cada galgo participante y le asigne una prioridad de manera aleatoria, sin que influya su ranking inicial.

Para coordinar la largada utilice un CountdownEvent y un ManualResetEventSlim. El countdownEvent funciona como un contador que arranca en 10 
y por cada hilo que este preparado para correr disminuye 1. Mientras esperan a arrancar a correr, los hilos quedan esperando la señal de largada. Una vez que el 
contador llega a cero, se inicia el cronometro y se libera la señal para que todos los galgos puedan comenzar la carrera.

Durante la carrera, cada hilo actualiza la distancia recorrida de su galgo utilizando tiempos de espera y avances aleatorios para que sea mas realista la carrera. 
Por otro lado, el hilo principal del programa obtiene y muestra el progreso de los diez galgos en la consola aproximadamente cada 100 milisegundos ya que tiene que esperar
a que se libere el lock.

Para evitar que varios hilos entren al mismo tiempo a partes críticas como la actualizacion de los datos y asignacion de puesto, utilice el "lock" que garantiza que 
solamente un hilo a la vez pueda acceder a las partes criticas las cuales son protegidas por este lock. 

Para obtener el progreso durante la carrera, realizo una copia de los galgos participantes para que los hilos de los galgos puedan seguir modificando sus datos
mientras el hilo principal muestra las copias en la consola.

Cuando un galgo llega a la meta, se registra su tiempo total, se calcula su velocidad promedio y se le asigna su posicion de llegada mediante
una variable llamada cantidadFinalizados. Esta operacion tambien se realiza dentro del "lock" para evitar que dos galgos reciban la misma posicion.

Finalmente, cuando todos los galgos terminan la carrera, utilizo el metodo "Join()" para asegurarme de que todos los hilos hayan finalizado su ejecución. Una vez que todos
hayan terminado retorno uno lista con las posiciones de llegada de los galgos ordenadas de primero a ultimo.



## 3. Comparacion del ranking inicial, la prioridad sorteada y la posicion de llegada

Al comparar los resultados de varias carreras, pude observar que los galgos obtuvieron diferentes posiciones de llegada independientemente de su ranking 
inicial y que una mayor prioridad no siempre influyo en una mejor posición.

Por ejemplo, en una carrera, Vendaval, que ocupa el tercer puesto del ranking inicial, termino primero con una prioridad BelowNormal. En cambio, Relámpago,
que ocupa el primer puesto del ranking y tenía una prioridad AboveNormal, termino en la ultima posicion.

En otra carrera, Trueno termino primero con una prioridad Lowest y un ranking inicial de 7, a pesar de que había cinco galgos con prioridad Highest. Además, 
Vendaval pasó de terminar primero en la primera carrera a terminar último en la segunda.

A partir de estos resultados, puedo observar que no existe un orden de llegada determinado por el ranking inicial ni por la prioridad asignada.



## 4. Analisis de la influencia de Thread.Priority

Thread.Priority permite establecer la prioridad de un hilo para que el sistema operativo la tenga en cuenta al momento de planificar su ejecución. Sin embargo, esto no 
garantiza que un hilo con mayor prioridad se ejecute siempre antes que uno con menor prioridad.

En nuestra simulación, los hilos pasan gran parte de su ejecución esperando mediante Thread.Sleep(), por lo que durante ese tiempo no pueden aprovechar la prioridad
asignada. Además, tanto los tiempos de espera como los metros recorridos se generan de manera aleatoria en cada iteración.

Otro factor que interviene es el acceso a las secciones críticas protegidas por el lock, ya que un hilo con mayor prioridad también puede tener que esperar a que otro hilo libere el bloqueo.

Por estos motivos, la influencia de Thread.Priority sobre los resultados de la carrera esta limitada por otros factores que intervienen en la simulacion. Para 
analizar su influencia de manera mas precisa, seria necesario realizar pruebas eliminando estos factores aleatorios y utilizando la misma carga de procesamiento para cada hilos.

*/
