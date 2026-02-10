// Console.WriteLine("Coloque seu nome por favor");
// string nome1 = Console.ReadLine();

// Console.WriteLine("Agora coloque sua idade");
// int idade1 = int.Parse(Console.ReadLine());

// Console.WriteLine("Coloque o nome de outra pessoa por favor");
// string nome2 = Console.ReadLine();

// Console.WriteLine("Coloque a idade dela");
// int idade2 = int.Parse(Console.ReadLine());

// if(idade1 > idade2)
// {
//     Console.WriteLine( nome1 + " pessoa e a mais velha");
// }
// else if (idade1 == idade2)
// {
//     Console.WriteLine("Os dois tem a mesma idade");
// }
// else
// {
//     Console.WriteLine(nome2 +" pessoa e a mais velha");
// }


// 2

// Console.WriteLine("coloque seu usuario ");
// string usuario = Console.ReadLine();

// Console.WriteLine("coloque seu senha ");
// string senha = Console.ReadLine();

// int contador = 0;

// if (usuario == "admin" && senha == "1234")
// {
//     Console.WriteLine("usuario logado");
// }
// else
// {
//     Console.WriteLine("usuario ou senha invalidos, tente novamente");
//     usuario = Console.WriteLine();
//     senha = Console.WriteLine();

//     if (contador == 3)
//     {
//         break;
//     }
// }
// if (contador == 3)
// {
//     Console.WriteLine("usuario bloqueado");
// }
// else
// {
//     Console.WriteLine("usuario logado");
// }



//atividade 1

// Console.WriteLine("coloque um numero");
// int numero = int.Parse(Console.ReadLine());

// Console.WriteLine("coloque outro numero");
// int numero2 = int.Parse(Console.ReadLine());

// double soma = numero + numero2;
// Console.WriteLine("a soma desses numeros é = " + soma);

// double subtraçao = numero - numero2;
// Console.WriteLine("a subtraçao desses numeros é = " + subtraçao);

// double multiplicaçao = numero * numero2;
// Console.WriteLine("a multiplicaçao desses numeros é = " + multiplicaçao);

// double divisao = numero / numero2;
// Console.WriteLine("a divisao desses numeros é = " + divisao);


// Console.WriteLine("digite um numero");
// int numero = int.Parse(Console.ReadLine());

// double triplo = numero * 3;
// Console.WriteLine("o triplo desse numero é " + triplo);

// double dobro = numero * 2;
// Console.WriteLine("o dobro desse numero é " + dobro);


// Console.WriteLine("digite seu nome");
// string nome = Console.ReadLine();

// Console.WriteLine("boas vindas " + nome + "!!!!!");

// Console.WriteLine("digite sua idade");
// int idade = int.Parse(Console.ReadLine());

// double soma = idade + 10;
// Console.WriteLine("voce tera " + soma + " anos daqui a 10 anos");



//atividade 2 

// Console.WriteLine("digite um numero para vermos se é par ou ímpar");
// int numero = int.Parse(Console.ReadLine());

// if (numero % 2 == 0)
// {
//     Console.WriteLine("o numero é par");
// }
// else
// {
//      Console.WriteLine("o numero é impar");
// }


// Console.WriteLine("digite o primeiro numero");
// int numero = int.Parse(Console.ReadLine());

// Console.WriteLine("digite o segundo numero");
// int numero2 = int.Parse(Console.ReadLine());

// if (numero > numero2)
// {
//     Console.WriteLine("o primeiro numero é maior ");
// }
// else if (numero == numero2)
// {
//     Console.WriteLine("os 2 numeros sao iguais");
// }
// else
// {
//     Console.WriteLine("o segundo numero é maior ");
// }


// Console.WriteLine("digite a primeira nota");
// int nota1 = int.Parse(Console.ReadLine());

// Console.WriteLine("digite a segunda nota");
// int nota2 = int.Parse(Console.ReadLine());

// Console.WriteLine("digite a terceira nota");
// int nota3 = int.Parse(Console.ReadLine());

// double media = (nota1 + nota2 + nota3) / 3;

// if (media > 7)
// {
//     Console.WriteLine("voce esta aprovado!");
// }
// else if (media == 6)
// {
//     Console.WriteLine("voce esta de recuperaçao!!");
// }
// else
// {
//     Console.WriteLine("voce esta reprovado!!!");
// }


// Console.WriteLine("digite sua idade");
// int idade = int.Parse(Console.ReadLine());

// if (idade >= 18)
// {
//     Console.WriteLine("voce é maior de idade");
// }
// else if(idade >= 60)
// {
//      Console.WriteLine("voce é idoso");
// }
// else
// {
//      Console.WriteLine("voce é menor de idade");
// }


// Console.WriteLine("digite um numero");
// int numero = int.Parse(Console.ReadLine());

// if (numero >= 1)
// {
//     Console.WriteLine("o numero é postivo");
// }
// else if (numero == 0)
// {
//    Console.WriteLine("o numero é zero"); 
// }
// else
// {
//     Console.WriteLine("o numero é negativo");
// }



//atividade 3

// int i = 1;

// while (i <= 10)
// {
//     Console.WriteLine(i);
//     i++;
// }


// int i = 1;

// while (i <= 50)
// {
//     if (i % 2 == 0)
//     {
//         Console.WriteLine(i);
//     }
//     i++;
// }


// Console.WriteLine("digite um numero");
// int numero = int.Parse(Console.ReadLine());

// int i = 1;

// while(i <= 10)
// {
//     Console.WriteLine($"{numero} x {i} = {numero * i}");
//     i++;
// }


// int numero;
// int soma = 0;

// Console.WriteLine("digite um numero (0 para sair): ");
// numero = int.Parse(Console.ReadLine());

// while (numero != 0)
// {
//     soma += numero;

//     Console.Write("digite um numero (0 para sair): ");
//      numero = int.Parse(Console.ReadLine());

// }

// Console.WriteLine("a soma dos numeros é: " + soma);


// int contador = 0;
// int postivo = 0;

// while( contador < 5)
// {
//     Console.Write("digite um numero: ");
//     int numero = int.Parse(Console.ReadLine());

//     if(numero > 0)
//     {
//         postivo++;
//     }
//     contador++;
// }
// Console.WriteLine("a quantidade de numeros positivos é: " + postivo);



//atividade 4

//  Console.WriteLine(" MENU DE CÁLCULOS ");
//         Console.WriteLine("1 - Somar");
//         Console.WriteLine("2 - Subtrair");
//         Console.WriteLine("3 - Multiplicar");
//         Console.WriteLine("4 - Dividir");

//         Console.Write("\nEscolha uma opção (1-4): ");
//         string opcao = Console.ReadLine();

//         Console.Write("Informe o primeiro número: ");
//         double num1 = double.Parse(Console.ReadLine());

//         Console.Write("Informe o segundo número: ");
//         double num2 = double.Parse(Console.ReadLine());

//         switch (opcao)
//         {
//             case "1":
//                 Console.WriteLine($"Resultado: {num1} + {num2} = {num1 + num2}");
//                 break;
//             case "2":
//                 Console.WriteLine($"Resultado: {num1} - {num2} = {num1 - num2}");
//                 break;
//             case "3":
//                 Console.WriteLine($"Resultado: {num1} * {num2} = {num1 * num2}");
//                 break;
//             case "4":
//                 if (num2 != 0)
//                     Console.WriteLine($"Resultado: {num1} / {num2} = {num1 / num2}");
//                 else
//                     Console.WriteLine("Divisão por zero não permitida.");
//                 break;
//             default:
//                 Console.WriteLine("Opção inválida!");
//                 break;
//         }


// Console.WriteLine("digite um numero de 1 a 7");

// int dia = int.Parse(Console.ReadLine());

// switch (dia)
// {
//     case 1:
//         Console.WriteLine("domingo");
//         break;

//     case 2:
//         Console.WriteLine("sabado");
//         break;

//     case 3:
//         Console.WriteLine("sexta");
//         break;

//     case 4:
//         Console.WriteLine("quinta");
//         break;

//     case 5:
//         Console.WriteLine("quarta");
//         break;

//     case 6:
//         Console.WriteLine("terça");
//         break;

//     case 7:
//         Console.WriteLine("segunda");
//         break;
//     default:
//         Console.WriteLine("Número inválido!");
//         break;
// }


// Console.WriteLine("PRODUTOS");
// Console.WriteLine("1 - alimento");
// Console.WriteLine("2 - bebida");
// Console.WriteLine("3 - limpeza");

// Console.Write("digite o codigo do produto: ");

// int codigo = int.Parse(Console.ReadLine());

// switch (codigo)
// {
//     case 1:
//     Console.WriteLine("categoria alimento");
//     break;

//     case 2:
//     Console.WriteLine("categoria bebida");
//     break;

//     case 3:
//     Console.WriteLine("categoria limpeza");
//     break;
//     default:
//     Console.WriteLine("codigo invalido!");
//     break;
// }



//atividade 5

// double soma = 0;
// double maior = 0;
// int contador = 1;

// while (contador <= 10)
// {
//     Console.Write("digite o " + contador + "° numero: ");
//     double numero = double.Parse(Console.ReadLine());

//     soma += numero;

//     if (contador == 1)
//     {
//         maior = numero;
//     }
//     else if(numero > maior)
//     {
//         maior = numero;
//     }

//     contador++;
// }

// double media = soma / 10;

// Console.WriteLine("RESULTADO");
// Console.WriteLine("soma: " + soma);
// Console.WriteLine("media: " + media);
// Console.WriteLine("maior: " + maior);



// int soma = 0;
// int contador = 0;
// int idade = 0;

// Console.WriteLine("Digite as idades (digite um número negativo para sair):");

// while (true)
// {
//     Console.Write("Idade: ");
//     idade = int.Parse(Console.ReadLine());

//     if (idade < 0)
//     {
//         break; 
//     }

//     soma += idade;   
//     contador++;      
// }

// if (contador > 0)
// {
//     double media = (double)soma / contador;
//     Console.WriteLine("a media de idades é: " + media);
// }
// else
// {
//     Console.WriteLine("nenhuma idade valida!");
// }


// int numero = 0;
// int pares = 0;
// int impares = 0;

// Console.WriteLine("digite numeros(digite 0 para sair): ");

// while (true)
// {
//     Console.Write("numero: ");
//     numero = int.Parse(Console.ReadLine());

//     if (numero == 0) break;

//     if (numero % 2 == 0)
//     {
//         pares++;
//     }
//     else
//     {
//         impares++;
//     }
// }

// Console.WriteLine("RESULTADO");
// Console.WriteLine("Quantidade de numeros pares: " + pares);
// Console.WriteLine("Quantidade de numeros impares: " + impares);



//atividade 6

// int n6 = int.Parse(Console.ReadLine());
// bool primo = true;

// for (int i = 2; i < n6; i++)
// {
//     if (n6 % i == 0)
//         primo = false;
// }

// Console.WriteLine(primo ? "Primo" : "Não é primo");


// int n7 = int.Parse(Console.ReadLine());
// int fat = 1;

// for (int i = 1; i <= n7; i++)
//     fat *= i;

// Console.WriteLine(fat);


// int tentativas = 0;
// string senha;

// while (tentativas < 3)
// {
//     senha = Console.ReadLine();
//     if (senha == "123")
//     {
//         Console.WriteLine("Acesso permitido");
//         break;
//     }
//     tentativas++;
// }


int saldo = 1000;

while (saldo > 0)
{
    int saque = int.Parse(Console.ReadLine());
    if (saque <= saldo)
        saldo -= saque;
    else
        Console.WriteLine("Saldo insuficiente");
}