string nome;
int idade;
string cidade;
string areadaprogramacao;
string hobbies;

Console.WriteLine("Digite seu nome:");
nome = Console.ReadLine();

Console.WriteLine("Digite sua idade:");
idade = Convert.ToInt16(Console.ReadLine());

Console.WriteLine("Digite sua cidade:");
cidade = Console.ReadLine();

Console.WriteLine("Digite a área de programação que você mais gosta:");
areadaprogramacao = Console.ReadLine();

Console.WriteLine("Digite seus hobbies:");
hobbies = Console.ReadLine();



Console.WriteLine($" Olá, eu sou a {nome}! Tenho {idade} anos, moro em {cidade}, minha área de programação preferida é {areadaprogramacao}, e tenho os hobbies de {hobbies}.");

// Ex2 //
Console.WriteLine("Digite uma letra:");
char letra = char.Parse(Console.ReadLine());
Console.WriteLine($"Você digitou a letra: {letra}\n");

// Ex 3 //
Console.WriteLine("Digite o primeiro número:");
int num1 = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o segundo número:");
int num2 = int.Parse(Console.ReadLine());

int soma = num1 + num2;
Console.WriteLine($"A soma de {num1} + {num2} é: {soma}");