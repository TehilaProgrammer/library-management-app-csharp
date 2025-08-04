using Library.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.Repository
{
    public interface ICategoryRepository
    {
        public List<Category> GetCategories();

        public Category GetCategoryById(int id);

        public void DeleteCategory(int id);

        public Category updateCategory(Category category, int id);

        public Category addCategory(Category category);

    }
}
