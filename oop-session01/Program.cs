using System.ComponentModel.DataAnnotations;

namespace oop_session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Part 01 : Theoretical Questions
            #region Q1
            ///a) When a struct variable is copied, a new independent copy of the value is created.
            ///Modifying the copy does not affect the original variable.


            ///b)When a class variable is copied, only the reference is copied, not the actual object.
            ///Both variables refer to the same object in memory.
            ///Therefore, modifying the object through one variable affects the other variable.
            #endregion
            #region Q2
            ///a) 
            ///1. Public fields allow direct access to internal data.
            ///2.There is no data validation, so invalid values can be assigned.
            ///3.There is no control over how the fields are modified, which can lead to inconsistent data.
            ///b)
            ///Private fields hide the internal data, while public properties provide controlled access to read and modify the fields.
            ///Properties can also include validation to prevent invalid values and maintain data consistency.

            #endregion
        }
    }
}   
