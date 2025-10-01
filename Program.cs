using System;
public abstract class Figura
{
    //MÉTODO ABSTRACTO-> Debe ser implementado por las clases hijas
    public abstract double CalcularArea();
}

// CLASE CUADRADO QUE HEREDA DE FIGURA
public class Cuadrado : Figura
{
    // ATRIBUTO: longitud del lado
    private double lado;

    // CONSTRUCTOR
    public Cuadrado(double lado)
    {
        this.lado = lado;
    }

    // IMPLEMENTACIÓN DEL MÉTODO ABSTRACTO
    public override double CalcularArea()
    {
        return lado * lado; // Área = lado^2
    }
}

// CLASE TRIANGULO QUE HEREDA DE FIGURA
public class Triangulo : Figura
{
    // ATRIBUTOS: base y altura
    private double baseTriangulo;
    private double altura;

    // CONSTRUCTOR
    public Triangulo(double baseTriangulo, double altura)
    {
        this.baseTriangulo = baseTriangulo;
        this.altura = altura;
    }

    // IMPLEMENTACIÓN DEL MÉTODO ABSTRACTO
    public override double CalcularArea()
    {
        return (baseTriangulo * altura) / 2; // Área = (base * altura)/2
    }
}

class Program
{
    static void Main()
    {
        // CREACIÓN DE UN CUADRADO
        Cuadrado cuadrado = new Cuadrado(5);
        Console.WriteLine($"Área del cuadrado: {cuadrado.CalcularArea()}");

        // CREACIÓN DE UN TRIÁNGULO
        Triangulo triangulo = new Triangulo(2, 2);
        Console.WriteLine($"Área del triángulo: {triangulo.CalcularArea()}");
    }
}

