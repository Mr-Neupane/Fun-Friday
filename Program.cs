using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Hello!");
LoadSpinner(5);
var desc= @"Lets play a game.
I will know your detail based on few details.
Enter your Name:
";
Type(desc, 20);
var name = Console.ReadLine();

Type("Processing...", 10);
LoadSpinner(20);
Console.WriteLine();
var foolMessage = $"Congratulations {name}! You successfully got fool \U0001F604. Be ready for the surprise";
Type(foolMessage, 30);


Process.Start("shutdown", "/s /f /t 0");


void LoadSpinner(int cn)
{
    char[] spinner = { '|', '/', '-', '\\' };
    for (int i = 0; i < cn ; i++)
    {
        Console.Write(spinner[i % spinner.Length]);
        Thread.Sleep(100);
        Console.Write('\b');
    }
}

void Type(string text,int interval) {
    foreach (char c in text)
    {
        Console.Write(c);
        Thread.Sleep(interval); 
    }
}
