using EFP48.Data;
using EFP48.Data.Entity;
using System;
using System.Collections.Generic;
using System.Linq;

namespace WpfApp1
{
    public class CategoryMenu
    {
        public void Menu()
        {
            while (true)
            {
                Console.WriteLine("\n------MENU----------");
                Console.WriteLine("1) Get all categories");
                Console.WriteLine("2) Add new category");
                Console.WriteLine("3) Delete category");
                Console.WriteLine("4) Find category");
                Console.WriteLine("5) Update category");
                Console.WriteLine("0) Exit");

                Console.Write("Your choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        GetAllCategories();
                        break;
                    case "2":
                        AddCategory();
                        break;
                    case "3":
                        DeleteCategory();
                        break;
                    case "4":
                        FindCategory();
                        break;
                    case "5":
                        UpdateCategory();
                        break;
                    case "0":
                        return;
                }
            }
        }

        public void GetAllCategories()
        {
            using var db = new Db();
            List<Category> categories = db.Categories.ToList();
            Console.WriteLine("\nCategories:");
            foreach (var c in categories)
            {
                Console.WriteLine(c);
            }
        }

        public void AddCategory()
        {
            using var db = new Db();
            Console.Write("Enter category name: ");
            string name = Console.ReadLine();
            Console.Write("Enter category description: ");
            string description = Console.ReadLine();

            var category = new Category
            {
                Id = Guid.NewGuid(),
                Name = name,
                Description = description,
                CreatedAt = DateTime.Now,
            };
            db.Categories.Add(category);
            db.SaveChanges();
            Console.WriteLine("Category added!");
        }

        public void DeleteCategory()
        {
            using var db = new Db();
            Console.Write("Enter category ID: ");
            Guid id = Guid.Parse(Console.ReadLine());
            var category = db.Categories.Find(id);
            if (category != null)
            {
                db.Categories.Remove(category);
                db.SaveChanges();
                Console.WriteLine("Category deleted!");
            }
            else
            {
                Console.WriteLine("Category not found!");
            }
        }

        public void FindCategory()
        {
            using var db = new Db();
            Console.Write("Enter category ID: ");
            Guid id = Guid.Parse(Console.ReadLine());
            var category = db.Categories.Find(id);
            if (category != null)
                Console.WriteLine(category);
            else
                Console.WriteLine("Category not found!");
        }

        public void UpdateCategory()
        {
            using var db = new Db();
            Console.Write("Enter category ID: ");
            Guid id = Guid.Parse(Console.ReadLine());
            var category = db.Categories.Find(id);
            if (category != null)
            {
                Console.Write("New name: ");
                category.Name = Console.ReadLine();
                Console.Write("New description: ");
                category.Description = Console.ReadLine();
                db.SaveChanges();
                Console.WriteLine("Category updated!");
            }
            else
            {
                Console.WriteLine("Category not found!");
            }
        }
    }
}