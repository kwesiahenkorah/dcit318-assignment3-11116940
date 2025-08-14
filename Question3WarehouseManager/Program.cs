
using System;
using System.Collections.Generic;
using System.Linq;

namespace Question3WarehouseManager
{
    // (a) Marker interface
    public interface IInventoryItem
    {
        int Id { get; }
        string Name { get; }
        int Quantity { get; set; }
    }

    // (b) ElectronicItem
    public class ElectronicItem : IInventoryItem
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public int Quantity { get; set; }
        public string Brand { get; init; } = string.Empty;
        public int WarrantyMonths { get; init; }

        public ElectronicItem(int id, string name, int quantity, string brand, int warrantyMonths)
        {
            Id = id; Name = name; Quantity = quantity; Brand = brand; WarrantyMonths = warrantyMonths;
        }

        public override string ToString() => $"(E) #{Id} {Name} x{Quantity} | {Brand} | {WarrantyMonths} mo warranty";
    }

    // (c) GroceryItem
    public class GroceryItem : IInventoryItem
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public int Quantity { get; set; }
        public DateTime ExpiryDate { get; init; }

        public GroceryItem(int id, string name, int quantity, DateTime expiryDate)
        {
            Id = id; Name = name; Quantity = quantity; ExpiryDate = expiryDate;
        }

        public override string ToString() => $"(G) #{Id} {Name} x{Quantity} | Exp: {ExpiryDate:d}";
    }

    // (e) Custom exceptions
    public class DuplicateItemException : Exception
    {
        public DuplicateItemException(string message) : base(message) { }
    }

    public class ItemNotFoundException : Exception
    {
        public ItemNotFoundException(string message) : base(message) { }
    }

    public class InvalidQuantityException : Exception
    {
        public InvalidQuantityException(string message) : base(message) { }
    }

    // (d) Generic InventoryRepository<T>
    public class InventoryRepository<T> where T : IInventoryItem
    {
        private readonly Dictionary<int, T> _items = new();

        public void AddItem(T item)
        {
            if (_items.ContainsKey(item.Id))
                throw new DuplicateItemException($"Item with ID {item.Id} already exists.");
            _items[item.Id] = item;
        }

        public T GetItemById(int id)
        {
            if (!_items.TryGetValue(id, out var item))
                throw new ItemNotFoundException($"Item with ID {id} not found.");
            return item;
        }

        public void RemoveItem(int id)
        {
            if (!_items.Remove(id))
                throw new ItemNotFoundException($"Cannot remove. Item with ID {id} not found.");
        }

        public List<T> GetAllItems() => _items.Values.ToList();

        public void UpdateQuantity(int id, int newQuantity)
        {
            if (newQuantity < 0) throw new InvalidQuantityException("Quantity cannot be negative.");
            var item = GetItemById(id);
            item.Quantity = newQuantity;
        }
    }

    // (f) Warehouse Manager
    public class WareHouseManager
    {
        private readonly InventoryRepository<ElectronicItem> _electronics = new();
        private readonly InventoryRepository<GroceryItem> _groceries = new();

        public void SeedData()
        {
            // Electronics
            _electronics.AddItem(new ElectronicItem(1, "Laptop", 10, "Lenovo", 24));
            _electronics.AddItem(new ElectronicItem(2, "Smartphone", 25, "Samsung", 12));
            _electronics.AddItem(new ElectronicItem(3, "Router", 15, "TP-Link", 18));

            // Groceries
            _groceries.AddItem(new GroceryItem(101, "Rice (5kg)", 40, DateTime.Today.AddMonths(12)));
            _groceries.AddItem(new GroceryItem(102, "Milk (1L)", 60, DateTime.Today.AddMonths(3)));
            _groceries.AddItem(new GroceryItem(103, "Eggs (crate)", 20, DateTime.Today.AddDays(21)));
        }

        public void PrintAllItems<T>(InventoryRepository<T> repo) where T : IInventoryItem
        {
            foreach (var item in repo.GetAllItems())
            {
                Console.WriteLine(item);
            }
        }

        public void IncreaseStock<T>(InventoryRepository<T> repo, int id, int quantity) where T : IInventoryItem
        {
            try
            {
                var current = repo.GetItemById(id);
                repo.UpdateQuantity(id, current.Quantity + quantity);
                Console.WriteLine($"Stock increased. #{id} now has {current.Quantity} units.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[IncreaseStock Error] {ex.Message}");
            }
        }

        public void RemoveItemById<T>(InventoryRepository<T> repo, int id) where T : IInventoryItem
        {
            try
            {
                repo.RemoveItem(id);
                Console.WriteLine($"Removed item #{id} successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Remove Error] {ex.Message}");
            }
        }

        public static void Main()
        {
            var mgr = new WareHouseManager();
            mgr.SeedData();

            Console.WriteLine("Groceries:");
            mgr.PrintAllItems(mgr._groceries);
            Console.WriteLine("\nElectronics:");
            mgr.PrintAllItems(mgr._electronics);

            Console.WriteLine("\n-- Exception demos --");
            try
            {
                mgr._electronics.AddItem(new ElectronicItem(1, "Duplicate Laptop", 5, "Lenovo", 24));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Duplicate Add] {ex.Message}");
            }

            // Remove non-existent
            mgr.RemoveItemById(mgr._groceries, 999);

            // Invalid quantity
            try
            {
                mgr._groceries.UpdateQuantity(101, -5);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Invalid Quantity] {ex.Message}");
            }
        }
    }
}
