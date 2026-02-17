using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybridInheritence_OneClass_TwoInterfcesInheriToChildClass_
{
    // Derived class (Hybrid Inheritance)=>Hybrid inheritance means combination of Multiple and Multi level inheritance.
    internal class Dog : Animal, ICanRun, ICanSwim
    {
        public void Run()
        {
            Console.WriteLine("I am run Method");
        }

        public void Swim()
        {
            Console.WriteLine("I am Swim method");
        }
    }
}
