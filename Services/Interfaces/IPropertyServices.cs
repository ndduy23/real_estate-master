using Core.Models;
using Services.FilterModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces
{
    public interface IPropertyServices
    {
        public IEnumerable<Property> GetAll();
        Property GetById(int Id);

        bool Delete(Property entity);
        IEnumerable<Property>  GetList(FilterProprety filter,out int TotalRows);
        Property Create(Property entity);
        bool Update(int Id,Property entity);
    }
}
