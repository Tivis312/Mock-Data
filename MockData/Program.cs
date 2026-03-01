Random aleatorio = new Random();

string [] primeiros = {
   "Ana", "Bruno", "Carla", "Diego", "Elisa",
    "Felipe", "Gabriela", "Henrique", "Isabela", "João"
};

string [] sobrenomes = {
    "Silva", "Santos", "Oliveira", "Souza", "Rodrigues",
    "Ferreira", "Alves", "Pereira", "Lima", "Gomes"
};

string [] dominios = {
    "gmail.com", "hotmail.com", "outlook.com", "yahoo.com.br"
};

string GerarNome()
{
    int iPrimeiro = aleatorio.Next(0, primeiros.Length);
    int iSobrenome = aleatorio.Next(0, sobrenomes.Length);

    string nome = primeiros[iPrimeiro] + " " + sobrenomes[iSobrenome];
    return nome;
};
string GerarEmail()
{
    int iPrimeiro = aleatorio.Next(0, primeiros.Length);
    int iSobrenome = aleatorio.Next(0, sobrenomes.Length);
    int iDominio = aleatorio.Next(0, dominios.Length);

    string usuario = primeiros[iPrimeiro].ToLower()
        + "."
        + sobrenomes[iSobrenome].ToLower();
        
    int numero = aleatorio.Next(1, 999);

    string email = usuario + usuario + numero + "@" + dominios[iDominio];
    return email;
}

    String GerarCPF()
{
    int[] d = new int[11];

    for (int i = 0; i < 9; i++)
    {
        d[i] = aleatorio.Next(0,10);
    }

    int soma = 0;
    for(int i = 0; i < 9; i++)
    {
        soma += d[i] * (10 - 1); 
    }

    int resto = soma % 11;
    d[9] = (resto < 2) ? 0 : 11 - resto;

    soma = 0;
    for(int i = 0; i < 10; i++)
    {
        soma += d[i] * (11 - i);
    }
    resto = soma % 11;
    d[10] = (resto < 2) ? 0 : 11 - resto;

    string cpf = $"{d[0]}{d[1]}{d[2]}.{d[3]}{d[4]}{d[5]}.{d[6]}{d[7]}{d[8]}-{d[9]}{d[10]}";
    return cpf;
}

for (int i = 1; i <= 5; i++)
{
    string nome = GerarNome();
    string email = GerarEmail();
    string cpf = GerarCPF();

    Console.WriteLine($"Pessoa {i}: ");
    Console.WriteLine($"   Nome: {nome}");
    Console.WriteLine($"   Email: {email}");
    Console.WriteLine($"   CPF: {cpf}");
    Console.WriteLine();

}
    Console.WriteLine("Pressione qualquer tecla para sair...");
    Console.ReadKey();