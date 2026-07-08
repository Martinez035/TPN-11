using System;

public class CuentaBancaria
{
    private decimal _saldo;
    private readonly string _numeroCuenta;

    public string NumeroCuenta => _numeroCuenta;

    public CuentaBancaria(string numero)
    {
        _numeroCuenta = numero;
        _saldo = 0;
    }

    public void Depositar(decimal monto)
    {
        if (monto > 0)
            _saldo += monto;
    }

    public void Retirar(decimal monto)
    {
        if (monto > 0 && monto <= _saldo)
            _saldo -= monto;
        else
            Console.WriteLine("Saldo insuficiente.");
    }

    public decimal ObtenerSaldo() => _saldo;
}

public class Temperatura
{
    private double _grados;

    public double Grados
    {
        get => _grados;
        set
        {
            if (value > -273)
                _grados = value;
        }
    }
}

public class Factura
{
    public const decimal IVA = 0.21m;
}

public class Usuario
{
    private string _clave;

    public string Clave
    {
        set => _clave = value;
    }
}

public class Rectangulo
{
    public double Ancho { get; set; }
    public double Alto { get; set; }

    public double Perimetro => 2 * (Ancho + Alto);
}

public class Persona
{
    private string _nombre;
    private int _edad;

    public string Nombre
    {
        get => _nombre;
        set => _nombre = value;
    }

    public int Edad
    {
        get => _edad;
        set
        {
            if (value >= 0 && value <= 150)
                _edad = value;
        }
    }
}

class Program
{
    static void Main()
    {
        CuentaBancaria cuenta = new CuentaBancaria("CTA-001");

        cuenta.Depositar(5000);
        cuenta.Retirar(1500);

        Console.WriteLine("Número: " + cuenta.NumeroCuenta);
        Console.WriteLine("Saldo: $" + cuenta.ObtenerSaldo());

        Temperatura temperatura = new Temperatura();
        temperatura.Grados = 20;
        Console.WriteLine("Temperatura: " + temperatura.Grados);

        Console.WriteLine("IVA: " + Factura.IVA);

        Usuario usuario = new Usuario();
        usuario.Clave = "123456";

        Rectangulo rectangulo = new Rectangulo();
        rectangulo.Ancho = 10;
        rectangulo.Alto = 5;
        Console.WriteLine("Perímetro: " + rectangulo.Perimetro);

        Persona persona = new Persona();
        persona.Nombre = "Juan";
        persona.Edad = 25;

        Console.WriteLine("Nombre: " + persona.Nombre);
        Console.WriteLine("Edad: " + persona.Edad);
    }
}

