
using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks;
namespace ConsoleApp1 
{
    internal class Program 
    {
        static void Main(string[] args) 
        {
            // Declaración de variables para guardar los datos que ingrese el alumno.
            string nombre;
            string edad;
            string fechaNac;
            string carrera;
            string cierre;
            // Muestra el mensaje de bienvenida a la universidad.
            Console.WriteLine("bienvenido a UMI/universidad coppel");
            // Indica al usuario que debe ingresar sus datos.
            Console.WriteLine("\n Ingresa los datos que se te solicitan");
            // Solicita el nombre completo y guarda la respuesta.
            Console.WriteLine("\n Nombre completo: ");
            nombre = Console.ReadLine();
            // Solicita la edad y guarda la respuesta.
            Console.WriteLine("edad: ");
            edad = Console.ReadLine();
            // Solicita la fecha de nacimiento y guarda la respuesta.
            Console.WriteLine("Fecha de nacimiento(DD/MM/AAAA): ");
            fechaNac = Console.ReadLine();
            // Solicita la carrera que desea estudiar y guarda la respuesta.
            Console.WriteLine("Carrera ala que deseas ingresar : ");
            carrera = Console.ReadLine();
            // Muestra un mensaje de agradecimiento con el nombre y la carrera del alumno.
            Console.WriteLine("\n\nGracias" + nombre + "por formar parte de UMI/universidad coppel. \nBienvenid@ ala carrera de" + carrera + ".");
            // Muestra nuevamente los datos que fueron ingresados.
            Console.WriteLine(nombre);
            Console.WriteLine(edad + "anos");
            Console.WriteLine(fechaNac);
            Console.WriteLine(carrera);
            // Deja espacios para que la información se vea más ordenada.
            Console.WriteLine("\n\n\n");
            // Indica al usuario que presione una tecla para finalizar.
            Console.WriteLine("\n\n\npresiona cualquier tecla para continuar + ENTER Para continuar");
            // Espera que el usuario escriba una respuesta antes de cerrar el programa.
            cierre = Console.ReadLine();

        }
    }
}

