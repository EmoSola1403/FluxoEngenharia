Console.WriteLine("MEME ENGENHARIA");

Console.WriteLine("O objeto está se movendo? [S/N]");
bool estaSeMovendo = Console.ReadLine()!.Trim().Substring(0, 1).ToUpper()=="S";

Console.WriteLine("Deveria?");
bool deveria = Console.ReadLine()!.Trim().Substring(0 ,1).ToUpper()=="N";

string mensagem;
if (estaSeMovendo)
{
    if(!deveria)
    {
        Console.WriteLine("Ótimo!");
    }
    else
    {
        Console.WriteLine("Use Silver-Tape!");
    }
}
else
{
 if(deveria)
    {
        Console.WriteLine("Ótimo!");
    }
else
    {
        Console.WriteLine("Use WD-40!");
    }
}