using System;
using System.Collections.Generic;
using System.Linq;

namespace Tkrorlash_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ////1. Palindrome Tekshiruvi: Palindrom, so'zning boshidan oxiriga qadar o'qilgandagi tartibida ham,
            ////oxiridan boshiga qadar o'qilgandagi tartibida ham bir xil bo'lgan so'z yoki satrdir.
            ////Misol uchun, "kayak", "radar" va "level" so'zlari palindromlarga misol bo'lishi mumkin.
            ////Sizdan kiritilgan satrning palindrom bo'lishini tekshiruvchi dastur yozishni so'raymiz.
            ////Agar kiritilgan satr palindrom bo'lsa, dastur "Palindrom" degan xabarni chiqaradi, aks holda "Palindrom emas" degan xabarni chiqaradi.
            ////Input: "kayak"
            ////Output: "Palindrom"

            //string input = Console.ReadLine();
            //string testP = "";

            //for (int i = input.Length-1; i >= 0; i--)
            //{
            //    testP += input[i];
            //}

            //if (testP ==input) Console.WriteLine("Palindrom");
            //else Console.WriteLine("Palindrom emas");



            ////2. Temperatura o'girish: Foydalanuvchidan o'zbek tilida graduslar(Selsiyus)
            ////bo'yicha temperaturani kiritishni so'rang.Keyin kiritilgan temperaturani
            ////Fahrenheit va Kelvin ga o'girib, natijalarni ekranga chiqaring. Switch-operatoridan foydalaning.
            ////Input: 25
            ////Output: Selsiyus: 25, Fahrenheit: 77.0, Kelvin: 298.15

            //double input = double.Parse (Console.ReadLine());
            //Console.Write($"Selsiyus: {input}, ");
            //Console.Write($"Fahrenheit: {input*9/5+32}, ");
            //Console.Write($"Kelvin: {input+273.15}");




            ////3. Sonlarni tartiblash: Foydalanuvchidan o'zbek tilida sonlarni kiritishni so'rang.
            ////Keyin kiritilgan sonlarni tartiblangan qator(ascending) va teskari tartib(descending) bo'ylab ekranga chiqaring.
            ////Switch-operatoridan foydalaning.
            ////Input: 9, 4, 7, 2, 5
            ////Output:
            ////Tartiblangan qator: 2, 4, 5, 7, 9
            ////Teskari tartib: 9, 7, 5, 4, 2

            //Console.WriteLine("sonlarni kiriting(, bilan ajratgan holda): ");
            //int[] input = Console.ReadLine().Split(',').Select(x=>Convert.ToInt32(x.Trim())).ToArray(); // linqdan o'rganganlarimni sinab ko'rdim


            //Array.Sort(input);

            //Console.WriteLine("1 - Tartiblangan qator");
            //Console.WriteLine("2 - Teskari tartib");
            //int tanlov = int.Parse(Console.ReadLine());

            //switch (tanlov) 
            //{
            //    case 1: for (int i = 0; i < input.Length; i++) Console.Write(input[i]+", "); break;
            //    case 2: for (int i = input.Length-1; i >= 0; i--) Console.Write(input[i]+", ");break;
            //    default:
            //        Console.WriteLine("to'g'ri raqam kiritilganligiga ishonch hosil qiling");break;
            //}



            //4. Berilgan matnning simvol sanasini hisoblash: Foydalanuvchidan bir matn kiritishni so'rang.
            //Keyin, kiritilgan matndagi har bir simvolni sanash va har bir simvolning nechta marta qaytarilganini aniqlang.
            //Natijalarni ekranga chiqaring.
            //Input: "Hello, world!"
            // Output: 'H': 1 martta, 'e': 1 martta, 'l': 3 martta, 'o': 2 martta, ',': 1 martta, ' ': 1 martta, 'w': 1 martta, 'r': 1 martta, 'd': 1 martta, '!': 1 martta
         
            string matn = Console.ReadLine();
            List<string> simvol = new List<string>();
            List<int> soni = new List<int>();

            for (int i = 0; i < matn.Length; i++) 
            {
                if (simvol.IndexOf(matn[i].ToString()) == -1)
                {
                    simvol.Add(matn[i].ToString());
                    soni.Add(1);
                }
                else soni[simvol.IndexOf(matn[i].ToString())] += 1;
            }

            for (int i = 0; i < soni.Count; i++) 
                Console.Write($"'{simvol[i]}': {soni[i]} martta,");  
        }
    }
}
