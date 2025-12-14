using System;

namespace SearchExercises
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("   REAL-WORLD SEARCH SCENARIOS");
            Console.WriteLine("========================================");

            RealWorldExercises exercises = new RealWorldExercises();

            // 1. Run Linear Search Exercise
            exercises.RunStudentSearch();

            // 2. Run Binary Search Exercise
            exercises.RunInventoryCheck();

            // 3. Run Interpolation Search Exercise
            exercises.RunLogAnalysis();

            // 4. Run Hash Table Exercise
            exercises.RunSupermarketCheckout();

            // 5. Run BST Exercise
            exercises.RunAccessControl();

            Console.WriteLine("\n========================================");
            Console.WriteLine("All exercises completed. Press any key.");
            Console.ReadKey();
        }
    }
}