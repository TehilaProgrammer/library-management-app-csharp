using Library.Core.Models;
using Library.Core.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Data.Repository
{
    public class CategoryRepository:ICategoryRepository
    {
        private readonly DataContext _context;

        public CategoryRepository (DataContext context)
        {
            _context = context;
        }
        public List<Category> GetCategories()
        {
            return _context.Categories.Include(c => c.Books).ToList();
        }

        public Category GetCategoryById(int id)
        {
            return _context.Categories.FirstOrDefault(c => c.Id == id);
            
        }

        public void DeleteCategory(int id)
        {
            Category c= GetCategoryById(id);
            _context.Categories.Remove(c);
            _context.SaveChanges();
        }

        public Category updateCategory(Category category, int id)
        {
            Category c = GetCategoryById(id);
            c.Name= category.Name;
            _context.Categories.Update(c);
            _context.SaveChanges();
            return c;
        }

        public Category addCategory(Category category)
        {
            _context.Categories.Add(category);
            return category;
        }

    }
}
