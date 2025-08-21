using Core.Models;
using Services.Enum;
using Services.FilterModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface ICategoriesServices
    {
        IEnumerable<Category> GetAll();
        Category GetById(int Id);

        bool Delete(Category entity);
        IEnumerable<Category>  GetList(FilterCategory filter,out int TotalRows);
        Category Create(Category entity);
        bool Update(int Id,Category entity);
        Task<List<Category>> GetByTypeAsync(CategoryType type);
    }
}
