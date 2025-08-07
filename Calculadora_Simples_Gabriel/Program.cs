using System;

class CalculadoraSimples
{
    static void Main()
    {
        Console.WriteLine("Digite o primeiro número:");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Digite o segundo número:");
        double num2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Digite o operador (+, -, *, /):");
        char operador = Convert.ToChar(Console.ReadLine());

        double resultado = 0;
        bool operacaoValida = true;

        switch (operador)
        {
            case '+':
                resultado = num1 + num2;
                break;
            case '-':
                resultado = num1 - num2;
                break;
            case '*':
                resultado = num1 * num2;
                break;
            case '/':
                if (num2 != 0)
                    resultado = num1 / num2;
                else
                {
                    operacaoValida = false;
                    Console.WriteLine("Erro: Divisão por zero não é permitida.");
                }
                break;
            default:
                operacaoValida = false;
                Console.WriteLine("Operador inválido. Use apenas +, -, * ou /.");
                break;
        }

        if (operacaoValida)
            Console.WriteLine($"Resultado da operação: {num1} {operador} {num2} = {resultado}");

        Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
    }
}
