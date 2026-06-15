using System.IO;
using EspacioArchivo;

List<Archivo> listaArch = new List<Archivo>();

bool valido = false;

do
{
    Console.WriteLine("Ingrese un directorio valido: ");
    string ruta = Console.ReadLine();
    if (Directory.Exists(ruta))
    {
        valido = true;
        Console.WriteLine("Existe el directorio");
        string[] carpetas = Directory.GetDirectories(ruta);
        Console.WriteLine("Carpetas:");
        foreach (string carpeta in carpetas)
        {
            DirectoryInfo carp = new DirectoryInfo(carpeta);
            Console.WriteLine(carp.Name);
        }
        string[] archivos = Directory.GetFiles(ruta);
        Console.WriteLine("Archivos:");
        foreach (string archivo in archivos)
        {
            FileInfo arch = new FileInfo(archivo);
            Console.WriteLine(arch.Name + $" TAM = {arch.Length / 1024.0} KB");
            Archivo nuevoArchivo = new Archivo(arch.Name, arch.Length / 1024.0, arch.LastWriteTime);
            listaArch.Add(nuevoArchivo);
        }

        string nombreCSV = Path.Combine(ruta, "reporte_archivos.csv");

        using (StreamWriter escribo = new StreamWriter(nombreCSV))
        {
            escribo.WriteLine($"Nombre del Archivo ; Tamaño(KB) ; Fecha de modificacion ");
            foreach (Archivo arch in listaArch)
            {
                escribo.WriteLine($"{arch.Nombre} ; {Math.Round(arch.Tam, 2)} ; {arch.FechaMod}");

            }
        }
    }
    else
    {
        Console.WriteLine("No existe el directorio");
        valido = false;
    }
} while (!valido);