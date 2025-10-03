using System;
using System.Collections.Generic;
using System.Linq;
namespace Assignment3;


public class CategoryService
{
    private readonly List<Category> _categories = new List<Category>
    {
        new Category { Id = 1, Name = "Beverages" },
        new Category { Id = 2, Name = "Condiments" },
        new Category { Id = 3, Name = "Confections" }
    };

    public List<Category> GetCategories() => _categories;

    public Category? GetCategory(int Id) =>
        _categories.FirstOrDefault(c => c.Id == Id);

    public bool CreateCategory(int id, string name)
    {
        if (_categories.Any(c => c.Id == id)) return false;
        _categories.Add(new Category { Id = id, Name = name });
        return true;
    }

    public bool UpdateCategory(int id, string newName)
    {
        var category = GetCategory(id);
        if (category == null) return false;
        category.Name = newName;
        return true;
    }

    public bool DeleteCategory(int id)
    {
        var category = GetCategory(id);
        if (category == null) return false;
        _categories.Remove(category);
        return true;
    }
}

