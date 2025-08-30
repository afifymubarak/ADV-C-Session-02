using System.Collections;

namespace ADV_C__Session__02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 01
            //int NumberQueries = 3;
            //int[] Numbers = { 11, 5, 3 };
            //for (int i=0;i<NumberQueries;i++)
            //{
            //    int Query;
            //    do
            //    {
            //        Console.WriteLine($"Enter Query{i + 1}");
            //    }
            //    while (!int.TryParse(Console.ReadLine(), out Query));
            //    int count = 0;
            //    for (int j = 0; j < Numbers.Length; j++)
            //    {
            //        if (Query < Numbers[j])
            //        { 
            //        count++;
            //        }
            //    }
            //    Console.WriteLine($"Number = {Query}  <====> {count} ");
            //}
            #endregion

            #region Question 02
            /*       int[] Numbers = { 1, 3, 2, 3, 1 };
                   bool palindrome = true;
                   for (int i = 0; i < Numbers.Length / 2; i++)
                   {
                       if (Numbers[i] != Numbers[Numbers.Length - i - 1])
                       {
                           palindrome = false;
                           break;
                       }
                   }
                   Console.WriteLine(palindrome ? "True" : "False");*/
            #endregion

            #region Question 03
            /*  Queue<int> number = new Queue<int>();
              number.Enqueue(1);
              number.Enqueue(2);
              number.Enqueue(3);
              number.Enqueue(4);
              number.Enqueue(5);
              number.Enqueue(6);
              Queue<int> result=Helper.ReverseTheElementsOfQueue(number);
              foreach(var i in result)
                  Console.WriteLine(i);*/
            #endregion

            #region Question 04
            /*         string balanced = "[()]{}";

                     if (Helper.arebalanced(balanced))
                         Console.WriteLine("balanced");
                     else
                         Console.WriteLine("unbalanced");
         */
            #endregion

            #region Question 05
            /*     int[] numbers = { 1, 2, 3, 3, 4, 5, 6, 6, 7, 8, 9, 9, 10 };
                 Helper.RemoveDuplicate(ref numbers);
                 foreach (int number in numbers) 
                     Console.WriteLine(number);*/
            #endregion

            #region Question 06
            /*        ArrayList numbers = new ArrayList() { 1, 2, 3, 4, 5, 6 };

                    Helper.RemoveOdd(numbers);

                    foreach (int n in numbers)
                        Console.Write(n + " "); */
            #endregion

            #region Question 07
            /*      Queue queue = new Queue();  

                  queue.Enqueue(1);        
                  queue.Enqueue("Apple");   
                  queue.Enqueue(5.28);      

                  foreach (var item in queue)
                      Console.WriteLine(item);*/
            #endregion

            #region Question 08
            /*    Stack<int> stack = new Stack<int>();

                for (int i = 1; i <= 10; i++)
                {
                    stack.Push(i);
                }

                Console.Write("Enter the target number: ");
                int target = int.Parse(Console.ReadLine());

                int count = 0;
                bool found = false;

                foreach (int item in stack)
                {
                    count++;
                    if (item == target)
                    {
                        Console.WriteLine($"Target was found successfully and the count = {count}");
                        found = true;
                        break;
                    }
                }

                if (!found)
                    Console.WriteLine("Target was not found");*/
            #endregion

            #region Question 09
            /*
                    int[] arr1 = { 1, 2, 3, 4, 4 };
                    int[] arr2 = { 10, 4, 4 };

                    ArrayList result = new ArrayList();
                    bool[] used = new bool[arr2.Length]; 

                    for (int i = 0; i < arr1.Length; i++)
                    {
                        for (int j = 0; j < arr2.Length; j++)
                        {
                            if (arr1[i] == arr2[j] && !used[j])
                            {
                                result.Add(arr1[i]);
                                used[j] = true; 
                                break;
                            }
                        }
                    }

                    Console.Write("[ ");
                    foreach (var item in result)
                    {
                        Console.Write(item + " ");
                    }
                    Console.Write("]");*/
            #endregion

            #region Question 10
            //ArrayList list = new ArrayList() { 1, 2, 3, 7, 5 };
            //int target = 12;

            //bool found = false;

            //for (int i = 0; i < list.Count; i++)
            //{
            //    int sum = 0;
            //    ArrayList subList = new ArrayList();

            //    for (int j = i; j < list.Count; j++)
            //    {
            //        sum += (int)list[j];
            //        subList.Add(list[j]);

            //        if (sum == target)
            //        {
            //            Console.Write("[ ");
            //            foreach (var num in subList)
            //                Console.Write(num + " ");
            //            Console.Write("]");
            //            found = true;
            //            break;
            //        }
            //    }

            //    if (found) break;
            //}

            //if (!found)
            //{
            //    Console.WriteLine("No sublist found with target sum.");
            //}
            #endregion

            #region Question 11
          /*  Queue q = new Queue();
            q.Enqueue(1);
            q.Enqueue(2);
            q.Enqueue(3);
            q.Enqueue(4);
            q.Enqueue(5);

            int K = 3;

            ReverseFirstK(q, K);

            Console.Write("Output : [ ");
            foreach (var item in q)
            {
                Console.Write(item + " ");
            }
            Console.Write("]");
        }

        static void ReverseFirstK(Queue q, int K)
        {
            if (K <= 0 || K > q.Count)
                return;

            Stack st = new Stack();

            for (int i = 0; i < K; i++)
            {
                st.Push(q.Dequeue());
            }

            while (st.Count > 0)
            {
                q.Enqueue(st.Pop());
            }

            int remaining = q.Count - K;
            for (int i = 0; i < remaining; i++)
            {
                q.Enqueue(q.Dequeue());
            }*/
            #endregion
        }
    }
}
