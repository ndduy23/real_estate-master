using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.OutputModel
{
    public class TerritoryModel
    {
        public class FilterTerritoryModel
        {
            public string Name { get; set; } = string.Empty;
            public int? ParentId { get; set; } = null;
            public byte? LevelObject { get; set; } = 1;
            public int? StatusId { get; set; } = null;
            public bool? OrderIndex { get; set; } = null;
            public int? PageIndex { get; set; } = 1;
            public int? PageSize { get; set; } = 9999;
        }
        public class TerritoriesOutput
        {
            public int? ParentId { get; set; } = null;
            public byte? LevelObject { get; set; } = 1; //Default province
            public string ProvinceName { get; set; } = string.Empty;
            public string DistrictName { get; set; } = string.Empty;
            public int TotalItems { get; set; }
            public bool IsReLoad { get; set; }
            public IEnumerable<Territories> ListTerritories { get; set; }
        }
        public class TerritoryInput
        {
            public int? ParentId { get; set; } = null;
            public byte? LevelObject { get; set; } = 1; //Default province
            public string ProvinceName { get; set; } = string.Empty;
            public string DistrictName { get; set; } = string.Empty;
            
            public Territories TerritoryItem { get; set; }
        }
        //Level 1: province; level 2: district; level 3: town
    }
}
