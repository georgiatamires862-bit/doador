Console.Write ("Digite sua idade");
int idade = Convert.ToInt32 (Console.ReadLine ());

if ( idade >= 18)
{
    Console.ForegroundColor= ConsoleColor.Green;
    Console.WriteLine("voce e maior de idade.");
}
else
{
    Console.ForegroundColor= ConsoleColor.Red;
Console.WriteLine("voce e menor de idade.");

}
Console.ResetColor() ;
Console.WriteLine ("Obrigado!");