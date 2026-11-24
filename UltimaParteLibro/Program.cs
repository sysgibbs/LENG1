using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Definiciones;

// ============================================================
// TEMA 1: INTERFACES
// ============================================================
public interface IPrey { void Flee(); }
public interface IPredator { void Chase(); }

class Rabbit : IPrey
{
    public void Flee() => Console.WriteLine("El conejo huye");
}

class Cheetah : IPredator
{
    public void Chase() => Console.WriteLine("El guepardo persigue a su presa");
}

// Interfaces múltiples con el mismo método (Implementación explícita)
public interface ICamara { void Grabar(); }
public interface ICelular { void Grabar(); }

public class Video : ICamara, ICelular
{
    void ICamara.Grabar() => Console.WriteLine("La cámara está grabando...");
    void ICelular.Grabar() => Console.WriteLine("El celular está grabando...");
}

// ============================================================
// TEMA 2: ENUMS
// ============================================================
//! ENUMS: Constantes enteras personalizadas
public enum EstadoLibro { Disponible = 0, Prestado = 1, Perdido = 2 }

// ============================================================
// TEMA 3: STRUCTS
// ============================================================
public struct Punto
{
    public int X { get; set; }
    public int Y { get; set; }
}

// ============================================================
// TEMA 4: CLASES PARCIALES
// ============================================================
public partial class Book
{
    public string Name { get; set; }
    public Book(string name) => Name = name;
}

public partial class Book
{
    public void MostrarTitulo() => Console.WriteLine($"El libro se llama: {Name}");
}

// ============================================================
// TEMA 5: DESTRUCTORES Y GARBAGE COLLECTOR
// ============================================================
public class ConexionArchivo
{
    public ConexionArchivo() => Console.WriteLine("[Archivo] Abierto.");
    ~ConexionArchivo() => Console.WriteLine("[Destructor] Archivo cerrado por el GC.");
}

// ============================================================
// TEMA 6: PATRONES DE DISEÑO
// ============================================================

// --- 6.1 SINGLETON ---
//! Singleton: Garantiza una única instancia global.
public sealed class ConfiguracionApp
{
    private static ConfiguracionApp? _instancia;
    public string NombreApp { get; set; } = "Mi Aplicación";
    private ConfiguracionApp() { }
    public static ConfiguracionApp Instancia => _instancia ??= new ConfiguracionApp();
}

// --- 6.2 FACTORY METHOD ---
//! Factory Method: Crea objetos sin especificar la clase exacta.
public abstract class Animal
{
    public abstract string Sonido();
}

public class Perro : Animal
{
    public override string Sonido() => "Guau";
}

public class Gato : Animal
{
    public override string Sonido() => "Miau";
}

public static class FabricaAnimales
{
    public static Animal Crear(string tipo)
    {
        return tipo.ToLower() switch
        {
            "perro" => new Perro(),
            "gato" => new Gato(),
            _ => throw new ArgumentException("Tipo desconocido")
        };
    }
}

// --- 6.3 ABSTRACT FACTORY ---
//! Abstract Factory: Crea familias de objetos relacionados.
public interface ISilla { string Describir(); }
public interface IMesa { string Describir(); }

public class SillaModerna : ISilla { public string Describir() => "Silla moderna"; }
public class MesaModerna : IMesa { public string Describir() => "Mesa moderna"; }
public class SillaClasica : ISilla { public string Describir() => "Silla clásica"; }
public class MesaClasica : IMesa { public string Describir() => "Mesa clásica"; }

public interface IFabricaMuebles
{
    ISilla CrearSilla();
    IMesa CrearMesa();
}

public class FabricaModerna : IFabricaMuebles
{
    public ISilla CrearSilla() => new SillaModerna();
    public IMesa CrearMesa() => new MesaModerna();
}

public class FabricaClasica : IFabricaMuebles
{
    public ISilla CrearSilla() => new SillaClasica();
    public IMesa CrearMesa() => new MesaClasica();
}

// --- 6.4 BUILDER ---
//! Builder: Construye objetos complejos paso a paso.
public class Pizza
{
    public string Masa { get; set; } = "";
    public string Salsa { get; set; } = "";
    public bool Queso { get; set; }
    public bool Pepperoni { get; set; }
    public override string ToString() => $"Pizza [Masa: {Masa}, Salsa: {Salsa}, Queso: {Queso}, Pepperoni: {Pepperoni}]";
}

public class PizzaBuilder
{
    private readonly Pizza _pizza = new Pizza();
    public PizzaBuilder ConMasa(string masa) { _pizza.Masa = masa; return this; }
    public PizzaBuilder ConSalsa(string salsa) { _pizza.Salsa = salsa; return this; }
    public PizzaBuilder ConQueso() { _pizza.Queso = true; return this; }
    public PizzaBuilder ConPepperoni() { _pizza.Pepperoni = true; return this; }
    public Pizza Construir() => _pizza;
}

// --- 6.5 ADAPTER ---
//! Adapter: Traduce una interfaz incompatible a la que espera el cliente.
public interface IEnchufeEuropeo { void Conectar(); }
public class EnchufeAmericano
{
    public void ConectarAmericano() => Console.WriteLine("Enchufe americano conectado");
}

public class AdaptadorEuropeo : IEnchufeEuropeo
{
    private readonly EnchufeAmericano _americano = new();
    public void Conectar() => _americano.ConectarAmericano();
}

// --- 6.6 COMPOSITE ---
//! Composite: Trata objetos simples y compuestos de forma uniforme.
public interface IComponente
{
    void Mostrar(int nivel);
}

public class Archivo : IComponente
{
    public string Nombre { get; set; } = "";
    public void Mostrar(int nivel) => Console.WriteLine(new string('-', nivel) + Nombre);
}

public class Carpeta : IComponente
{
    public string Nombre { get; set; } = "";
    private readonly List<IComponente> _hijos = new();
    public void Agregar(IComponente c) => _hijos.Add(c);
    public void Mostrar(int nivel)
    {
        Console.WriteLine(new string('-', nivel) + Nombre + "/");
        foreach (var h in _hijos) h.Mostrar(nivel + 1);
    }
}

// --- 6.7 FACADE ---
//! Facade: Simplifica un subsistema complejo.
public class Computadora
{
    public void EncenderCPU() => Console.WriteLine("CPU encendida");
    public void CargarRAM() => Console.WriteLine("RAM cargada");
    public void IniciarSO() => Console.WriteLine("Sistema operativo iniciado");
}

public class ComputadoraFacade
{
    private readonly Computadora _pc = new();
    public void Encender()
    {
        _pc.EncenderCPU();
        _pc.CargarRAM();
        _pc.IniciarSO();
        Console.WriteLine("Computadora lista para usar");
    }
}

// --- 6.8 MVC ---
//! MVC: Separación de Modelo (datos), Vista (interfaz) y Controlador (lógica).
public class UsuarioModelo
{
    public string Nombre { get; set; } = "";
}

public class UsuarioVista
{
    public void Mostrar(string nombre) => Console.WriteLine($"Vista: Hola, {nombre}");
}

public class UsuarioControlador
{
    private readonly UsuarioModelo _modelo;
    private readonly UsuarioVista _vista;
    public UsuarioControlador(UsuarioModelo m, UsuarioVista v) { _modelo = m; _vista = v; }
    public void EstablecerNombre(string nombre) => _modelo.Nombre = nombre;
    public void ActualizarVista() => _vista.Mostrar(_modelo.Nombre);
}

// ============================================================
// TEMA 7: PRINCIPIOS SOLID (Comentados en el código)
// ============================================================
//! S: Cada clase tiene una única responsabilidad (ej. la Vista solo muestra).
//! O: Las clases están abiertas a extensión (nuevas fábricas) pero cerradas a modificación.
//! L: Las clases hijas (Perro, Gato) pueden sustituir a Animal sin romper nada.
//! I: Interfaces pequeñas (ISilla, IMesa) en lugar de una sola interfaz gigante.
//! D: El Controlador depende de la Vista (abstracción), no de una implementación concreta.

// ============================================================
// TEMA 8: ARREGLOS DE OBJETOS + SHELLSORT
// ============================================================
public class Producto
{
    public string Nombre { get; set; } = "";
    public decimal Precio { get; set; }
}

public static class ShellSortHelper
{
    public static void ShellSort(Producto[] arr)
    {
        int n = arr.Length;
        for (int gap = n / 2; gap > 0; gap /= 2)
            for (int i = gap; i < n; i++)
            {
                var temp = arr[i]; int j;
                for (j = i; j >= gap && arr[j - gap].Precio > temp.Precio; j -= gap)
                    arr[j] = arr[j - gap];
                arr[j] = temp;
            }
    }
}

// ============================================================
// TEMA 9: DELEGADOS
// ============================================================
//! Delegado: Pasar un método como parámetro.
public delegate decimal OperacionMatematica(decimal a, decimal b);

// ============================================================
// TEMA 10: SERIALIZACIÓN JSON
// ============================================================
//! JSON: Convertir un objeto a texto para guardarlo en un archivo.
public class Persona
{
    public string Nombre { get; set; } = "";
    public int Edad { get; set; }
}

// ============================================================
// TEMA 11: GENÉRICOS
// ============================================================
//! Genéricos: Clase parametrizada por tipo <T>.
public class Caja<T>
{
    public T Contenido { get; set; }
    public void Mostrar() => Console.WriteLine($"Contenido: {Contenido}");
}

// ============================================================
// PROGRAMA PRINCIPAL (Demostración)
// ============================================================
class Program
{
    static void Main()
    {
        Console.WriteLine("=== DEMOSTRACIÓN DE CONCEPTOS ===\n");

        // TEMA 1: INTERFACES
        Console.WriteLine("--- INTERFACES ---");
        new Rabbit().Flee();
        new Cheetah().Chase();
        Video video = new Video();
        ((ICamara)video).Grabar();
        ((ICelular)video).Grabar();

        // TEMA 2: ENUMS
        Console.WriteLine("\n--- ENUMS ---");
        EstadoLibro estado = EstadoLibro.Prestado;
        Console.WriteLine($"Estado: {estado} ({(int)estado})");

        // TEMA 3: STRUCTS
        Console.WriteLine("\n--- STRUCTS ---");
        Punto a = new Punto { X = 10, Y = 20 };
        Punto b = a;
        a.X = 99;
        Console.WriteLine($"A.X: {a.X}, B.X (copia intacta): {b.X}");

        // TEMA 4: CLASES PARCIALES
        Console.WriteLine("\n--- CLASES PARCIALES ---");
        Book book = new Book("El Quijote");
        book.MostrarTitulo();

        // TEMA 5: DESTRUCTOR Y GC
        Console.WriteLine("\n--- DESTRUCTOR Y GC ---");
        var conexion = new ConexionArchivo();
        conexion = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();

        // TEMA 6: PATRONES
        Console.WriteLine("\n--- PATRONES DE DISEÑO ---");

        // Singleton
        Console.WriteLine($"Singleton: {ConfiguracionApp.Instancia.NombreApp}");

        // Factory Method
        var perro = FabricaAnimales.Crear("perro");
        Console.WriteLine($"Factory: {perro.Sonido()}");

        // Abstract Factory
        IFabricaMuebles fabrica = new FabricaModerna();
        Console.WriteLine($"Abstract Factory: {fabrica.CrearSilla().Describir()} y {fabrica.CrearMesa().Describir()}");

        // Builder
        var pizza = new PizzaBuilder().ConMasa("Delgada").ConSalsa("Tomate").ConQueso().Construir();
        Console.WriteLine($"Builder: {pizza}");

        // Adapter
        IEnchufeEuropeo enchufe = new AdaptadorEuropeo();
        enchufe.Conectar();

        // Composite
        var carpeta = new Carpeta { Nombre = "Documentos" };
        carpeta.Agregar(new Archivo { Nombre = "Tesis.docx" });
        carpeta.Agregar(new Archivo { Nombre = "Carta.pdf" });
        carpeta.Mostrar(0);

        // Facade
        new ComputadoraFacade().Encender();

        // MVC
        var modelo = new UsuarioModelo();
        var vista = new UsuarioVista();
        var controlador = new UsuarioControlador(modelo, vista);
        controlador.EstablecerNombre("Ana");
        controlador.ActualizarVista();

        // TEMA 8: ARREGLOS DE OBJETOS + SHELLSORT
        Console.WriteLine("\n--- SHELLSORT ---");
        Producto[] productos =
        {
            new Producto { Nombre = "Laptop", Precio = 1500 },
            new Producto { Nombre = "Mouse", Precio = 50 },
            new Producto { Nombre = "Teclado", Precio = 120 }
        };
        ShellSortHelper.ShellSort(productos);
        foreach (var p in productos) Console.WriteLine($"{p.Nombre}: ${p.Precio}");

        // TEMA 9: DELEGADOS
        Console.WriteLine("\n--- DELEGADOS ---");
        OperacionMatematica suma = (x, y) => x + y;
        OperacionMatematica resta = (x, y) => x - y;
        Console.WriteLine($"Suma: {suma(5, 3)}");
        Console.WriteLine($"Resta: {resta(5, 3)}");

        // TEMA 10: JSON
        Console.WriteLine("\n--- JSON ---");
        var persona = new Persona { Nombre = "Carlos", Edad = 30 };
        string json = JsonSerializer.Serialize(persona, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText("persona.json", json);
        Console.WriteLine("JSON guardado en persona.json");
        Console.WriteLine(json);

        // TEMA 11: GENÉRICOS
        Console.WriteLine("\n--- GENÉRICOS ---");
        var cajaString = new Caja<string> { Contenido = "Hola mundo" };
        var cajaInt = new Caja<int> { Contenido = 42 };
        cajaString.Mostrar();
        cajaInt.Mostrar();

        Console.WriteLine("\nPresione ENTER para salir.");
        Console.ReadLine();
    }
}
