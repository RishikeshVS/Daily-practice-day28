class Demo
{
    void Fun1()
    {
        Console.WriteLine("I am fun1");
    }
    void Fun2()
    {
        Console.WriteLine("I am fun2");
    }
    static void Main(string[] args)
    {
        Demo obj = new Demo();
        obj.Fun1();
        obj.Fun2();
    }
}