using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybridInheritence_OneClass_TwoInterfcesInheriToChildClass_
{
    internal interface ICanRun
    {
       
        void Run();
        /*
        //Within interface,we cannot Write  a static members(like static methods,static variables)
        // in interface if you write static methods and nor mal methods it will throw compiletime error.
       public static void DiaplayData()
        {
            Console.WriteLine("Hai");
        }
        public void DisplayCollegeInformation()
        {
            Console.WriteLine("Display College Information");
        }
        */
        // public int salry = 1000;//it will throw error.in interface we cannot write variables.
        //Within the interface we cannot implement a property but we can declare a property
        //In interface we can write abstarct property only.this property we can implement in the child class.
        int X   //propert decalartion
        {
            get;
            set;
        }
    }
}
