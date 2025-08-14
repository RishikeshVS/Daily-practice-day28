class Demo
{
    static void Main(string[] args)
    {
        int value=Console.Read();           //ASCII code only takes the first character of a word
        Console.WriteLine("The ASCII value is:" +value);
        Console.WriteLine("The actual character is:" +(char)value);
    }
}