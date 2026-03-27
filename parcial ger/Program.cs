

using System.ComponentModel.Design;
using System.Reflection.PortableExecutable;
Dictionary<int, Equipo> equipos = new Dictionary<int, Equipo>();
int cod;
int lim;
int opcion;
do
{
    Console.WriteLine("Menu");
    Console.WriteLine("1. registrar equipo");
    Console.WriteLine("2. modificar equipo");
    Console.WriteLine("3. eliminar equipo");
    Console.WriteLine("4. buscar equipo");
    Console.WriteLine("5. mostrar todos los equipos");
    Console.WriteLine("6. registrar prestamo");
    Console.WriteLine("7. registrar devolucion");
    Console.WriteLine("8. mostrar resumen general");
    Console.WriteLine("9. mostrar equipos por estado");
    Console.WriteLine("10. mostrar equipo por tipo");
    Console.WriteLine("11. salir");
    int.TryParse(Console.ReadLine(), out opcion);
    switch (opcion)
    {
        case 1:
            Console.WriteLine("ingresar cantidad de equipos a Registrar");int.TryParse(Console.ReadLine(), out lim);
            if (lim > 0) 
            { for (int i = 0; i < lim; i++)
                {
                    Console.WriteLine($"ingresar codigo del equipo {i + 1}"); int.TryParse(Console.ReadLine(), out cod);
                    if (!equipos.ContainsKey(cod)&& cod>0)
                    {
                        Equipo e = new Equipo(); e.Registrar(cod);
                        equipos[cod]= e;
                    }
                    else { Console.WriteLine("codigo ya existe"); }
                }
            }
            else { Console.WriteLine("valor no valida"); }
            break;
            case 2:
            if (equipos.Count == 0) { Console.WriteLine("no hay equipos registrados"); }
            else
            {
                Console.WriteLine($"ingresar codigo del equipo a modificar"); int.TryParse(Console.ReadLine(), out cod);
                if (equipos.ContainsKey(cod) && cod > 0)
                {
                    Equipo e = new Equipo(); e.Registrar(cod);
                    equipos[cod] = e;
                }
                else { Console.WriteLine("codigo no existente"); }
            }
            break;
            case 3:
            if (equipos.Count == 0) { Console.WriteLine("no hay equipos registrados"); }
            else
            {
                Console.WriteLine($"ingresar codigo del equipo a Eliminar"); int.TryParse(Console.ReadLine(), out cod);
                if (equipos.ContainsKey(cod) && cod > 0)
                {
                    equipos.Remove(cod); Console.WriteLine("codigo eliminado");
                }
                else { Console.WriteLine("codigo no existente"); }
            }
            break;
            case 4:
            if (equipos.Count == 0) { Console.WriteLine("no hay equipos registrados"); }
            else
            {
                Console.WriteLine($"ingresar codigo del equipo a buscar"); int.TryParse(Console.ReadLine(), out cod);
                if (equipos.ContainsKey(cod) && cod > 0)
                {
                    equipos[cod].Mostrar();
                }
                else { Console.WriteLine("codigo no existente"); }
            }
            break;
        case 5:
            if (equipos.Count == 0) { Console.WriteLine("no hay equipos registrados"); }
            else
            {
                foreach (KeyValuePair<int, Equipo> item in equipos)
                {
                    item.Value.Mostrar();
                }
            }
            break;
            case 6:

                break;
        default:
            break;
    }
}
while (opcion!=11); Console.WriteLine("hasta luego");

class Equipo
{
    public int codigo;
    public string nombre;
    public string tipo;
    public int costohoras;
    public int horas;
    public string estado;


    public int calcularCosto()
    {
        return costohoras * horas;
    }
   public int RecargarHoras(int horasrecarga)
    {
        horas += horasrecarga;
        return horas;
    }
    public void Registrar(int cod1)
    {
        
        {codigo = cod1;
            Console.WriteLine("ingrese nombre: ");  nombre = Console.ReadLine(); 
            bool validartip = false;
            do
            {
                Console.WriteLine("ingrese tipo: ");
                Console.WriteLine("1: laptop");
                Console.WriteLine("2. proyector");
                Console.WriteLine("3. bocina");
                Console.WriteLine("4. tablet");
                int.TryParse(Console.ReadLine(), out int tip);
                switch (tip)
                {
                    case 1:
                        tipo = "laptop";
                        validartip = true;
                        break;
                    case 2:
                        tipo = "proyector";
                        validartip = true;
                        break;
                    case 3:
                        tipo = "bocina";
                        validartip = true;
                        break;
                    case 4:
                        tipo = "tablet";
                        validartip = true;
                        break;
                    default:
                        Console.WriteLine("tipo no valido");
                        break;
                }            }            while (validartip!= true);

            Console.WriteLine("ingrese costo por hora: "); int cost= int.Parse(Console.ReadLine()); if(cost > 0) { costohoras = cost; } else { Console.WriteLine("ingrese valor positivo"); }
            Console.WriteLine("ingrese horas de uso:");  int hora = int.Parse(Console.ReadLine());if(hora > 0) {horas = hora; } else { Console.WriteLine("ingrese valor positivo"); }
            Console.WriteLine("ingrese estado:");if (horas == 0) { estado = "disponible"; } else if (horas > 1) { estado = " prestado"; } else if (horas > 100) { estado = "mantenimiento"; } ;
        }
    }
    public void Mostrar()
    {
        Console.WriteLine($"codigo: {codigo} | nombre: {nombre} | tipo: {tipo} | costo de uso: {costohoras} | horas de uso: {horas} estado: {estado}");
    }
   
}