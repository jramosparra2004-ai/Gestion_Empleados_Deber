
using GestionEmpleados;

namespace GestionEmpleados
{
    abstract class Empleado
    {
        public int id {  get; set; }
        public string nombre { get; set; } = "";
        public decimal salario {  get; set; }

        public abstract decimal CalcularBono();

        public void MostrarInformacion()
        {
            Console.WriteLine("ID: " + id);
            Console.WriteLine("Nombre:" + nombre);
            Console.WriteLine("salario: " + salario);
            Console.WriteLine("Bono:" + CalcularBono());
            Console.WriteLine();
        }
    }
}

class EmpleadoTiempoCompleto : Empleado
{
    public override decimal CalcularBono()
    {
        return salario * 0.10m;
    }
}

class EmpleadoPorHoras : Empleado
{
    public override decimal CalcularBono()
    {
        return 50m;
    }
}

interface ITrabajador
{
    void MostrarInformacion();
}

class program
{
    static void Main(string[] args)
    {
        EmpleadoTiempoCompleto Andres = new EmpleadoTiempoCompleto();
        Andres.id = 1;
        Andres.nombre = "Andres";
        Andres.salario = 100;


        EmpleadoPorHoras Jose = new EmpleadoPorHoras();
        Jose.id = 2;
        Jose.nombre = "Jose";
        Jose.salario = 200;

        Console.WriteLine("------ EMPLEADOS -------");
        Andres.MostrarInformacion();
        Jose.MostrarInformacion();

        Empleado A1 = Andres;
        Empleado J2 = Jose;

        Console.WriteLine(A1.nombre + " bono:" + A1.CalcularBono());
        Console.WriteLine(J2.nombre + " bono:" + J2.CalcularBono());
        Console.WriteLine();
    }

}