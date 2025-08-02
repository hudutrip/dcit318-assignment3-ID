using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace InventorySystem
{
    // Marker interface
    public interface IInventoryEntity
    {
        int Id { get; }
    }

    // Immutable InventoryItem record
    public record InventoryItem(int Id, string Name, int Quantity, DateTime DateAdded) : IInventoryEntity;

    // Generic InventoryLogger
    public class InventoryLogger<T> where T : IInventoryEntity
    {
        private List<T> _log;
        private readonly string _filePath;

        public InventoryLogger(string filePath)
        {
            _log = new List<T>();
            _filePath = filePath;
        }

        public void Add(T item)
        {
            _log.Add(item);
        }

        public List<T> GetAll()
        {
            return _log;
        }

        public void SaveToFile()
        {
            try
            {
                using (FileStream fs = new FileStream(_filePath, FileMode.Create))
                {
                    JsonSerializer.Serialize(fs, _log, new JsonSerializerOptions { WriteIndented = true });
                }
                Console.WriteLine($"Data saved successfully to {_filePath}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Error saving data to file: {ex.Message}");
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error serializing data: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error during save: {ex.Message}");
            }
        }

        public void LoadFromFile()
        {
            try
            {
                using (FileStream fs = new FileStream(_filePath, FileMode.Open))
                {
                    _log = JsonSerializer.Deserialize<List<T>>(fs) ?? new List<T>();
                }
                Console.WriteLine($"Data loaded successfully from {_filePath}");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"Error: File not found at {_filePath}. Starting with empty log. {ex.Message}");
                _log = new List<T>();
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error deserializing data: {ex.Message}. Starting with empty log.");
                _log = new List<T>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error during load: {ex.Message}. Starting with empty log.");
                _log = new List<T>();
            }
        }
    }

    // InventoryApp class
    public class InventoryApp
    {
        private InventoryLogger<InventoryItem> _logger;

        public InventoryApp()
        {
            _logger = new InventoryLogger<InventoryItem>("inventory.json");
        }

        public void SeedSampleData()
        {
            _logger.Add(new InventoryItem(1, "Laptop", 10, DateTime.Now));
            _logger.Add(new InventoryItem(2, "Phone", 20, DateTime.Now.AddDays(-1)));
            _logger.Add(new InventoryItem(3, "Bread", 50, DateTime.Now.AddDays(-2)));
            _logger.Add(new InventoryItem(4, "Milk", 30, DateTime.Now.AddDays(-3)));
            _logger.Add(new InventoryItem(5, "Mouse", 15, DateTime.Now.AddDays(-4)));
            Console.WriteLine("Sample data seeded.");
        }

        public void SaveData()
        {
            _logger.SaveToFile();
        }

        public void LoadData()
        {
            _logger.LoadFromFile();
        }

        public void PrintAllItems()
        {
            Console.WriteLine("\nAll Inventory Items:");
            var items = _logger.GetAll();
            if (items.Count == 0)
            {
                Console.WriteLine("No items in inventory.");
            }
            else
            {
                foreach (var item in items)
                {
                    Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Quantity: {item.Quantity}, Added: {item.DateAdded}");
                }
            }
        }

        public static void Main()
        {
            InventoryApp app = new InventoryApp();
            app.SeedSampleData();
            app.SaveData();
            Console.WriteLine("\nClearing memory and simulating new session...");
            app._logger = new InventoryLogger<InventoryItem>("inventory.json"); // Clear memory
            app.LoadData();
            app.PrintAllItems();
        }
    }
}