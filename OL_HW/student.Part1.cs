using System;
using System.Collections.Generic;
using System.Text;

namespace OL_HW
{
    public partial class Student
    {
        public string Name;
        public int Age;

        partial void ShowMessage();

        public void Display()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Age: {Age}");

            ShowMessage();
        }
    }
}
