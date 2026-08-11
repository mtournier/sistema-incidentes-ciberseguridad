using Dominio;
namespace AplicacionDeConsola
{
    internal class Program
    {
        private static Sistema sistema = new Sistema();

        static void Main(string[] args)
        {
            Console.WriteLine("Bienvenido al Sistema de Gestión de Incidentes de Ciberseguridad!");

            bool terminar = false;
            while (!terminar)

            {
                string menu = "\n=== MENU PRINCIPAL ===\n" +
                              "1 - Listado de personas con sus activos\n" +
                              "2 - Listado de incidentes de una persona afectada\n" +
                              "3 - Hacer el alta de una persona\n" +
                              "4 - Listado de activos sin backup\n" +
                              "0 - Salir";

                int seleccion = SolicitarInt(menu);

                switch (seleccion)
                {
                    case 0:
                        Console.WriteLine("Hasta luego!");
                        break;
                    case 1:
                        ListarPersonasConActivos();
                        break;
                    case 2:
                        ListarIncidentesDePersona();
                        break;
                    case 3:
                        AltaPersona();
                        break;
                    case 4:
                        ListarActivosSinBackup();
                        break;
                    default:
                        Console.WriteLine("Debe ingresar un número entre 0 y 4");
                        break;
                }
                terminar = seleccion == 0;
            }
        }

        // Opción 1 — llama a ObtenerPersonasConSusActivos()
        static void ListarPersonasConActivos()
        {
            Console.WriteLine("\n=== PERSONAS Y SUS ACTIVOS ===");
            foreach (Persona unaPersona in sistema.ObtenerPersonasConSusActivos())
            {
                Console.WriteLine(unaPersona);
            }
        }

        // Opción 2 — llama a ObtenerIncidentesDePersona()
        static void ListarIncidentesDePersona()
        {
            try
            {
                Console.WriteLine("\n=== LISTA DE INCIDENTES DE LA PERSONA AFECTADA ===");
                List<Persona> personas = sistema.Personas;
                for (int i = 0; i < personas.Count; i++)
                {
                    Console.WriteLine((i + 1) + "- " + personas[i]);
                }
                int opcion = SolicitarInt("Seleccione persona por su indice numérico.");
                if (opcion < 1 || opcion > personas.Count) throw new Exception("Debe seleccionar una opción válida.");
                Persona seleccionada = personas[opcion - 1];
                List<Incidente> incidentes = sistema.ObtenerIncidentesDePersona(seleccionada);
                if (incidentes.Count == 0)
                {
                    Console.WriteLine("La persona no tiene incidentes.");
                }
                else
                {
                    foreach (Incidente unIncidente in incidentes)
                    {
                        Console.WriteLine(unIncidente);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        // Opción 3 — llama a AltaPersona()
        static void AltaPersona()
        {
            //si falla vuelve a pedir los datos automáticamente hasta que sean correctos
            bool noEsCorrecto = true;
            while (noEsCorrecto)
            {
                try
                {
                    string cedula = SolicitarString("Ingrese cédula:");
                    string nombre = SolicitarString("Ingrese nombre:");
                    string email = SolicitarString("Ingrese email:");
                    string telefono = SolicitarString("Ingrese teléfono:");

                    Persona nueva = new Persona(cedula, nombre, email, telefono, new List<Cuenta>());
                    sistema.AltaPersona(nueva);
                    Console.WriteLine("Persona agregada correctamente.");
                    noEsCorrecto = false;
                }
                catch
                {
                    Console.WriteLine("Error al agregar la persona. Verifique los datos ingresados.");
                }
            }
        }

        // Opción 4 — llama a ActivosQueCarecenDeBackup()
        static void ListarActivosSinBackup()
        {
            Console.WriteLine("\n=== ACTIVOS SIN BACKUP ===");
            List<Activo> activos = sistema.ActivosQueCarecenDeBackup();
            if (activos.Count == 0)
            {
                Console.WriteLine("Todos los activos tienen backup.");
                return;
            }
            foreach (Activo unActivo in activos)
            {
                Console.WriteLine(unActivo);
            }
        }

        // MÉTODOS AUXILIARES

        static int SolicitarInt(string mensaje)
        {
            int aRetornar = 0;
            bool noEsCorrecto = true;
            while (noEsCorrecto)
            {
                Console.WriteLine(mensaje);
                try
                {
                    aRetornar = int.Parse(Console.ReadLine());
                    noEsCorrecto = false;
                }
                catch
                {
                    Console.WriteLine("Ingrese un número válido.");
                }
            }
            return aRetornar;
        }

        static string SolicitarString(string mensaje)
        {
            string aRetornar = "";
            bool noEsCorrecto = true;
            while (noEsCorrecto)
            {
                Console.WriteLine(mensaje);
                aRetornar = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(aRetornar))
                    noEsCorrecto = false;
                else
                    Console.WriteLine("El valor no puede estar vacío.");
            }
            return aRetornar;
        }
    }
}
