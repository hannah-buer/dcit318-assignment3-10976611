using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace DCIT318Assignment3
{
    // Question 5: Inventory Records System

    // a. Immutable Inventory Record
    public record InventoryItem(int Id, string Name, int Quantity, DateTime DateAdded) : IInventoryEntity;

    // b. Marker interface for logging
    public interface IInventoryEntity
    {
        int Id { get; }
    }

    // c. Generic Inventory Logger
    public class InventoryLogger<T> where T : IInventoryEntity
    {
        private List<T> _log = new List<T>();
        private string _filePath;

        public InventoryLogger(string filePath)
        {
            _filePath = filePath;
        }

        public void Add(T item)
        {
            _log.Add(item);
            Console.WriteLine($"Added item with ID {item.Id} to log.");
        }

        public List<T> GetAll()
        {
            return new List<T>(_log);
        }

        public void SaveToFile()
        {
            try
            {
                using (var writer = new StreamWriter(_filePath))
                {
                    foreach (var item in _log)
                    {
                        string jsonString = JsonSerializer.Serialize(item, new JsonSerializerOptions 
                        { 
                            WriteIndented = true 
                        });
                        writer.WriteLine(jsonString);
                        writer.WriteLine("---"); // Separator between items
                    }
                }
                Console.WriteLine($"Successfully saved {_log.Count} items to {_filePath}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Access denied while saving to file: {ex.Message}");
            }
            catch (DirectoryNotFoundException ex)
            {
                Console.WriteLine($"Directory not found: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"IO error while saving file: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while saving: {ex.Message}");
            }
        }

        public void LoadFromFile()
        {
            _log.Clear();

            if (!File.Exists(_filePath))
            {
                Console.WriteLine($"File {_filePath} does not exist. Starting with empty log.");
                return;
            }

            try
            {
                using (var reader = new StreamReader(_filePath))
                {
                    string content = reader.ReadToEnd();
                    string[] itemStrings = content.Split(new[] { "---" }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (string itemString in itemStrings)
                    {
                        string trimmedItemString = itemString.Trim();
                        if (!string.IsNullOrEmpty(trimmedItemString))
                        {
                            try
                            {
                                T item = JsonSerializer.Deserialize<T>(trimmedItemString);
                                if (item != null)
                                {
                                    _log.Add(item);
                                }
                            }
                            catch (JsonException ex)
                            {
                                Console.WriteLine($"Failed to deserialize item: {ex.Message}");
                            }
                        }
                    }
                }
                Console.WriteLine($"Successfully loaded {_log.Count} items from {_filePath}");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"File not found: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Access denied while reading file: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"IO error while reading file: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while loading: {ex.Message}");
            }
        }

        public void ClearLog()
        {
            _log.Clear();
            Console.WriteLine("Log cleared from memory.");
        }
    }

    // f. Integration Layer - InventoryApp
    public class InventoryApp
    {
        private InventoryLogger<InventoryItem> _logger;
        private string _dataFilePath;

        public InventoryApp()
        {
            _dataFilePath = @"c:\Users\MILLS\Desktop\dcit318-assignment3-11074648\inventory_data.json";
            _logger = new InventoryLogger<InventoryItem>(_dataFilePath);
        }

        public void SeedSampleData()
        {
            Console.WriteLine("=== Seeding Sample Data ===");
            
            var items = new List<InventoryItem>
            {
                new InventoryItem(1, "Laptop Computer", 15, DateTime.Now.AddDays(-10)),
                new InventoryItem(2, "Wireless Mouse", 50, DateTime.Now.AddDays(-8)),
                new InventoryItem(3, "USB Cable", 100, DateTime.Now.AddDays(-5)),
                new InventoryItem(4, "Monitor Stand", 25, DateTime.Now.AddDays(-3)),
                new InventoryItem(5, "Keyboard", 30, DateTime.Now.AddDays(-1))
            };

            foreach (var item in items)
            {
                _logger.Add(item);
            }
            
            Console.WriteLine("Sample data seeding completed.");
            Console.WriteLine();
        }

        public void SaveData()
        {
            Console.WriteLine("=== Saving Data to File ===");
            _logger.SaveToFile();
            Console.WriteLine();
        }

        public void LoadData()
        {
            Console.WriteLine("=== Loading Data from File ===");
            _logger.LoadFromFile();
            Console.WriteLine();
        }

        public void PrintAllItems()
        {
            Console.WriteLine("=== All Inventory Items ===");
            var items = _logger.GetAll();
            
            if (items.Count == 0)
            {
                Console.WriteLine("No items found in inventory.");
            }
            else
            {
                Console.WriteLine($"Found {items.Count} items:");
                foreach (var item in items)
                {
                    Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Quantity: {item.Quantity}, Date Added: {item.DateAdded:yyyy-MM-dd}");
                }
            }
            Console.WriteLine();
        }

        public void ClearMemory()
        {
            Console.WriteLine("=== Simulating New Session (Clearing Memory) ===");
            _logger.ClearLog();
            Console.WriteLine();
        }

        public void DeleteDataFile()
        {
            try
            {
                if (File.Exists(_dataFilePath))
                {
                    File.Delete(_dataFilePath);
                    Console.WriteLine("Data file deleted for clean test.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting file: {ex.Message}");
            }
        }
    }

    // Main class for Inventory Records System
    public class InventoryRecordsProgram
    {
        public static void Main()
        {
            Console.WriteLine("=== QUESTION 5: Inventory Records System ===");
            Console.WriteLine();

            var inventoryApp = new InventoryApp();

            try
            {
                // Clean start - delete existing file
                inventoryApp.DeleteDataFile();

                // Step 1: Seed sample data
                inventoryApp.SeedSampleData();

                // Step 2: Save data to persist to disk
                inventoryApp.SaveData();

                // Step 3: Clear memory and simulate new session
                inventoryApp.ClearMemory();

                // Verify memory is clear
                Console.WriteLine("=== Verifying Memory is Clear ===");
                inventoryApp.PrintAllItems();

                // Step 4: Load data from file
                inventoryApp.LoadData();

                // Step 5: Print all items to confirm data was recovered
                inventoryApp.PrintAllItems();

                Console.WriteLine("=== System Test Completed Successfully ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"System Error: {ex.Message}");
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}
