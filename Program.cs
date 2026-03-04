using System.Security.Principal;

namespace Assignment_Seesion03_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01

            //Q1: Identify the type of relationship in each scenario below
            //(Inheritance, Association, Aggregation, Composition, or Dependency):


            //a) A University has Departments. If the university is closed, the departments no longer exist.
            //Answer
            //Composition

            //b) A Driver uses a Car. The driver does not own the car.
            //Answer
            //Association

            //c) A Dog is an Animal.
            //Inheritance


            //d) A Team has Players. If the team is deleted, the players still exist.
            //Aggregation

            //e) A method receives a Logger as a parameter and calls it inside the method only.
            //Dependency

            ///==========================================================================================
            //

            //        Q2: Answer the following questions about access modifiers and sealed:

            //a) A parent class has a protected field.Can a child class in a different assembly access it?
            //What about through an object instance from outside?
            //Answer
            //Yes, Can a child class in a different assembly access it
            //No Can'tthrough an object instance from outside


            //b) What is the difference between protected internal and private protected?

            // protected internal ==> Same Assembly And Derived in Another Assembly
            //private protected ==> Same Assembly only if derived


            //c) What does the sealed keyword do when applied to a class? What about when applied to a method?
            //Sealed Class ==> No One Can Inherit From It
            //Sealed method ==>No One can override Or Modify it

            //d) Can you create an object from a sealed class using new? Why or why not?
            // Yes ,Because sealed only prevents inheritance, not object creation.


            #endregion
        }
    }
}
