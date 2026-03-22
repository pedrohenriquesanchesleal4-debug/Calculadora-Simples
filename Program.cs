namespace aula06
{ 
    
    public class Program
    {
        
        public static void Main()
        {
            Console.WriteLine("========Calculadora Simples========");
            Console.WriteLine("Digite o primeiro numero: ");
            double num1 = Convert.ToDouble(Console.ReadLine());


            Console.WriteLine("Digite o Segundo numero: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

         while (true)
        {        
            Console.WriteLine("=========Escolha a operação=========");
            Console.WriteLine("1 - Soma (+)");
            Console.WriteLine("2 - Subtração (-)");
            Console.WriteLine("3 - Multiplicação (*)");
            Console.WriteLine("4 - Divisão (/)");
            Console.WriteLine("5 - Sair");
            Console.WriteLine("Digite o numero da operação desejada: ");
            int operacao = Convert.ToInt32(Console.ReadLine());
            
            double resultado = 0;

            if (operacao == 1)
            {
                 resultado = num1 + num2;
                Console.WriteLine("/n O resultado da soma e : " + resultado);
                
            }
            else if (operacao == 2)
            {
                resultado = num1 - num2;
                Console.WriteLine(" O resultado da subtracao e : " + resultado);
                
            }
            else if (operacao == 3)
            {
                resultado = num1 * num2;
                Console.WriteLine("O resultado da multiplicacao e : " + resultado);
                
            }
            else if (operacao == 4)
            {
              if (num2 != 0)
                {
                    resultado = num1 / num2;
                    Console.WriteLine("o resultado da divisao e :" + resultado);
                    

                }
                 else
                {
                    Console.WriteLine("Erro: nao e possivel dividir" + num1 +" por zero.");
                    

                } 
                


            
            }
             else if (operacao == 5)
            {
               Console.WriteLine("Saindo da calculadora.");
               
                break;
            }
        }

            }


             
        

        }











    }

