using System;

delegate void message();
class demo
{
    public void welcome()
    {
        Console.WriteLine("Welcome");
    }
    public void learn()
    {
        Console.WriteLine("learn C#");
    }
    public void thanku()
    {
        Console.WriteLine("Thank you ");
    }

   
}
class program
{

    public void Main()
    {
        message m = new message();
        demo obj;


    }
}