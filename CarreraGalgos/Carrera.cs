using System.Diagnostics;
using System.Text;

namespace CarreraGalgos;

// clase encargada de coordinar los hilos, la largada y el progreso de la carrera
public class Carrera
{
    private readonly ThreadPriority[] prioridades = Enum.GetValues<ThreadPriority>(); // array de prioridades donde cada indice tiene una prioridad asignada
    private readonly List<Galgo> participantesClonados;
    private readonly object bloqueoCarrera = new(); // se utiliza para sincronizar el acceso a los datos de los galgos y evitar el ingreso a secciones criticas de varios hilos al mismo tiempo
    private readonly Stopwatch cronometro = new();
    private int cantidadFinalizados;
    public Carrera(CatalogoGalgos catalogo) => participantesClonados = catalogo.GalgosClonados;
    

    // Crea un hilo para cada galgo, asigna la priorirdad a cada uno, sincroniza la largada y muestra el progreso
    // Cuando termina la carrera devuelve los resultados ordenados por llegada
    public List<Galgo> Ejecutar()
    {
        //el contador permite saber cuando todos los hilos estan preparados, y la señal de largada permite controlar cuando pueden comenzar a correr.
        var contador = new CountdownEvent(participantesClonados.Count);        // El contador comienza en 10 y cada hilo le descuenta 1 cuando esta preparado
        var señalLargada = new ManualResetEventSlim(false);        // La señal comienza cerrada, los hilos esperan hasta el contador llegue a 0, ahi se da la largada para salir
        var hilos = new List<Thread>();       

        try
        {
            foreach (Galgo galgo in participantesClonados)
            {
                galgo.Prioridad = prioridades[Random.Shared.Next(prioridades.Length)]; // Se elige una prioridad aleatoria para cada galgo

                var hilo = new Thread(() =>
                {
                    contador.Signal(); // se resta 1 al contador indicando que el hilo ya esta listo para largar, cuando llega a cero el hilo principal da la señal de largada
                    señalLargada.Wait(); // espera la señal de largada

                    if (cronometro.IsRunning)
                    {
                        Correr(galgo);  // a cada hilo se le asigna un galgo clonado para correr
                    }
                });

                hilo.Priority = galgo.Prioridad;
                hilo.Start(); // el hilo ejecuta su bloque y queda esperando la largada
                hilos.Add(hilo);// se guarda el hilo en la lista para poder esperar a que todos los galgos terminen su carrera antes de finalizar la carrera
            }
            contador.Wait();    // el hilo principal espera a que el contador llegue a cero, cuando llega a cero se inicia el cronometro
            cronometro.Start(); // se empieza a medir el tiempo de la carrera
            señalLargada.Set(); // el hilo principal da la señal de largada, todos los hilos pueden empezar a correr a correr al mismo tiempo

            while (true)
            {
                var progreso = ObtenerProgreso();  // se copian los estados de los galgos para mostrarlos en la consola
                MostrarProgreso(progreso);

                if (progreso.All(g => g.PosicionLlegada.HasValue))  // cuando terminan todos los galgos, se ordena la lista por posición de llegada y se devuelve como resultado de la carrera
                {
                    return progreso.OrderBy(g => g.PosicionLlegada).ToList();
                }
                Thread.Sleep(100); //se actualiza el progreso cada 100 ms
            }
        }
        finally // el finally lo usamos por si ocurre un error antes de la largada, para que los hilos no queden bloqueados esperando la señal de largada y se liberen correctamente
        {
            señalLargada.Set(); // si hubo un error antes de largar, libera los hilos en espera

            foreach (Thread hilo in hilos)
                hilo.Join(); // espera a que termine cada hilo antes de salir del metodo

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
                galgo.DistanciaRecorrida = Math.Min(2000, galgo.DistanciaRecorrida + metros); //evita que el galgo corra mas de 2000 metros

                //si el galgo termino la carrera, se guardan los datos
                if (galgo.DistanciaRecorrida == 2000)
                {
                    double tiempo = cronometro.Elapsed.TotalSeconds;
                    galgo.TiempoTotalSegundos = tiempo;
                    galgo.VelocidadPromedio = 2000 / tiempo;
                    galgo.PosicionLlegada = ++cantidadFinalizados;
                    return;
                }
            }
        }
    }

    private List<Galgo> ObtenerProgreso()
    {
        // Cuando ningun hilo esta actualizando datos, el hilo principal realiza una copia de los progresos para mostrarlo en la consola
        lock (bloqueoCarrera)
        {
            var progreso = new List<Galgo>();

            //copia los estados de cada galgo para mostrarlos en pantalla sin que se esten modificando mientras se muestran
            foreach (var galgo in participantesClonados)
            {
                var copia = (Galgo)galgo.Clonar();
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
        tablero.AppendLine($"ESTADO DE LA CARRERA | {2000} m");
        tablero.AppendLine();
        tablero.AppendLine($"{"Ranking",7} | {"Nombre del galgo",-16} | {"Progreso",-26} | {"Distancia",10} | Estado");

        foreach (Galgo galgo in progreso)
        {
            int completos = 24 * galgo.DistanciaRecorrida / 2000;
            string barra = new string('#', completos) + new string('-', 24 - completos);

            string estado = "Corriendo";

            if (galgo.PosicionLlegada.HasValue)
                estado = $"Finalizado ({galgo.PosicionLlegada}°)";

            tablero.AppendLine($"{galgo.Ranking,7} | {galgo.Nombre,-16} | [{barra}] | {galgo.DistanciaRecorrida,8} m | {estado,-18}");
        }
        Console.Write(tablero.ToString());
    }
}
