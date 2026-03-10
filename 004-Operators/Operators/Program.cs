using System;

namespace Program
{
   class Program
   {
       static void Main(string[] args)
       {
           int Num1, Num2, result;
           char option;

           Console.Write("Coloque o primeiro número: ");
           Num1 = Convert.ToInt32(Console.ReadLine());
           Console.Write("Coloque o segundo número: ");
           Num2 = Convert.ToInt32(Console.ReadLine());

           Console.WriteLine("Menu Principal");
        Console.WriteLine("1. Adição");
        Console.WriteLine("2. Subtração");
        Console.WriteLine("3. Multiplicação");
        Console.WriteLine("4. Divisão");
        Console.WriteLine("5. Módulo (resto da divisão)");
        Console.WriteLine("6. Incremento e Decremento");
        Console.WriteLine("7. Operadores lógicos");
        Console.WriteLine("8. Operadores de comparação");
        Console.Write("Digite a operação que deseja realizar: ");

        option = Convert.ToChar(Console.ReadLine());

        switch (option)
        {
            case '1':
                result = Num1 + Num2;
                Console.WriteLine("O resultado da Adição é: {0}", result);
                break;

            case '2':
                result = Num1 - Num2;
                Console.WriteLine("O resultado da Subtração é: {0}", result);
                break;

            case '3':
                result = Num1 * Num2;
                Console.WriteLine("O resultado da Multiplicação é: {0}", result);
                break;

            case '4':
                if (Num2 == 0)
                {
                    Console.WriteLine("Erro: Divisão por zero");
                }
                else
                {
                    result = Num1 / Num2;
                    Console.WriteLine("O resultado da Divisão é: {0}", result);
                }
                break;

            case '5':
                result = Num1 % Num2;
                Console.WriteLine("O resto da Divisão (Módulo) é: {0}", result);
                break;

            case '6':
                Console.WriteLine("Incrementando Num1 em 1: {0}", ++Num1);  // Pré-incremento
                Console.WriteLine("Decrementando Num2 em 1: {0}", Num2--);  // Pós-decremento
                break;

            case '7':
                bool isEqual = Num1 == Num2;
                Console.WriteLine("Os números são iguais? {0}", isEqual);

                bool isNotGreater = !(Num1 > Num2);
                Console.WriteLine("Num1 NÃO é maior que Num2? {0}", isNotGreater);
                break;

            case '8':
                Console.WriteLine("Num1 é maior que Num2? {0}", Num1 > Num2);
                Console.WriteLine("Num1 é menor ou igual a Num2? {0}", Num1 <= Num2);
                break;

            default:
                Console.WriteLine("Opção inválida");
                break;
           }

           Console.ReadLine();
       }
   }
}
