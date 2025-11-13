using System;
using System.Collections.Generic;

namespace SistemaGestionNotas
{
    public class Matricula : ICalculoNota
    {
        public Alumno Alumno { get; set; }
        public Asignatura Asignatura { get; set; }
        public List<double> NotasParciales { get; set; }

        public Matricula(Alumno alumno, Asignatura asignatura)
        {
            Alumno = alumno;
            Asignatura = asignatura;
            NotasParciales = new List<double>();
        }

        public double CalcularNotaFinal()
        {
            double suma = 0;
            foreach (double nota in NotasParciales)
            {
                suma += nota;
            }
            return suma;
        }

        public double CalcularNotaFinal(double n1, double n2, double n3)
        {
            return n1 + n2 + n3;
        }

        public string ObtenerMensajeNota(double notaFinal)
        {
            if (notaFinal >= 0 && notaFinal <= 59)
                return "Reprobado";
            else if (notaFinal >= 60 && notaFinal <= 79)
                return "Bueno";
            else if (notaFinal >= 80 && notaFinal <= 89)
                return "Muy Bueno";
            else if (notaFinal >= 90 && notaFinal <= 100)
                return "Sobresaliente";
            else
                return "Nota fuera de rango";
        }

        public void ValidarNotas(double n1, double n2, double n3)
        {
            if ((n1 + n2) > 30)
                throw new ArgumentException($"Error: La suma del primer parcial ({n1}) y segundo parcial ({n2}) no puede ser mayor a 30. Suma actual: {n1 + n2}");

            if (n3 > 40)
                throw new ArgumentException($"Error: La nota del tercer parcial ({n3}) no puede ser mayor a 40.");

            if (n1 < 0 || n2 < 0 || n3 < 0)
                throw new ArgumentException("Error: Las notas no pueden ser negativas.");

            if (n1 > 15)
                throw new ArgumentException($"Error: La nota del primer parcial ({n1}) no puede ser mayor a 15.");

            if (n2 > 15)
                throw new ArgumentException($"Error: La nota del segundo parcial ({n2}) no puede ser mayor a 15.");
        }
    }
}