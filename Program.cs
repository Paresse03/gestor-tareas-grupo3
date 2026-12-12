var tareas = new List<Tarea>();
bool salir = false;

while (!salir)
{
  Console.WriteLine("\n=== GESTOR DE TAREAS ===");
  Console.WriteLine("1. Agregar tarea");
  Console.WriteLine("2. Listar tareas");
  Console.WriteLine("3. Marcar como hecha");
  Console.WriteLine("4. Eliminar tarea");
  Console.WriteLine("5. Salir");
  Console.Write("Opción: ");

  switch (Console.ReadLine())
  {
    case "1": AgregarTarea(tareas); break;
    case "2": ListarTareas(tareas); break;
    case "3": MarcarHecha(tareas); break;
    case "4": EliminarTarea(tareas); break;
    case "5": salir = true; break;
    default: Console.WriteLine("Opción no válida."); break;
  }
}

static void AgregarTarea(List<Tarea> tareas)
{
  Console.Write("Nombre de la tarea: ");
  string nombre = (Console.ReadLine() ?? "").Trim();
  if (nombre == "")
  {
    Console.WriteLine("El nombre no puede estar vacío.");
    return;
  }
  Console.Write("Prioridad (1 = alta, 2 = media, 3 = baja): ");
  if (!int.TryParse(Console.ReadLine(), out int prioridad) || prioridad < 1 || prioridad > 3)
  {
    Console.WriteLine("Prioridad no válida. Debe ser 1, 2 o 3.");
    return;
  }
  tareas.Add(new Tarea { Nombre = nombre, Prioridad = prioridad });
  Console.WriteLine($"Tarea \"{nombre}\" agregada con prioridad {prioridad}. Total de tareas: {tareas.Count}.");
}
static void ListarTareas(List<Tarea> tareas)
{
  if (tareas.Count == 0)
  {
    Console.WriteLine("No hay tareas registradas.");
    return;
  }
  var ordenadas = tareas.OrderBy(t => t.Prioridad).ToList();
  tareas.Clear();
  tareas.AddRange(ordenadas);
  Console.WriteLine("\n--- LISTA DE TAREAS ---");
  for (int i = 0; i < tareas.Count; i++)
  {
    string estado = tareas[i].Hecha ? "[X]" : "[ ]";
    Console.WriteLine($"{i + 1}. {estado} (Prioridad {tareas[i].Prioridad}) {tareas[i].Nombre}");
  }
}
static void MarcarHecha(List<Tarea> tareas)
{
  if (tareas.Count == 0)
  {
    Console.WriteLine("No hay tareas para marcar.");
    return;
  }
  ListarTareas(tareas);
  Console.Write("Número de la tarea a marcar como hecha: ");
  if (!int.TryParse(Console.ReadLine(), out int numero) || numero < 1 || numero > tareas.Count)
  {
    Console.WriteLine("Número no válido.");
    return;
  }
  var tarea = tareas[numero - 1];
  if (tarea.Hecha)
  {
    Console.WriteLine($"La tarea \"{tarea.Nombre}\" ya estaba marcada como hecha.");
    return;
  }
  tarea.Hecha = true;
  Console.WriteLine($"Tarea \"{tarea.Nombre}\" marcada como hecha.");
}
static void EliminarTarea(List<Tarea> tareas)
{
  if (tareas.Count == 0)
  {
    Console.WriteLine("No hay tareas para eliminar.");
    return;
  }
  ListarTareas(tareas);
  Console.Write("Número de la tarea a eliminar: ");
  if (!int.TryParse(Console.ReadLine(), out int numero) || numero < 1 || numero > tareas.Count)
  {
    Console.WriteLine("Número no válido.");
    return;
  }
  var tarea = tareas[numero - 1];
  Console.Write($"¿Seguro que desea eliminar \"{tarea.Nombre}\"? (s/n): ");
  if ((Console.ReadLine() ?? "").Trim().ToLower() != "s")
  {
    Console.WriteLine("Eliminación cancelada.");
    return;
  }
  tareas.RemoveAt(numero - 1);
  Console.WriteLine($"Tarea \"{tarea.Nombre}\" eliminada. Quedan {tareas.Count} tareas.");
}
class Tarea
{
  public string Nombre { get; set; } = "";
  public int Prioridad { get; set; }
  public bool Hecha { get; set; }
}