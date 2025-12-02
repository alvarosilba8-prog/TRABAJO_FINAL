using System.Threading;
using System;

namespace SistemaContraIncendio_SCI
{
    internal class Program
    {
        static bool alarmaActiva = false;
        static string estadoAlarma = "NORMAL";
        static bool energiaPrincipal = true;
        static bool energiaRespaldo = false;

        static void Main(string[] args)
        {
            menu();
        }

        // ====================================================
        // MENÚ PRINCIPAL
        // ====================================================
        static void menu()
        {
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("===== SISTEMA CONTRA INCENDIOS (SCI) =====");
                Console.WriteLine("UNIVERSIDAD PRIVADA DEL NORTE – UPN");
                Console.WriteLine("CURSO: Fundamentos de Algoritmos");
                Console.WriteLine("Silva Barrantes Alvaro Agustin N00407287");
                Console.WriteLine("Sangay Chacon Jose Fernando    N00325063");
                Console.WriteLine("Juape Altamirano Ronal         N00432474");
                Console.WriteLine("Chavez Cortez Jose Luis        N00458089");
                Console.WriteLine(DateTime.Now);
                Console.ResetColor();
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("1. Mostrar dibujo del sistema");
                Console.WriteLine("2. Lista de sensores");
                Console.WriteLine("3. Activar alarma");
                Console.WriteLine("4. Desactivar alarma");
                Console.WriteLine("5. Estación manual");
                Console.WriteLine("6. Falla de energía principal");
                Console.WriteLine("7. Restaurar energía principal");
                Console.WriteLine("8. Probar sistema");
                Console.WriteLine("9. Salir");
                Console.Write("Seleccione una opción: ");

                opcion = LeerNumero();
                Console.Clear();

                switch (opcion)
                {
                    case 1:
                        DibujoSistema();
                        Console.WriteLine(DateTime.Now);
                        break;
                    case 2:
                        ListaSensores();
                        Console.WriteLine(DateTime.Now);
                        break;
                    case 3:
                        ActivarAlarma();
                        Console.WriteLine(DateTime.Now);
                        break;
                    case 4:
                        DesactivarAlarma();
                        Console.WriteLine(DateTime.Now);
                        break;
                    case 5:
                        EstacionManual();
                        Console.WriteLine(DateTime.Now);
                        break;
                    case 6:
                        FallaEnergia();
                        Console.WriteLine(DateTime.Now);
                        break;
                    case 7:
                        RestaurarEnergia();
                        Console.WriteLine(DateTime.Now);
                        break;
                    case 8:
                        ProbarSistema();
                        Console.WriteLine(DateTime.Now);
                        break;
                    case 9:
                        Console.WriteLine("Saliendo del sistema...");
                        Console.WriteLine(DateTime.Now);
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        Console.WriteLine(DateTime.Now);
                        break;
                }

                if (opcion != 9)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 9);
        }

        // ====================================================
        // FUNCIONES UTILITARIAS
        // ====================================================
        static int LeerNumero()
        {

            int num;
            while (!int.TryParse(Console.ReadLine(), out num))
            {
                Console.WriteLine("Ingrese solo números:");
            }
            return num;
        }

        // ====================================================
        // DIBUJO DEL SISTEMA
        // ====================================================
        static void DibujoSistema()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("===== DIAGRAMA DEL SISTEMA =====\n");
            Console.ResetColor();

            Console.WriteLine("          [ SENSOR DE HUMO ]");
            Console.WriteLine("                   |");
            Console.WriteLine("                   V");
            Console.WriteLine("          [ PANEL CENTRAL ] ---> [ SIRENA ]");
            Console.WriteLine("                   |");
            Console.WriteLine("                   V");
            Console.WriteLine("         [ SENSOR DE TEMPERATURA ]");
        }

        // ====================================================
        // LISTA DE SENSORES
        // ====================================================
        static void ListaSensores()
        {
            Console.WriteLine("Sensores instalados:");
            Console.WriteLine("- Sensor de humo");
            Console.WriteLine("- Sensor de temperatura");
            Console.WriteLine("- Estación manual (pull station)");
        }

        // ====================================================
        // ACTIVAR ALARMA
        // ====================================================
        static void ActivarAlarma()
        {
            Console.WriteLine("== Activar alarma ==");
            Console.WriteLine("1. Sensor de humo");
            Console.WriteLine("2. Sensor de temperatura");
            Console.Write("Opción: ");

            int tipo = LeerNumero();

            Console.WriteLine("\nProcesando...");
            BarraCarga();

            if (tipo == 1)
            {
                Console.WriteLine("Sensor de humo detectó partículas.");
                estadoAlarma = "ALERTA POR HUMO";
                alarmaActiva = true;
                Console.Beep(1000, 5000);
                LuzEstroboscopica();
                AspersoresSimulados();
            }
            else if (tipo == 2)
            {
                Console.WriteLine("Sensor de temperatura detectó calor elevado.");
                estadoAlarma = "ALERTA POR TEMPERATURA";
                alarmaActiva = true;
                Console.Beep(1000, 5000);
                LuzEstroboscopica();
                AspersoresSimulados();
            }
            else
            {
                Console.WriteLine("Opción inválida.");
                return;
            }

            Console.WriteLine("\n*** ALERTA ACTIVADA ***");
            Console.WriteLine("Estado actual: " + estadoAlarma);
        }

        static void BarraCarga()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.Write("#");
                Thread.Sleep(100);
            }
            Console.WriteLine();
        }

        // ====================================================
        // DESACTIVAR ALARMA
        // ====================================================
        static void DesactivarAlarma()
        {
            if (!alarmaActiva)
            {
                Console.WriteLine("La alarma no está activa.");
                return;
            }

            Console.WriteLine("Desactivando alarma...");
            BarraCarga();

            alarmaActiva = false;
            estadoAlarma = "NORMAL";
            Console.Beep(1000, 5000);

            Console.WriteLine("Alarma apagada.");
        }

        // ====================================================
        // ESTACIÓN MANUAL
        // ====================================================
        static void EstacionManual()
        {
            Console.WriteLine("===== ESTACIÓN MANUAL =====");
            Console.WriteLine("El usuario jaló la palanca.");

            BarraCarga();

            alarmaActiva = true;
            estadoAlarma = "ALERTA MANUAL";

            Console.Beep(1000, 5000);
            LuzEstroboscopica();
            AspersoresSimulados();

            Console.WriteLine("\nEstado: " + estadoAlarma);
        }

        // ====================================================
        // ENERGÍA
        // ====================================================
        static void FallaEnergia()
        {
            if (!energiaPrincipal)
            {
                Console.WriteLine("Ya está en energía de respaldo.");
                return;
            }

            energiaPrincipal = false;
            energiaRespaldo = true;

            Console.WriteLine("Falla en energía principal.");
            Console.WriteLine("Pasando a respaldo...");
            Console.Beep(1000, 5000);
        }

        static void RestaurarEnergia()
        {
            if (energiaPrincipal)
            {
                Console.WriteLine("La energía principal ya está activa.");
                return;
            }

            energiaPrincipal = true;
            energiaRespaldo = false;

            Console.WriteLine("Energía principal restaurada.");
            Console.Beep(1000, 5000);
        }

        // ====================================================
        // LUZ ESTROBOSCÓPICA
        // ====================================================
        static void LuzEstroboscopica()
        {
            for (int i = 0; i < 4; i++)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("¡¡ LUZ ESTROBOSCÓPICA ACTIVADA !!");
                Console.ResetColor();
                Thread.Sleep(150);
                Console.Clear();
            }
        }

        // ====================================================
        // ASPERSORES SIMULADOS
        // ====================================================
        static void AspersoresSimulados()
        {
            Console.WriteLine("\nActivando aspersores...");
            Thread.Sleep(400);
            Console.WriteLine(" Agua liberada ");
        }

        // ====================================================
        // PRUEBA DEL SISTEMA
        // ====================================================
        static void ProbarSistema()
        {
            Console.WriteLine("===== PRUEBA DEL SISTEMA =====");

            Console.WriteLine("Estado del sistema : " + estadoAlarma);
            Console.WriteLine("Alarma activa      : " + (alarmaActiva ? "SÍ" : "NO"));
            Console.WriteLine("Energía principal  : " + (energiaPrincipal ? "ACTIVA" : "CAIDA"));
            Console.WriteLine("Energía de respaldo: " + (energiaRespaldo ? "ACTIVA" : "NO"));

            Console.WriteLine("\nPrueba completada.");
        }
    }
}