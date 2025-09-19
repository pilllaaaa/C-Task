using System;
namespace consoleapplication
{
    internal class Program
    {
        public static void Main(string[] args) 
        {
            Cat Barsik 
        }
    public class Cat
    {
        private string Name;
        private int Age;
        public Cat():this("cat", 54) {}
        public Cat(string name, int age)
        {
            Name = name;
            Age = age;
        }
        public void PrintName()
        {
            Console.WriteLine(Name);
            Console.WriteLine(Age.ToString());
        }
    }
}