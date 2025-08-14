class Demo
{
    public void Fun1()
    {
        Console.WriteLine("I am fun1");
    }
    public void Fun2()
    {
        Console.WriteLine("I am fun2");
    }
}
class Mainnn
{
    static void Main(string[] args)
    {
        Demo obj = new Demo();
        obj.Fun1();
        obj.Fun2();
    }
}