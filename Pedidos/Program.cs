using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace DemoExposicion;

//! ENUMS: constantes enteras personalizadas
enum TipoProducto { Fisico = 1, Digital = 2 }

//! STRUCTS: tipo de valor, copia directa
struct Dimensiones
{
    public double Peso, Volumen;
    public Dimensiones(double p, double v) { Peso = p; Volumen = v; }
}

//! INTERFACES: contratos con prefijo I
interface IProducto { string Nombre { get; } decimal Precio { get; } }
interface IAvion { void Despegar(); }
interface IBarco { void Despegar(); }

//! CLASES PARCIALES: dividida en dos partes
partial class Cliente { public string Nombre { get; set; } }
partial class Cliente { public void Saludar() => Console.WriteLine($"Hola, soy {Nombre}"); }

//! PATRÓN SINGLETON: única instancia global
sealed class Config
{
    private static Config _inst;
    public double IVA { get; set; } = 0.16;
    private Config() { }
    public static Config Inst => _inst ??= new Config();
}

//! PATRÓN FACTORY METHOD: crea productos sin especificar clase exacta
abstract class Producto : IProducto
{
    public string Nombre { get; set; }
    public decimal Precio { get; set; }
    public abstract string Categoria();
}
class ProductoFisico : Producto
{
    public Dimensiones Dim { get; set; }
    public override string Categoria() => "Físico";
}
class ProductoDigital : Producto
{
    public override string Categoria() => "Digital";
}
abstract class Fabrica { public abstract Producto Crear(string n, decimal p); }
class FabricaFisica : Fabrica
{
    public override Producto Crear(string n, decimal p) => new ProductoFisico { Nombre = n, Precio = p, Dim = new Dimensiones(1, 0.5) };
}
class FabricaDigital : Fabrica
{
    public override Producto Crear(string n, decimal p) => new ProductoDigital { Nombre = n, Precio = p };
}

//! PATRÓN ABSTRACT FACTORY: familias de objetos
interface IIngredientes { string Base(); string Topping(); }
class Vegano : IIngredientes { public string Base() => "Garbanzo"; public string Topping() => "Verduras"; }
class Tradicional : IIngredientes { public string Base() => "Trigo"; public string Topping() => "Pepperoni"; }

//! PATRÓN BUILDER: construcción paso a paso
class Pedido
{
    public string Cliente { get; set; }
    public List<Producto> Productos { get; } = new();
    public decimal Total()
    {
        decimal t = 0;
        foreach (var p in Productos) t += p.Precio;
        return t + t * (decimal)Config.Inst.IVA;
    }
}
class PedidoBuilder
{
    private Pedido _p = new Pedido();
    public PedidoBuilder(string cliente) { _p.Cliente = cliente; }
    public PedidoBuilder Agregar(Producto p) { _p.Productos.Add(p); return this; }
    public Pedido Build() => _p;
}

//! PATRÓN ADAPTER: adapta interfaz externa
interface IPago { void Pagar(decimal m); }
class PayPalExterno { public void HacerPago(decimal m) => Console.WriteLine($"PayPal cobró ${m}"); }
class AdaptadorPayPal : IPago
{
    private PayPalExterno _ext = new();
    public void Pagar(decimal m) => _ext.HacerPago(m);
}

//! PATRÓN COMPOSITE: objetos simples y compuestos
interface IMenu { string Nombre(); decimal Precio(); }
class Plato : IMenu
{
    public string N { get; set; }
    public decimal P { get; set; }
    public string Nombre() => N;
    public decimal Precio() => P;
}
class Combo : IMenu
{
    private List<IMenu> _items = new();
    public string N { get; set; }
    public void Agregar(IMenu i) => _items.Add(i);
    public string Nombre() => N;
    public decimal Precio() { decimal t = 0; foreach (var i in _items) t += i.Precio(); return t; }
}

//! PATRÓN FACADE: simplifica subsistema
class TiendaFacade
{
    private IPago _pago;
    public TiendaFacade(IPago p) { _pago = p; }
    public void Comprar(Pedido p) { Console.WriteLine("Facade: procesando compra"); _pago.Pagar(p.Total()); }
}

//! PATRÓN MVC: modelo, vista, controlador
class Modelo { public List<Producto> Productos { get; } = new(); }
class Vista { public void Mostrar(List<Producto> ps) { Console.WriteLine("Vista: inventario"); foreach (var p in ps) Console.WriteLine($"- {p.Nombre} (${p.Precio})"); } }
class Controlador
{
    private Modelo _m; private Vista _v;
    public Controlador(Modelo m, Vista v) { _m = m; _v = v; }
    public void Agregar(Producto p) => _m.Productos.Add(p);
    public void Mostrar() => _v.Mostrar(_m.Productos);
}

//! ARREGLOS DE OBJETOS + SHELLSORT
class Ordenador
{
    public static void ShellSort(Producto[] arr)
    {
        int n = arr.Length;
        for (int gap = n / 2; gap > 0; gap /= 2)
            for (int i = gap; i < n; i++)
            {
                var t = arr[i]; int j;
                for (j = i; j >= gap && arr[j - gap].Precio > t.Precio; j -= gap)
                    arr[j] = arr[j - gap];
                arr[j] = t;
            }
    }
}

//! DELEGADOS: método como parámetro
delegate decimal Descuento(decimal total);

//! GENÉRICOS: clase reutilizable
class Repo<T> { private List<T> _l = new(); public void Add(T x) => _l.Add(x); public int Count => _l.Count; }

//! DESTRUCTOR: limpieza por GC
class Recurso
{
    public Recurso() => Console.WriteLine("Recurso abierto");
    ~Recurso() => Console.WriteLine("Destructor: recurso liberado");
}

//! INTERFAZ MÚLTIPLE + IMPLEMENTACIÓN EXPLÍCITA
class Hidroavion : IAvion, IBarco
{
    void IAvion.Despegar() => Console.WriteLine("Despegando por aire");
    void IBarco.Despegar() => Console.WriteLine("Despegando por agua");
}

class Program
{
    static void Main()
    {
        Console.WriteLine("--- DEMO CONCEPTOS ---\n");

        //! ENUM + STRUCT
        var tipo = TipoProducto.Fisico;
        var dim = new Dimensiones(1.2, 0.8);
        Console.WriteLine($"Enum: {tipo} ({(int)tipo}), Struct: Peso={dim.Peso}\n");

        //! CLASE PARCIAL
        var c = new Cliente { Nombre = "Ana" };
        c.Saludar();

        //! SINGLETON
        Console.WriteLine($"Singleton IVA: {Config.Inst.IVA}\n");

        //! FACTORY METHOD + ARREGLO DE OBJETOS + SHELLSORT
        Fabrica ff = new FabricaFisica();
        Fabrica fd = new FabricaDigital();
        var p1 = ff.Crear("Laptop", 1000);
        var p2 = fd.Crear("Antivirus", 50);
        var p3 = ff.Crear("Mouse", 20);
        Producto[] arr = { p1, p2, p3 };
        Ordenador.ShellSort(arr);
        Console.WriteLine("ShellSort: " + string.Join(", ", arr.Select(p => p.Nombre)));

        //! ABSTRACT FACTORY
        IIngredientes ing = new Vegano();
        Console.WriteLine($"Abstract Factory: {ing.Base()} + {ing.Topping()}\n");

        //! BUILDER
        var pedido = new PedidoBuilder("Ana").Agregar(p1).Agregar(p2).Build();
        Console.WriteLine($"Builder: Pedido total ${pedido.Total()}\n");

        //! ADAPTER + FACADE
        IPago pago = new AdaptadorPayPal();
        new TiendaFacade(pago).Comprar(pedido);

        //! COMPOSITE
        var combo = new Combo { N = "Combo" };
        combo.Agregar(new Plato { N = "Café", P = 3 });
        combo.Agregar(new Plato { N = "Pan", P = 2 });
        Console.WriteLine($"Composite: {combo.Nombre()} ${combo.Precio()}\n");

        //! MVC
        var m = new Modelo(); var v = new Vista(); var ctrl = new Controlador(m, v);
        ctrl.Agregar(p1); ctrl.Agregar(p2); ctrl.Mostrar();

        //! DELEGADO
        Descuento d = total => total * 0.9m;
        Console.WriteLine($"Delegado: ${d(100)}\n");

        //! GENÉRICO
        var repo = new Repo<Producto>(); repo.Add(p1);
        Console.WriteLine($"Genérico: {repo.Count} producto(s)\n");

        //! INTERFAZ MÚLTIPLE
        var h = new Hidroavion();
        ((IAvion)h).Despegar();
        ((IBarco)h).Despegar();

        //! JSON + DESTRUCTOR
        var json = JsonSerializer.Serialize(p1);
        File.WriteAllText("prod.json", json);
        Console.WriteLine("JSON guardado");
        var r = new Recurso();
        r = null; GC.Collect(); GC.WaitForPendingFinalizers();

        Console.WriteLine("\n--- FIN DEMO ---");
    }
}
