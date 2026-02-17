using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybridInheritence_OneClass_TwoInterfcesInheriToChildClass_
{
    // Derived class (Hybrid Inheritance)=>Hybrid inheritance means combination of Multiple and Multi level inheritance.
    //By Default if you create any interface/class .default accessfodifier is internal.
    internal class Dog : Animal, ICanRun, ICanSwim
    {   //Dog is a child class.
        //Interface members,we have to implement within the derived class without using override keyword
        //By default access modifier of interface members will be public.

        public void Run()
        {
            Console.WriteLine("I am run Method");
        }
        //********Don't use override keyword in method implementation in child class.it will throw  error.
        //public override void Run()
        //{
        //    Console.WriteLine("I am overirde method for abstact class");
        //}

        public void Swim()
        {
            Console.WriteLine("I am Swim method");
        }
        //we are implementing the property here.
        int x;
        public int X
        {
            get
            {
                return x;
            }
            set
            {
                x = value;
            }
        }
    }
}
/*
//To implement the abstarct method in the child class.
Don't use "override" keyword in child class method implementation.it will throw compiletime error
        public override void DislayManagerData()
        {
            Console.WriteLine("I am overirde method for abstact class");
        }
=>An interface can contain Abstarct properties and abstarct methods but which cannot contain
constructors and fields(variables)
=>variables are again classified into static variables and non static variables.
=>Within interface,we cannot have a static member

*/