using System.Runtime.InteropServices;

namespace Assignment_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1: Student Grade Manager
            List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };
            Console.WriteLine("printing intger Grades");
            foreach (int grade in grades)
            {
                Console.WriteLine(grade);
            }

            Console.WriteLine("\n");

            Console.WriteLine("count");
            Console.WriteLine(grades.Count);

            Console.WriteLine("\n");
            
            Console.WriteLine("first elemnt");
            Console.WriteLine(grades[0]);

            Console.WriteLine("\n");
            Console.WriteLine("last elemnt");
            Console.WriteLine(grades[grades.Count-1]);

            grades.Sort();
            Console.WriteLine("\n");

            Console.WriteLine("sorted array");
            foreach (int grade in grades)
            {
                Console.WriteLine(grade);
            }

            int? firstGradeAbove90 = grades.Find(grade => grade > 90);
            Console.WriteLine("\n");
            Console.WriteLine("first Grade Above 90");
            Console.WriteLine(firstGradeAbove90);

            List<int> fallingGrades = grades.FindAll(grade => grade < 75);
            Console.WriteLine("\n");
            Console.WriteLine("fallingGrades ");
            foreach (int grade in fallingGrades)
            {
                Console.WriteLine(grade);
            }


            List<int> newGradesWithPassedgrades=grades.FindAll(grade => grade > 75);
            Console.WriteLine("\n");
            Console.WriteLine("passed grades");

            foreach (int grade in newGradesWithPassedgrades)
            {
                Console.WriteLine(grade);
            }

            Console.WriteLine("\n");
            Console.WriteLine("grade=100 ??");
            Console.WriteLine(newGradesWithPassedgrades.Contains(100));

            List<string> strGrades = new List<string>();
            foreach(int grade in newGradesWithPassedgrades)
            {
                strGrades.Add($"Grade : {grade}");
            }
            Console.WriteLine("\n");

            Console.WriteLine("printing string Grades");

            foreach (string grade in strGrades)
            {
                Console.WriteLine(grade);
                
            }
            #endregion

            #region Exercise 2: Leaderboard
            Dictionary<int, string> leaderboard = new Dictionary<int, string>
            {
                { 500,"Ahmed"},
                { 200,"Sara"},
                { 800,"Ali"},
                { 350,"Mona"}
            };

            Console.WriteLine("\n");
            Console.WriteLine("printing leaderboard ");
            
            foreach(var player in leaderboard.OrderBy(x => x.Key))
            {
                Console.WriteLine($"player name : {player.Value} , player score : {player.Key}");
            }
            Console.WriteLine("\n");
            Console.WriteLine("printing first with key and value");

            Console.WriteLine(leaderboard.First().Key);
            Console.WriteLine(leaderboard.First().Value);

            Console.WriteLine("\n");
            Console.WriteLine("scores=100 ??");

            Console.WriteLine(leaderboard.ContainsKey(500));

            Console.WriteLine("\n");
            Console.WriteLine("scores=999??");

            Console.WriteLine(leaderboard.TryGetValue(999,out string value));

           
            leaderboard.Remove(200);

            Console.WriteLine("\n");
            Console.WriteLine("printing the uptaded list");
            foreach (var player in leaderboard.ToList())
            {
                Console.WriteLine(player);
            }

            #endregion

            #region Exercise 3: Phone Book
            Dictionary<string, int> phoneBook = new Dictionary<string, int>();
            phoneBook["Ahmed"]= 01205992671;
            phoneBook["Sara"] = 01205958964;
            phoneBook["Ali"] = 01205975849;
            phoneBook["Mona"] = 01205912258;

            Console.WriteLine("\n");
            Console.WriteLine("add duplicated with add");

            try
            {
                phoneBook.Add("Ahmed", 010599627);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
            }

            Console.WriteLine("\n");
            Console.WriteLine("add duplicated with Tryadd");

            bool isAdded=phoneBook.TryAdd("Ahmed", 010599627);
            if (isAdded)
            {
                Console.WriteLine("it is succeeded");
            }
            else
            {
                Console.WriteLine("it is duplicated");
            }

            Console.WriteLine("\n");
            Console.WriteLine("not found number");
            Console.WriteLine(phoneBook.ContainsValue(120559784));

            Console.WriteLine("\n");
            Console.WriteLine("printing not found when the number is not found");

            string notFoundNumber = phoneBook.TryGetValue("REMON", out int number) ? number.ToString() : "not found";
            Console.WriteLine(notFoundNumber);

            Console.WriteLine("\n");
            Console.WriteLine("printing keys");

            foreach(var k in phoneBook.Keys)
            {
                Console.Write(k +" ");
            }

            Console.WriteLine("\n");
            Console.WriteLine("printing values");

            foreach (var v in phoneBook.Values)
            {
                Console.Write(v + " ");
            }
            #endregion

            #region Exercise 4: Unique Email Validator
            HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");
            emails.Add("sara@test.com");
            emails.Add("Sara@test.com");

            Console.WriteLine("\n");
            Console.WriteLine("printing the count of emails");

            Console.WriteLine(emails.Count);
            //because we make the comparison to ignore the case son Sara==sara and ahmed==AHEMD

            HashSet<int> a = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> b = new HashSet<int> { 4, 5, 6, 7, 8 };
            Console.WriteLine("\n");
            Console.WriteLine("printing the result of union");

            HashSet<int> union = new HashSet<int>(a);
            union.UnionWith(b);


            foreach (var elemnt  in union)
            {
                Console.WriteLine(elemnt);
            }

            Console.WriteLine("\n");
            Console.WriteLine("printing the result of intersect");

            HashSet<int> intersect = new HashSet<int>(a);
            intersect.IntersectWith(b);


            foreach (var elemnt in intersect)
            {
                Console.WriteLine(elemnt);
            }

            Console.WriteLine("\n");
            Console.WriteLine("printing the result of Except");

            HashSet<int> except = new HashSet<int>(a);
            except.ExceptWith(b);


            foreach (var elemnt in except)
            {
                Console.WriteLine(elemnt);
            }

            Console.WriteLine("\n");
            Console.WriteLine("{1,2} Is Subset Of(a)  ");
            HashSet<int> subset = new HashSet<int> { 1,2};
            Console.WriteLine(subset.IsSubsetOf(a));

            #endregion

            #region Exercise 5: Print Queue Simulator
            Queue<string> printer = new Queue<string>();
            printer.Enqueue("Report.pdf");
            printer.Enqueue("Invoice.pdf");
            printer.Enqueue("Letter.docx");
            printer.Enqueue("Resume.pdf");
            printer.Enqueue("Photo.jpg");

            Console.WriteLine("\n");
            Console.WriteLine("printing the content of printer");
            foreach(string print in printer)
            {
                Console.WriteLine(print);
            }

            Console.WriteLine("\n");
            Console.WriteLine($"printer count is :{printer.Count}");

            Console.WriteLine("\n");
            Console.WriteLine($"printer peek is :{printer.Peek()}");

            Console.WriteLine("\n");
            Console.WriteLine("removing the content of printer");
            for (int i = 0; i < 5; i++)
            {
                string removingPrint = printer.Dequeue();
                Console.WriteLine($"prining :{removingPrint}");

            }

            Console.WriteLine("\n");
            Console.WriteLine("trying removing empty printer");

            bool trying = printer.TryDequeue(out string result);
            Console.WriteLine(trying);
            #endregion

            #region Exercise 6: Browser History (Undo)
            Stack<string> browserHistory = new Stack<string>();
            browserHistory.Push("google.com");
            browserHistory.Push("github.com");
            browserHistory.Push("stackoverflow.com");
            browserHistory.Push("youtube.com");
            browserHistory.Push("claude.ai");

            Console.WriteLine("\n");
            Console.WriteLine($"Browser History peek is :{browserHistory.Peek()}");

            Console.WriteLine("\n");
            Console.WriteLine("back 3 times");
            for (int i = 0; i <3 ; i++)
            {
                string leftPage = browserHistory.Pop();
                Console.WriteLine($"Left Page :{leftPage}");
            }

            Console.WriteLine("\n");
            Console.WriteLine($"current page :{browserHistory.Peek()}");

            browserHistory.Clear();

            Console.WriteLine("\n");
            Console.WriteLine("trying removing empty browser History");
            bool trying2 = browserHistory.TryPop(out string resutl2);
            Console.WriteLine(trying2);

            #endregion


        }
    }
}
