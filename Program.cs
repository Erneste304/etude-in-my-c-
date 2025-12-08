// using System;
//
// namespace Program
// {
//     class Programs
//     {
//         static void Main(string[] args)
//         {
//             // int age = 25;
//             // string name = "John";
//             // Console.WriteLine("wellcome to the totaurial point");
//             // // Console.WriteLine("my name is:" + name);
//             // // Console.WriteLine("my age is:" + age);
//             // Console.WriteLine($"my name is {name}");
//             // Console.WriteLine($"my age is {age}");
//             // double price = 233.333333;
//             // bool isAvailable = true;
//             // Console.WriteLine($"price of my product  {price}");
//             // Console.WriteLine($"isAvailable is {isAvailable}");
//             
//             
//             // int age;
//             // Console.WriteLine("enter value of age:");
//             // age = Convert.ToInt32(Console.ReadLine());
//             //
//             // if (age >= 18)
//             // {
//             //     Console.WriteLine("the people are allowed to vote");
//             // }
//             // else
//             //     {
//             //     Console.WriteLine("the people are not allowed to vote");
//             //     }
//             
//             /*by using for loop*/
//             // int i = 1;
//             // for (i = 1; i <= 10; i++)
//             // {
//             //     Console.WriteLine(i);
//             // }
//             
//             
            



/* method and function */


// using System;
// namespace Practical2
// {
//     class Program
//     {
//         static void Greek(string name)
//         {
//             Console.WriteLine("Greek my name: " + name);
//         }
//         static void Main(string[] args)
//         {
//             Greek("Greek");
//             Greek("Kagabo fred");
//
//         }
//     }
// }



// using System;
// namespace Practical1
// {
//     public class Car
//     {
//         public string Model { get; set; }
//
//         public void Accelerate()
//         {
//             Console.WriteLine("Accelerate:" + this.Model);
//         }
//     }
//     class Program
//     {
//         static void Main(string[] args)
//         {
//             Car obj = new Car();
//             obj.Model = "Benz";
//             obj.Accelerate();
//         }
//     }
// }


// using System;
//
// namespace Examples
// {
//     class Example
//     {
//         private int number ;          /*when we use the number declared as private we put number directly
//         like private int number= 344;*/
//
//         public void Show()
//         {
//             Console.WriteLine($"it will display the number {number}");
//         }
//     }
//     class Program
//     {
//         static void Main(string[] args)
//         {
//             Example obj = new Example();
//             //obj.number = 455;/*if it is will declared as public number */
//             obj.Show();
//         }
//     }
// }



//
// /* here we have an examples in the Generic and
//  how it can be used to the List<T>
//    like the value of T it is value want to store in the list like integer, string , character and 
//    then he store the name of class declared in line 138 such Program and he declared or call it in line the final line */
//
// using System;
// using System.Collections.Generic;
//
// public class GenericList<T>
// {
//     public void Add(T item)
//     {
//         
//     }
// }
//
// public class Program
// {
//     
// }
//
// public class Program2
// {
//     static void Main(string[] args)
//     {
//         List<int> list1 = new();
//         list1.Add(3);
//
//         List<string> list2 = new();
//         list2.Add("abc");
//
//         List<Program> list3 = new();
//         list3.Add(new Program());
//     }
// }



/* here we start content about the content in tataurial
 let go to start */
 
// using System;
// namespace Program{
//     class add{
//         private int number =100;
//         public void aa(){
//             Console.WriteLine("hello this is number:" +number);
//         }
//     }
//     class bb{
//         static void Main(string[]args){
//             add obj = new add();
//             obj.aa();
//         }
//     }
// }


/* let conyinue to another examples*/
using System;
namespace Program{
 class add{
  public string name;
  public int age;
  public void birth()
  {
   Console.WriteLine("the name is:" + name);
   Console.WriteLine("the age is:" + age);
  }
 }
 class bb{
  static void Main(string[]args){
   add obj = new add();
   obj.name = "Bob";
   obj.age = 23;
   obj.birth();
  }
 }
}
