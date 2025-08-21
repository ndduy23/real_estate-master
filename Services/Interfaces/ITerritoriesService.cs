using Core.Models;
using Services.FilterModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces
{
    public interface ITerritoriesService
    {
        public string GetAdressDetail (int Id);
        List<Territories> GetAll();
        IEnumerable<Territories> GetAllFilter(TerritoriesFilter modelInput, out int totalItem);
        IEnumerable<Territories> GetAllParent(FilterTerritoryModel modelInput, out int totalItem);
        Territories GetById(int id);
        Territories Create(Territories territories);
        bool Edit(Territories territories);
        bool Delete(int id);
    }
}
