using System;
using System.Collections.Generic;

namespace SearchExercises
{
    public class RealWorldExercises
    {
        // EXERCISE 1: LINEAR SEARCH
        // Scenario: A teacher looking for a specific student name in a jumbled pile of exams.
        public void RunStudentSearch()
        {
            Console.WriteLine("\n--- Ex 1: Student Search (Linear) ---");
            string[] studentNames = { "Liam", "Olivia", "Noah", "Emma", "Oliver" };
            string searchFor = "Emma";

            try
            {
                string result = SearchEngine.FindItemLinear(studentNames, searchFor);
                Console.WriteLine($"[Success] Exam paper for '{result}' was found in the pile.");
            }
            catch (Exception)
            {
                Console.WriteLine($"[Fail] Student '{searchFor}' did not submit the exam.");
            }
        }

        // EXERCISE 2: BINARY SEARCH
        // Scenario: Looking up a Product ID in a sorted Warehouse Inventory System.
        public void RunInventoryCheck()
        {
            Console.WriteLine("\n--- Ex 2: Warehouse Inventory (Binary) ---");
            int[] productIds = { 101, 204, 305, 410, 520, 600, 750 }; // Must be sorted
            int targetId = 520;

            int location = SearchEngine.FindIndexBinary(productIds, targetId);

            if (location != -1)
                Console.WriteLine($"[Success] Product ID {targetId} is located at Shelf #{location}.");
            else
                Console.WriteLine($"[Stock Alert] Product ID {targetId} is out of stock.");
        }

        // EXERCISE 3: INTERPOLATION SEARCH
        // Scenario: Finding a specific timestamp in a uniform Log File (e.g., Server Logs).
        public void RunLogAnalysis()
        {
            Console.WriteLine("\n--- Ex 3: Server Log Analysis (Interpolation) ---");
            // Timestamps are uniform (every 10 seconds)
            int[] logTimestamps = { 100, 110, 120, 130, 140, 150, 160, 170, 180, 190 };
            int errorTime = 170;

            int index = SearchEngine.FindPositionInterpolation(logTimestamps, errorTime);

            if (index != -1)
                Console.WriteLine($"[Found] Critical Error at timestamp {errorTime} found at Line {index}.");
            else
                Console.WriteLine($"[Clean] No errors found at timestamp {errorTime}.");
        }

        // EXERCISE 4: HASH TABLE
        // Scenario: A Supermarket Checkout System (Barcode -> Price).
        public void RunSupermarketCheckout()
        {
            Console.WriteLine("\n--- Ex 4: Supermarket Checkout (Hash Table) ---");
            
            var productDatabase = new Dictionary<string, double>();

            // Adding products (The "Setup")
            productDatabase.Add("123-ABC", 1.50); // Apple
            productDatabase.Add("456-DEF", 0.99); // Banana
            productDatabase.Add("789-GHI", 5.25); // Milk

            string scannedBarcode = "789-GHI";

            if (productDatabase.TryGetValue(scannedBarcode, out double price))
            {
                Console.WriteLine($"[Scanned] Item '{scannedBarcode}' -> Price: ${price}");
            }
            else
            {
                Console.WriteLine("[Error] Item not found in database.");
            }
        }

        // EXERCISE 5: TREE SEARCH (BST)
        // Scenario: Access Control System (Validating user access levels hierarchy).
        public void RunAccessControl()
        {
            Console.WriteLine("\n--- Ex 5: Access Control (Binary Tree) ---");

        
            BinarySearchTree accessTree = new BinarySearchTree();
            int[] validAccessCodes = { 500, 300, 700, 200, 400, 600, 800 };

            foreach (var code in validAccessCodes) accessTree.Insert(code);

            int userCode = 600;
            Console.WriteLine($"Verifying Access Code: {userCode}...");

            bool isAuthorized = accessTree.Search(userCode);

            if (isAuthorized)
                Console.WriteLine("[Access Granted] Welcome to the secure area.");
            else
                Console.WriteLine("[Access Denied] Invalid security badge.");
        }
    }

    // --- Helper Classes for Exercise 5 ---
    public class TreeNode
    {
        public int Value;
        public TreeNode Left, Right;
        public TreeNode(int val) { Value = val; }
    }

    public class BinarySearchTree
    {
        public TreeNode Root;

        public void Insert(int value) { Root = InsertRec(Root, value); }

        private TreeNode InsertRec(TreeNode root, int value)
        {
            if (root == null) return new TreeNode(value);
            if (value < root.Value) root.Left = InsertRec(root.Left, value);
            else if (value > root.Value) root.Right = InsertRec(root.Right, value);
            return root;
        }

        public bool Search(int value) { return SearchRec(Root, value); }

        private bool SearchRec(TreeNode root, int value)
        {
            if (root == null) return false;
            if (root.Value == value) return true;
            return value < root.Value ? SearchRec(root.Left, value) : SearchRec(root.Right, value);
        }
    }
}