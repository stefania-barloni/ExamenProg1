
namespace ExamenProg.Consola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var nroDeVenta = 0;
            for (int mes = 1; mes <= 6; mes++)
            {
                Console.WriteLine($"Mes {mes} {NombreMes(mes)}");
                var respuesta = string.Empty;
                do
                {
                    do
                    {
                        Console.WriteLine("Ingrese el monto de venta: ");
                        if (int.TryParse(Console.ReadLine(), out int montoVenta)
                            && montoVenta >= 5000 && montoVenta <= 150000)
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Monto de venta incorrecto, debe estar entre 5000 y 150000");

                        }
                        nroDeVenta++;
                        Console.WriteLine($"Nro. de Venta: {nroDeVenta}");
                        do
                        {
                            Console.WriteLine("¿Desea ingresar otra carga(S/N)?");
                            respuesta = Console.ReadLine();
                            if (respuesta!.ToUpper() == "S" || respuesta!.ToUpper() == "N")
                            {
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Respuesta mal ingresada");
                            }
                        }
                        while (true);
                    }
                    while (true);
                }
                while (respuesta.ToUpper() == "S");
                
               
            }

        }

        private static string NombreMes(int mes)
        {
            switch (mes)
            {
                case 1:
                    return "Enero";
                case 2:
                    return "Febrero";
                case 3:
                    return "Marzo";
                case 4:
                    return "Abril";
                case 5:
                    return "Mayo";
                case 6:
                    return "Junio";

                default:
                    return "Dato mal ingresado";
            }
        }
    }
}
