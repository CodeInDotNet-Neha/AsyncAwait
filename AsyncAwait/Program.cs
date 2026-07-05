// See https://aka.ms/new-console-template for more information
using System.Threading.Tasks;

//async await - is used for ansynchronous programming in C#. It allows you to write code that can perform long-running operations without blocking the main thread, making your application more responsive.
// async - asynchronous method and await is wait for the result
Console.WriteLine("Async Await");

await Method1_2();

static async Task Method1_2()
{
    Console.WriteLine("Test");
    var i = await Task.Run(() =>   
    {
        return Method1();
    });  //this will wait to run the Method1() method and return the result to i variable, then this will execute next stmt


    Console.WriteLine("i = "+ i);
    Method2();
    
}

 static int Method1()
{
    Console.WriteLine("Method 1");
    return 1;
}

static void Method2()
{
    Console.WriteLine("Method2");

}
