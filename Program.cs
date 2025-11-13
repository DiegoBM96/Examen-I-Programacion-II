using System;
using System.Collections.Generic;

namespace SistemaGestionNotas{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║     SISTEMA DE GESTIÓN DE NOTAS - PROGRAMACIÓN II       ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
            Console.WriteLine();

            // ⚠️ CAMBIA ESTOS DATOS POR LOS TUYOS
            Alumno alumno = new Alumno(
                "Diego Raul Barahona Murillo",           // Pon tu nombre real
                "T32521033",           // Pon tu número de cuenta
                "diego_raul@unitec.edu"             // Pon tu correo institucional
            );

            Asignatura asignatura = new Asignatura(
                "Programación II",
                "Roger Ivan Gurdian Castillo",            // Pon el nombre de tu docente
                "Lunes, Miércoles, y Viernes 6:00 PM - 7:30 PM"
            );

            Matricula matricula = new Matricula(alumno, asignatura);

            double nota1 = 0, nota2 = 0, nota3 = 0;
            bool notasValidas = false;

            Console.WriteLine("══════════════════════════════════════════════════════════");
            Console.WriteLine("INFORMACIÓN DEL ALUMNO:");
            Console.WriteLine($"Nombre: {alumno.Nombre}");
            Console.WriteLine($"Número de Cuenta: {alumno.NumeroCuenta}");
            Console.WriteLine($"Email: {alumno.Email}");
            Console.WriteLine();
            Console.WriteLine("INFORMACIÓN DE LA ASIGNATURA:");
            Console.WriteLine($"Asignatura: {asignatura.NombreAsignatura}");
            Console.WriteLine($"Docente: {asignatura.NombreDocente}");
            Console.WriteLine($"Horario: {asignatura.Horario}");
            Console.WriteLine("══════════════════════════════════════════════════════════");
            Console.WriteLine();

            while (!notasValidas)
            {
                try
                {
                    Console.Write("Ingrese la nota del PRIMER parcial (máximo 15): ");
                    string input1 = Console.ReadLine();
                    nota1 = double.Parse(input1);

                    Console.Write("Ingrese la nota del SEGUNDO parcial (máximo 15): ");
                    string input2 = Console.ReadLine();
                    nota2 = double.Parse(input2);

                    Console.Write("Ingrese la nota del TERCER parcial (máximo 40): ");
                    string input3 = Console.ReadLine();
                    nota3 = double.Parse(input3);

                    matricula.ValidarNotas(nota1, nota2, nota3);

                    notasValidas = true;

                    matricula.NotasParciales.Clear();
                    matricula.NotasParciales.Add(nota1);
                    matricula.NotasParciales.Add(nota2);
                    matricula.NotasParciales.Add(nota3);

                    Console.WriteLine("\n✓ Las notas han sido validadas correctamente.\n");
                }
                catch (FormatException ex)
                {
                    Console.WriteLine("\n✗ ERROR DE FORMATO: Debe ingresar un número válido.");
                    Console.WriteLine($"   Detalles: {ex.Message}");
                    Console.WriteLine("   Por favor, intente nuevamente.\n");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"\n✗ ERROR DE VALIDACIÓN: {ex.Message}");
                    Console.WriteLine("   Por favor, intente nuevamente con valores válidos.\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n✗ ERROR INESPERADO: {ex.Message}");
                    Console.WriteLine("   Por favor, intente nuevamente.\n");
                }
            }

            Console.WriteLine("══════════════════════════════════════════════════════════");
            Console.WriteLine("RESULTADOS DEL CÁLCULO DE NOTAS");
            Console.WriteLine("══════════════════════════════════════════════════════════");
            
            double notaFinalInterfaz = matricula.CalcularNotaFinal();
            Console.WriteLine("\n1. MÉTODO DE LA INTERFAZ (sin parámetros):");
            Console.WriteLine("   ────────────────────────────────────────");
            Console.WriteLine($"   • Primer Parcial:  {nota1:F2} puntos");
            Console.WriteLine($"   • Segundo Parcial: {nota2:F2} puntos");
            Console.WriteLine($"   • Tercer Parcial:  {nota3:F2} puntos");
            Console.WriteLine($"   • NOTA FINAL:      {notaFinalInterfaz:F2} puntos");
            Console.WriteLine($"   • CALIFICACIÓN:    {matricula.ObtenerMensajeNota(notaFinalInterfaz)}");

            double notaFinalSobrecarga = matricula.CalcularNotaFinal(nota1, nota2, nota3);
            Console.WriteLine("\n2. MÉTODO SOBRECARGADO (con parámetros):");
            Console.WriteLine("   ────────────────────────────────────────");
            Console.WriteLine($"   • Primer Parcial:  {nota1:F2} puntos");
            Console.WriteLine($"   • Segundo Parcial: {nota2:F2} puntos");
            Console.WriteLine($"   • Tercer Parcial:  {nota3:F2} puntos");
            Console.WriteLine($"   • NOTA FINAL:      {notaFinalSobrecarga:F2} puntos");
            Console.WriteLine($"   • CALIFICACIÓN:    {matricula.ObtenerMensajeNota(notaFinalSobrecarga)}");

            Console.WriteLine("\n══════════════════════════════════════════════════════════");
            Console.WriteLine("RESUMEN FINAL");
            Console.WriteLine("══════════════════════════════════════════════════════════");
            Console.WriteLine($"Alumno: {alumno.Nombre}");
            Console.WriteLine($"Asignatura: {asignatura.NombreAsignatura}");
            Console.WriteLine($"Nota Final: {notaFinalInterfaz:F2}/100");
            
            string estado = matricula.ObtenerMensajeNota(notaFinalInterfaz);
            Console.WriteLine($"Estado: {estado}");
            
            if (estado == "Reprobado")
                Console.WriteLine("\n⚠ El alumno debe repetir la asignatura.");
            else
                Console.WriteLine("\n✓ El alumno ha aprobado la asignatura.");

            Console.WriteLine("\n══════════════════════════════════════════════════════════");
            Console.WriteLine("Presione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}