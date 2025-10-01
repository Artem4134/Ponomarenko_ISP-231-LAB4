using System;

class Program
{
    static void Main()
    {
        //int[] numbers = { 1, 2, 3, 4, 5 };
        //int[] numbers2 = new int[5] { 1, 2, 3, 4, 5 };
        //numbers[0] = 32;
        //Console.WriteLine(numbers[1]);
        //Console.WriteLine(numbers.Length);

        //foreach (var i in numbers)
        //{
        //    Console.WriteLine(i);
        //}

        //for (int i = 0; i < numbers.Length; i++)
        //{
        //    Console.WriteLine(numbers[i]);
        //}

        //dynamic[] text = { 1, 2, 'v', 3, "Anton" };
        //object[] text2 = { 1, 2, 'v', 3, "Anton" };

        //List<string> people = new List<string> { "Denis", "Anton" };
        //List<string> people2 = new List<string> { "Denis", "Anton" };
        //Console.WriteLine(people.Count);

        //foreach (var i in numbers)
        //{
        //    Console.WriteLine(i);
        //}

        //people.Add("Bogdan");
        //people.Add("Bogdan");
        //people.Add("Bogdan");
        //people.Add("Bogdan");
        //people.Clear();


        //if (people.Count > 0)
        //    people.Remove("Bogdan");


        //if (people.Count > 1)
        //    people.RemoveAt(1);

        //people.Insert(0, "Anton");

        //foreach (var i in numbers)
        //{
        //    Console.WriteLine(i);
        //}

        //// ШАГ 6
        //int[] numbers3 = { -1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9 };
        //int result = 0;

        //foreach (int number in numbers3)
        //{
        //    if (number > 0)
        //        result++;
        //}

        //Console.WriteLine($"Число элементов больше нуля: {result}");

        //// Решение через цикл for
        //result = 0;
        //for (int i = 0; i < numbers3.Length; i++)
        //{
        //    if (numbers3[i] > 0)
        //        result++;
        //}

        //Console.WriteLine($"Число элементов больше нуля (цикл for): {result}");

        //// Решение через цикл while
        //result = 0;
        //int index = 0;
        //while (index < numbers3.Length)
        //{
        //    if (numbers3[index] > 0)
        //        result++;

        //    index++;
        //}

        //Console.WriteLine($"Число элементов больше нуля (цикл while): {result}");
        //// Задача с инверсией массивов
        //int[] numbers2 = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];

        //int n = numbers2.Length;
        //int k = n / 2;
        //int temp;

        //for (int i = 0; i < k; i++)
        //{
        //    temp = numbers2[i];
        //    numbers2[i] = numbers2[n - i - 1];
        //    numbers2[n - i - 1] = temp;
        //}

        //foreach (int i in numbers2)
        //{
        //    Console.Write($"{i} \t");
        //}
        //Console.WriteLine();

        //// Программа сортировки массивов
        //int[] nums = [54, 7, -41, 2, 4, 2, 89, 33, -5, 12];
        //int temp2;

        //for (int i = 0; i < nums.Length - 1; i++)
        //{
        //    for (int j = i + 1; j < nums.Length; j++)
        //    {
        //        if (nums[i] > nums[j])
        //        {
        //            temp2 = nums[i];
        //            nums[i] = nums[j];
        //            nums[j] = temp2;
        //        }
        //    }
        //}

        //Console.WriteLine("Вывод отсортированного массива");
        //for (int i = 0; i < nums.Length; i++)
        //{
        //    Console.WriteLine(nums[i]);
        //}

        ////ШАГ 7

        //// Создание пустого списка
        //List<string> people = new List<string>();
        //List<string> people2 = [];

        //// Инициализация списка начальными значениями
        //List<string> student = new List<string>() { "Иван", "Игорь", "Александр" };
        //List<string> student2 = ["Иван", "Игорь", "Александр"];

        //// Инициализация списка элементами из другой коллекции
        //List<string> student3 = ["Иван", "Игорь", "Александр"];
        //var yourStudent = new List<string>(student3);

        //// Установка начальной емкости списка
        //List<string> student4 = new List<string>(10);
        //List<string> student5 = new(10);

        //// Обращение к элементам списка
        //List<string> student6 = ["Билли", "Игорь", "Степан"];
        //string firstStudent = student6[0];
        //Console.WriteLine(firstStudent);
        //student6[0] = "Богдан";
        //Console.WriteLine(student6[0]);

        //// Длина списка
        //List<string> student7 = ["Билли", "Игорь", "Степан"];
        //Console.WriteLine(student7.Count);

        //// Перебор списка
        //List<string> student8 = ["Билли", "Игорь", "Степан"];
        //foreach (var person in student8)
        //{
        //    Console.WriteLine(person);
        //}

        //// Добавление и удаление элементов
        //List<string> student9 = ["Билли", "Игорь", "Степан"];
        //student9.Add("Van");
        //student9.AddRange(new[] { "Антон", "Денис" });
        //student9.Insert(1, "Кирилл");
        //student9.InsertRange(1, new[] { "Mike", "Kate" });
        //student9.Insert(7, "Михаил");

        //foreach (var person in student9)
        //{
        //    Console.WriteLine(person);
        //}

        //var people3 = new List<string>() { "Eugene", "Mike", "Kate", "Tom", "Bob", "Sam", "Tom", "Alice" };
        //people3.RemoveAt(1);
        //people3.Remove("Tom");
        //people3.RemoveRange(1, 2);
        //people3.Clear();
        //самостоятельная работа
        //задание 1
        //string[] items = { "sword", "shield", "potion", "sword", "potion", "potion" };
        //foreach (var item in items)
        //{
        //    Console.WriteLine(item);
        //}

        ////Задание 2
        //int[] scores = { 10, 20, 15, 30, 25 };
        //int total = 0;
        //foreach (var score in scores)
        //{
        //    total += score;
        //}
        //Console.WriteLine(total);

        ////задание 3
        //int[] numbe = { 1, 3, 7, 2, 5 };
        //int maxNumber = numbe[0];
        //foreach (var number in numbe)
        //{
        //    if (number > maxNumber)
        //    {
        //        maxNumber = number;
        //    }
        //}
        //Console.WriteLine($"Максимальный элемент: {maxNumber}");

        ////задание 4
        //int[] numbers4 = { 1, 2, 3, 4, 5 };
        //int even = 0;
        //int odd = 0;

        //foreach (int number in numbers4)
        //{
        //    if (number % 2 == 0)
        //    {
        //        even++;
        //    }
        //    else
        //    {
        //        odd++;
        //    }
        //}
        //Console.WriteLine($"\nЗадание 4: Четных чисел: {even}, Нечетных чисел: {odd}");

        ////задание 5 
        //int[] times = { 120, 95, 110, 105, 100 };
        //int minTime = times[0];
        //foreach (var time in times)
        //{
        //    if (time < minTime)
        //    {
        //        minTime = time;
        //    }
        //}
        //Console.WriteLine($"Самое быстрое время:{minTime} секунд");

        ////задание 6
        //string[] results = { "win", "loss", "win", "win", "loss" };
        //int win = 0, loss = 0;
        //foreach (var i in results)
        //{
        //    if (i == "win")
        //    {
        //        win++;
        //    }
        //    else if (i == "loss")
        //    {
        //        loss++;
        //    }
        //}
        //Console.WriteLine($"Побед: {win}, Поражений: {loss}");
        ////задание 7
        //int[] points = { 15, 20, 25, 30, 10 };
        //int sum = 0;
        //foreach (int point in points)
        //{
        //    sum += point;
        //}
        //double average = (double)sum / points.Length;
        //Console.WriteLine($"Среднее количество очков: {average}");

        ////задание 8
        //string[] inventory = { "Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка" };
        //for (int i = 0; i < inventory.Length; i++)
        //{
        //    if (inventory[i] == "Ласточка")
        //    {
        //        inventory[i] = "Кошка";
        //    }
        //}
        //Console.WriteLine("Обновленный инвентарь:");
        //foreach (string item in inventory)
        //{
        //    Console.WriteLine(item);
        //}
        //// Задание 9

        //string[] companions = { "Garrus", "Tali", "Mordin", "Grunt", "Jack" };
        //string[] roles = { "Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка" };

        //Console.WriteLine("Роли:");
        //for (int i = 0; i < companions.Length; i++)
        //{
        //    Console.WriteLine($"{roles[i]}: {companions[i]}");
        //}

    }

}
