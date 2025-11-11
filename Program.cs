using System.Diagnostics;
using System.Linq.Expressions;

namespace ActividadDesafiante1_EstructurasDeControlCondicionales
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string usuarioCorrecto = "leolondono";
            string contraCorrecta = "1234";

            Console.WriteLine("   Inicio de sesión   ");

            Console.WriteLine("Ingrese su usuario: ");
            string usuarioIngresado = Console.ReadLine();

            Console.WriteLine("Ingrese su contraseña: ");
            string contraIngresada = Console.ReadLine();

            if (usuarioIngresado == usuarioCorrecto && contraIngresada == contraCorrecta)
            {
                Console.WriteLine("Bienvenido/a " + usuarioIngresado);
                int opcion = 0;
                Console.WriteLine("------------------------MENÚ------------------------");
                Console.WriteLine("1. Gestión de usuarios      2. Gestion de artículos");
                Console.WriteLine("3. Gestión de ventas        4. Salir del programa");
                Console.WriteLine("-----------------------------------------------------");
                Console.WriteLine("Seleccione una opción del menú: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                { 
                    case 1:
                        Console.WriteLine("Selecciono la opción: Gestión de usuarios");
                        Console.WriteLine("Bienvenido al modulo Gestión de usuarios");
                        Console.WriteLine("Ingrese nombre completo del usuario 1: ");
                        string nombreUsuario1 = Console.ReadLine();
                        Console.WriteLine("Ingrese cedula del usuario 1: ");
                        int ccUsuario1 = int.Parse(Console.ReadLine());
                        Console.WriteLine("Ingrese nombre completo del usuario 2: ");
                        string nombreUsuario2 = Console.ReadLine();
                        Console.WriteLine("Ingrese cedula del usuario 2: ");
                        int ccUsuario2 = int.Parse(Console.ReadLine());
                        Console.WriteLine("Ingrese nombre completo del usuario 3: ");
                        string nombreUsuario3 = Console.ReadLine();
                        Console.WriteLine("Ingrese cedula del usuario 3: ");
                        int ccUsuario3 = int.Parse(Console.ReadLine());
                        Console.WriteLine("Ingrese nombre completo del usuario 4: ");
                        string nombreUsuario4 = Console.ReadLine();
                        Console.WriteLine("Ingrese cedula del usuario 4: ");
                        int ccUsuario4 = int.Parse(Console.ReadLine());
                        Console.WriteLine("Ingrese nombre completo del usuario 5: ");
                        string nombreUsuario5 = Console.ReadLine();
                        Console.WriteLine("Ingrese cedula del usuario 5: ");
                        int ccUsuario5 = int.Parse(Console.ReadLine());
                        Console.WriteLine("-----------------------------------------------------");
                        Console.WriteLine("Menú de opciones del modulo");
                        Console.WriteLine("1. Ver lista de usuarios");
                        Console.WriteLine("2. Nuevo usuario");
                        Console.WriteLine("3. Editar información de usuario (buscar por c.c)");
                        Console.WriteLine("4. Salir de Gestión de usuarios (Menú principal)");
                        Console.WriteLine("-----------------------------------------------------");
                        Console.WriteLine("Seleccione una opción");
                        opcion = int.Parse(Console.ReadLine());

                        switch (opcion) 
                        {
                            case 1:
                                Console.WriteLine("Lista de usuarios:");
                                Console.WriteLine(ccUsuario1 + " " + nombreUsuario1);
                                Console.WriteLine(ccUsuario2 + " " + nombreUsuario2);
                                Console.WriteLine(ccUsuario3 + " " + nombreUsuario3);
                                Console.WriteLine(ccUsuario4 + " " + nombreUsuario4);
                                Console.WriteLine(ccUsuario5 + " " + nombreUsuario5);
                                break;
                            case 2:
                                Console.WriteLine("Ingrese nombre completo del usuario 6: ");
                                string nombreUsuario6 = Console.ReadLine();
                                Console.WriteLine("Ingrese cedula del usuario 6: ");
                                int ccUsuario6 = int.Parse(Console.ReadLine());
                                break;
                            case 3:
                                Console.WriteLine("Ingrese un numero de cedula: ");
                                int busquedaCedula = int.Parse(Console.ReadLine());
                                if (busquedaCedula == ccUsuario1)
                                {
                                    Console.WriteLine("Usuario encontrado: " + ccUsuario1 + " " + nombreUsuario1);
                                }
                                else  if (busquedaCedula == ccUsuario2)
                                {
                                    Console.WriteLine("Usuario encontrado: " + ccUsuario2 + " " + nombreUsuario2);
                                }
                                else if (busquedaCedula == ccUsuario3)
                                {
                                    Console.WriteLine("Usuario encontrado: " + ccUsuario3 + " " + nombreUsuario3);
                                }
                                else if (busquedaCedula == ccUsuario4)
                                {
                                    Console.WriteLine("Usuario encontrado: " + ccUsuario4 + " " + nombreUsuario4);
                                }
                                else if (busquedaCedula == ccUsuario5)
                                {
                                    Console.WriteLine("Usuario encontrado: " + ccUsuario5 + " " + nombreUsuario5);
                                }
                                else
                                {
                                    Console.WriteLine("Usuario no encontrado");
                                }
                                break;
                            case 4:
                                Console.WriteLine("regresar al menú principal");
                                Console.WriteLine("------------------------MENÚ------------------------");
                                Console.WriteLine("1. Gestión de usuarios      2. Gestion de artículos");
                                Console.WriteLine("3. Gestión de ventas        4. Salir del programa");
                                Console.WriteLine("-----------------------------------------------------");
                                break;
                            default:
                                Console.WriteLine("Ingrese una opción valida");
                                break;

                        }
                        break;
                    case 2:
                        Console.WriteLine("Selecciono la opción: Gestión de artículos");
                        Console.WriteLine("Bienvenido al modulo Gestión de artículos");
                        Console.WriteLine("Ingrese nombre del articulo 1");
                        string articulo1 = Console.ReadLine();
                        Console.WriteLine("Ingrese precio unitario del articulo 1");
                        int precioArt1 = int.Parse(Console.ReadLine());
                        Console.WriteLine("Ingrese nombre del articulo 2");
                        string articulo2 = Console.ReadLine();
                        Console.WriteLine("Ingrese precio unitario del articulo 2");
                        int precioArt2 = int.Parse(Console.ReadLine());
                        Console.WriteLine("Ingrese nombre del articulo 3");
                        string articulo3 = Console.ReadLine();
                        Console.WriteLine("Ingrese precio unitario del articulo 3");
                        int precioArt3 = int.Parse(Console.ReadLine());
                        Console.WriteLine("Ingrese nombre del articulo 4");
                        string articulo4 = Console.ReadLine();
                        Console.WriteLine("Ingrese precio unitario del articulo 4");
                        int precioArt4 = int.Parse(Console.ReadLine());
                        Console.WriteLine("Ingrese nombre del articulo 5");
                        string articulo5 = Console.ReadLine();
                        Console.WriteLine("Ingrese precio unitario del articulo 5");
                        int precioArt5 = int.Parse(Console.ReadLine());
                        Console.WriteLine("-----------------------------------------------------");
                        Console.WriteLine("Menú de opciones del modulo");
                        Console.WriteLine("1. Ver lista de artículos");
                        Console.WriteLine("2. Nuevo artículo");
                        Console.WriteLine("3. Editar información del artículo (buscar por id)");
                        Console.WriteLine("4. Salir de Gestión de articulos (Menú principal)");
                        Console.WriteLine("-----------------------------------------------------");
                        Console.WriteLine("Seleccione una opción");
                        opcion = int.Parse(Console.ReadLine());

                        switch (opcion)
                        {
                            case 1:
                                Console.WriteLine("Lista de artículos:");
                                Console.WriteLine(articulo1 + " " + precioArt1);
                                Console.WriteLine(articulo2 + " " + precioArt2);
                                Console.WriteLine(articulo3 + " " + precioArt3);
                                Console.WriteLine(articulo4 + " " + precioArt4);
                                Console.WriteLine(articulo5 + " " + precioArt5);
                                break;
                            case 2:
                                Console.WriteLine("Ingrese nombre del artículo 6: ");
                                string articulo6 = Console.ReadLine();
                                Console.WriteLine("Ingrese precio unitario del articulo 6: ");
                                int precioArt6 = int.Parse(Console.ReadLine());
                                break;
                            case 3:
                                Console.WriteLine("Ingrese nombre el artículo: ");
                                string busquedaArticulo = Console.ReadLine();
                                if (busquedaArticulo == articulo1)
                                {
                                    Console.WriteLine("Articulo encontrado: " + articulo1 + " " + precioArt1);
                                }
                                else if (busquedaArticulo == articulo2)
                                {
                                    Console.WriteLine("Articulo encontrado: " + articulo2 + " " + precioArt2);
                                }
                                else if (busquedaArticulo == articulo3)
                                {
                                    Console.WriteLine("Articulo encontrado: " + articulo3 + " " + precioArt3);
                                }
                                else if (busquedaArticulo == articulo4)
                                {
                                    Console.WriteLine("Articulo encontrado: " + articulo4 + " " + precioArt4);
                                }
                                else if (busquedaArticulo == articulo5)
                                {
                                    Console.WriteLine("Articulo encontrado: " + articulo5 + " " + precioArt5);
                                }
                                else
                                {
                                    Console.WriteLine("Articulo no encontrado");
                                }
                                break;
                            case 4:
                                Console.WriteLine("regresar al menú principal");
                                Console.WriteLine("------------------------MENÚ------------------------");
                                Console.WriteLine("1. Gestión de usuarios      2. Gestion de artículos");
                                Console.WriteLine("3. Gestión de ventas        4. Salir del programa");
                                Console.WriteLine("-----------------------------------------------------");
                                break;
                            default:
                                Console.WriteLine("Ingrese una opción valida");
                                break;
                        }
                        break;
                    case 3:

                        Console.WriteLine("Selecciono la opción: Gestión de ventas");
                        Console.WriteLine("Bienvenido al modulo Gestión de ventas");
                        Console.WriteLine("Ingrese nombre del articulo 1");
                        string articulo_a_revisar = Console.ReadLine();
                        Console.WriteLine("Ingrese existencia del articulo");
                        int existencia = int.Parse(Console.ReadLine());
                        Console.WriteLine("-----------------------------------------------------");
                        Console.WriteLine("Menú de opciones del modulo");
                        Console.WriteLine("1. Registrar venta");
                        Console.WriteLine("2. Salir de Gestión de venta (Menú principal)");
                        Console.WriteLine("-----------------------------------------------------");
                        Console.WriteLine("Seleccione una opción");
                        opcion = int.Parse(Console.ReadLine());

                        switch (opcion)
                        {
                            case 1:
                                Console.WriteLine("Artículo a comprar: " + articulo_a_revisar);
                                Console.WriteLine("Ingrese la cantidad de unidades a comprar: ");
                                int cantidad = int.Parse(Console.ReadLine());
                                if (cantidad < existencia)
                                {
                                    Console.WriteLine("Usted puede comprar el artículo.");
                                }
                                else
                                    Console.WriteLine("No hay cantidad suficiente del artículo.");
                                    break;
                            case 2:
                                Console.WriteLine("regresar al menú principal");
                                Console.WriteLine("------------------------MENÚ------------------------");
                                Console.WriteLine("1. Gestión de usuarios      2. Gestion de artículos");
                                Console.WriteLine("3. Gestión de ventas        4. Salir del programa");
                                Console.WriteLine("-----------------------------------------------------");
                                break;
                            default:
                                Console.WriteLine("Ingrese una opción valida");
                                break;
                        }
                        break;
                    case 4:
                        Console.WriteLine("Selecciono la opción: Salir del programa");
                        Console.WriteLine("Se ha cerrado sesión en el programa");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Error de autenticación");
            }
            Console.WriteLine("Presione cualquier tecla para salir.");
            Console.ReadKey();
        }
    }
}


