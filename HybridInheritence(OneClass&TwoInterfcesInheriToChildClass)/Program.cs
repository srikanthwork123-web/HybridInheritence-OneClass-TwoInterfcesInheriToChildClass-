using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybridInheritence_OneClass_TwoInterfcesInheriToChildClass_
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Dog dogObj=new Dog();
            dogObj.Run();
            dogObj.Eat();
            dogObj.Swim();
            dogObj.X = 200;//assiging the data to property(Syntax:objectname.propertyname=value;)
            Console.WriteLine(dogObj.X);//Accessing the Property Data(Syntax:objectname.propertyname;)
            int result=dogObj.X;
        }
    }
}
/*
 *In C#, hybrid inheritance means a combination of two or more types of inheritance (like single, multilevel, hierarchical).
⚠️ Important: C# does not support multiple inheritance with classes, but it does support hybrid inheritance using interfaces.

Hybrid Inheritance Example in C#
=========================================
Scenario
	• Animal → base class
	• Dog → inherits from Animal (single inheritance)
	• ICanRun, ICanSwim → interfaces (multiple inheritance via interfaces)
	• Dog implements both interfaces → hybrid inheritance


Why This Is Hybrid Inheritance?
✔ Single inheritance → Dog inherits from Animal
✔ Multiple inheritance → Dog implements multiple interfaces
✔ Combined → Hybrid inheritance
Hybrid Inheritence Means(combination of Single/Multilevel/hierarchical inheritence and Multiple Inheritence is called "(Hybrid Inheritence)
Output

Animal is eating
Dog is running
Dog is swimming
*/