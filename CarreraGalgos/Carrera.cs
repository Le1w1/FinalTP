using System.Diagnostics;
using System.Text;

namespace CarreraGalgos;

// Clase encargada de coordinar los hilos, la largada y el progreso de la carrera
public class Carrera
{
    public const int DistanciaMeta = 2000;

    private readonly ThreadPriority[] prioridades = Enum.GetValues<ThreadPriority>(); // se crea una lista de prioridades para asignarlas aleatoriamente a cada galgo
    private readonly List<Galgo> participantesClonados;
    private readonly object bloqueoCarrera = new(); 
    private readonly Stopwatch cronometro = new();
    private int cantidadFinalizados;

    public Carrera(CatalogoGalgos catalogo)
    {
        participantesClonados = catalogo.GalgosClonados;

        if (participantesClonados.Count != 10)
            throw new ArgumentException("Se necesitan 10 participantes.");
    }

    // Crea un hilo para cada galgo, asigna la priorirdad a cada uno, sincroniza la largada y muestra el progreso
    // Cuando termina la carrera devuelve los resultados ordenados por llegada
    public List<Galgo> Ejecutar()
    {
        var contador = new CountdownEvent(participantesClonados.Count);        // El contador comienza en 10 y cada hilo le descuenta uno cuando esta preparado
        var señalLargada = new ManualResetEventSlim(false);        // La señal comienza cerrada, los hilos esperan hasta que se de la largada para salir
        var hilos = new List<Thread>();       

        try
        {
            foreach (Galgo galgo in participantesClonados)
            {
                galgo.Prioridad = prioridades[Random.Shared.Next(prioridades.Length)];      // Se sortea una prioridad para cada galgo sin tener en cuenta su ranking

                // Cada hilo recibe su propio galgo clonado para correr
                var hilo = new Thread(() =>
                {
                    contador.Signal(); // se resta 1 al contador indicando que el hilo ya esta listo para largar, cuando llega a cero el hilo principal da la señal de largada
                    señalLargada.Wait(); // Espera la señal de largada.

                    if (cronometro.IsRunning)
                    {
                        Correr(galgo);
                    }
                });

                hilo.Priority = galgo.Prioridad;
                hilo.Start(); // El hilo ejecuta su bloque y queda esperando la largada
                hilos.Add(hilo);// Se guarda el hilo en la lista para poder esperar a que todos los galgos terminen su carrera antes de finalizar la carrera
            }
            contador.Wait();    // El hilo principal espera a que el contador llegue a cero, cuando llega a cero se inicia el cronometro
            cronometro.Start(); // Se empieza a medir el tiempo desde la largada común
            señalLargada.Set(); // Se da la señal de largada, todos los hilos comienzan a correr al mismo tiempo

            while (true)
            {
                var progreso = ObtenerProgreso();  // Se copian los estados de los galgos para mostrarlos en la consola
                MostrarProgreso(progreso);

                if (progreso.All(g => g.PosicionLlegada.HasValue))  // cuando terminan todos los galgos, se ordena la lista por posición de llegada y se devuelve como resultado de la carrera
                {
                    return progreso.OrderBy(g => g.PosicionLlegada).ToList();
                }
                Thread.Sleep(100); // Se actualiza el tablero cada 100 ms
            }
        }
        finally // el finally lo usamos por si ocurre un error antes de la largada, para que los hilos no queden bloqueados esperando la señal de largada y se liberen correctamente
        {
            señalLargada.Set(); // Si hubo un error antes de largar, libera los hilos en espera

            foreach (Thread hilo in hilos)
                hilo.Join(); // Espera a que termine cada hilo antes de salir del método

            cronometro.Stop();
        }
    }

    // Cada hilo ejecuta este método para actualizar el avance de su galgo
    private void Correr(Galgo galgo)
    {
        while (true)
        {
            // Se usan tiempos de espera y avances aleatorios para que simule una corrida realista
            Thread.Sleep(Random.Shared.Next(55, 96));
            int metros = Random.Shared.Next(20, 51);
          
            // Thread.Sleep(Random.Shared.Next(180, 221));      //Para que sea la simulacion con tiempos reales, usar estas dos lineas
            //  int metros = Random.Shared.Next(2, 6);
          
            // Solo un hilo a la vez puede actualizar los datos o asignar un puesto
            lock (bloqueoCarrera)
            {
                galgo.DistanciaRecorrida = Math.Min(DistanciaMeta, galgo.DistanciaRecorrida + metros);

                //si el galgo termino la carrera, se guardan los datos
                if (galgo.DistanciaRecorrida == DistanciaMeta)
                {
                    double tiempo = cronometro.Elapsed.TotalSeconds;
                    galgo.TiempoTotalSegundos = tiempo;
                    galgo.VelocidadPromedio = DistanciaMeta / tiempo;
                    galgo.PosicionLlegada = ++cantidadFinalizados;
                    return;
                }
            }
        }
    }

    // Copia el estado de los diez galgos para poder mostrarlo sin mantener el lock al escribir
    private List<Galgo> ObtenerProgreso()
    {
        // Se usa el mismo lock de Correr() para no leer datos mientras otro hilo los modifica
        lock (bloqueoCarrera)
        {
            var progreso = new List<Galgo>();

            foreach (Galgo galgo in participantesClonados)
            {
                Galgo copia = (Galgo)galgo.Clonar();
                copia.DistanciaRecorrida = galgo.DistanciaRecorrida;
                copia.Prioridad = galgo.Prioridad;
                copia.PosicionLlegada = galgo.PosicionLlegada;
                copia.TiempoTotalSegundos = galgo.TiempoTotalSegundos;
                copia.VelocidadPromedio = galgo.VelocidadPromedio;
                progreso.Add(copia);
            }

            return progreso;
        }
    }

    // Muestra el ranking inicial, el nombre, la distancia y el progreso de cada galgo
    private void MostrarProgreso(List<Galgo> progreso)
    {
        if (!Console.IsOutputRedirected)
            Console.SetCursorPosition(0, 0);

        var tablero = new StringBuilder();
        tablero.AppendLine($"ESTADO DE LA CARRERA | {DistanciaMeta} m");
        tablero.AppendLine();
        tablero.AppendLine($"{"Ranking",7} | {"Nombre del galgo",-16} | {"Progreso",-26} | {"Distancia",10} | Estado");

        foreach (Galgo galgo in progreso)
        {
            int completos = 24 * galgo.DistanciaRecorrida / DistanciaMeta;
            string barra = new string('#', completos) + new string('-', 24 - completos);

            string estado = "Corriendo";

            if (galgo.PosicionLlegada.HasValue)
                estado = $"Finalizado ({galgo.PosicionLlegada}°)";

            tablero.AppendLine($"{galgo.Ranking,7} | {galgo.Nombre,-16} | [{barra}] | {galgo.DistanciaRecorrida,8} m | {estado,-18}");
        }
        Console.Write(tablero.ToString());
    }
}
