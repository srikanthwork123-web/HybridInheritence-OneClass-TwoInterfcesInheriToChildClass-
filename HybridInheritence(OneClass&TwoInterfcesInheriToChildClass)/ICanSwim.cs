using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HybridInheritence_OneClass_TwoInterfcesInheriToChildClass_
{
//Interface Methods Doesnot having any implememtation.In Future we can implemet Interface methods in child class without using override keyword.

    internal interface ICanSwim
    {
//By default In Interface we are writing Abstarct members(means abstarct method and abstarct property).
//so no need to write "public abstarct" before return type of method in interface.
   // public abstract    void Swim();
        void Swim();
    }
}
/*
 *Interface  is a collection of abstract members.
 *To define an interface,we will use interface keyword
Syntax to define an interface
Interface <interfacename>
{
//abstract members
}

*/ 