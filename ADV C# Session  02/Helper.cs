using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV_C__Session__02
{
    internal class Helper
    {
        public static Queue<int> ReverseTheElementsOfQueue(Queue<int> numbers)
        {
            Stack<int>stack= new Stack<int>();  
            while (numbers.Count>0)
            {
                stack.Push(numbers.Dequeue());
         }

            while (stack.Count > 0)
            { 
            numbers.Enqueue(stack.Pop());
            
            }
            return numbers;
        }

        public static bool Arepair(char open ,char close)
        {
            if (open == '(' && close == ')')
            {
                return true;
            }
            else if (open == '{' && close == '}')
            {
                return true;
            }
            else if (open == '[' && close == ']')
            {
                return true;

            }
            return false;
        }

        public static bool arebalanced(string expression)
        { 
        Stack<char> ch = new Stack<char>();

            int lenght = expression.Length;
            for (int i = 0; i < lenght; i++)
            {
                if (expression[i] == '(' || expression[i] == '{' || expression[i] == '[')
                {

                    ch.Push(expression[i]);
                }
                else if (expression[i] == ')' || expression[i] == '}' || expression[i] == ']')
                {
                    if (ch.Count == 0 || !Arepair(ch.Peek(), expression[i]))
                    { 
                    return false;
                    }
                    ch.Pop();
                }
            }
            return true;

        }

        public static void RemoveDuplicate<T>(ref T[] array)
        {
       
        HashSet<T>result=new HashSet<T>();
            for (int i = 0; i < array.Length; i++)
            {
                result.Add(array[i]);
            }
            array = result.ToArray();
        }
       public  static  void RemoveOdd(ArrayList arr)
        {
            for (int i = arr.Count - 1; i >= 0; i--)
            {
                int num = (int)arr[i];
                if (num % 2 != 0) 
                    arr.RemoveAt(i);
            }
        }
    }
}
