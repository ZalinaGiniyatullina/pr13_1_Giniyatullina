using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr13_1_Giniyatullina
{
    class Program
    {
        static void Main(string[] args)
        {
            {
                ArrayList list = new ArrayList();
                list.Add(4.5);
                list.Add(18);
                list.AddRange(new string[] { "Студент", "Петров" });

                Console.WriteLine("---------СПИСОК-------");
                foreach (object e in list)
                {
                    Console.WriteLine(e);
                }

                //list.RemoveAt(0);
                //list.Reverse();
                //Console.WriteLine(list[1]);
                //Console.WriteLine("");
                //for (int i = 0; i < list.Count; i++)
                //{
                //    Console.WriteLine(list[i]);
                //}
                //Console.WriteLine("");

                ArrayList CollectionNew = new ArrayList();
                CollectionNew.Add(100);
                CollectionNew.Add(3.14);
                CollectionNew.Add("Новый элемент");
                CollectionNew.Add(true);

                Console.Write($"Введите начальный индекс (от 0 до {list.Count}) = ");
                int n1 = Convert.ToInt32(Console.ReadLine());
                while(true)
                {
                    if (n1 >= 0 && n1 <= list.Count)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Введеное число вне диапазона");
                    }
                }
                list.InsertRange(n1, CollectionNew);
                Console.WriteLine("--------СПИСОК ПОСЛЕ ДОБАВЛЕНИЯ НОВОЙ КОЛЛЕКЦИИ---------");
                foreach (object e in list)
                {
                    Console.WriteLine(e);
                }
                int n = n1 / 2;
                Console.Write($"Введите количество элементов для удаления, начиная с индекса {n} = ");
                int k = Convert.ToInt32(Console.ReadLine());
                while(true)
                {
                    if (k >= 0 && k <= list.Count - n)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Введеное число вне диапазона");
                    }
                }
                for (int i = 0; i < k; i++)
                {
                    if (n < list.Count)
                    {
                        list.RemoveAt(n);
                    }
                }
                Console.WriteLine("--------НОВЫЙ СПИСОК---------");
                if (list.Count > 0)
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        Console.WriteLine(list[i]);
                    }
                }
                else
                {
                    Console.WriteLine("Список пуст");
                }
                Console.ReadLine();
            }
        }
    }
}
