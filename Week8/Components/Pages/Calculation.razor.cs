using Microsoft.AspNetCore.Components;

namespace MauiApp2.Pages
{
    public partial class Calculation : ComponentBase
    {
        protected double num1;
        protected double num2;
        protected double result;

        protected void Add()
        {
            result = num1 + num2;
        }

        protected void Subtract()
        {
            result = num1 - num2;
        }

        protected void Multiply()
        {
            result = num1 * num2;
        }

        protected void Divide()
        {
            if (num2 != 0)
                result = num1 / num2;
            else
                result = 0;
        }
    }
}