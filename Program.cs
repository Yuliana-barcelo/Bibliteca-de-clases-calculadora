using System;
using Calculadora.Logica;


namespace Calculadora.Consola{
    
    class Program{

        static void Main(string []args){
            Console.WriteLine("=== CALCULADORA BASICA ===");
           Console.Write("Digite el numero 1 -> ");
            float n1 = float.Parse(Console.ReadLine()!);

            Console.Write("Digite el numero 2 -> ");
            float n2 = float.Parse(Console.ReadLine()!);


            OperacionesBasicas Calcu = new OperacionesBasicas();
            Calcu.Sumar(n1,n2);
            Calcu.Restar(n1,n2);



        }

        
        

    
    }
    
}