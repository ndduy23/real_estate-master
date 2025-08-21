using System;
using System.Collections.Generic;
using System.Text;

namespace Services.FilterModel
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
    public class TerritoriesFilter: IFilter
    {
        public string Name { get; set; } = string.Empty;
        public Nullable<int> StatusId { get; set; } = null;
        public string PackageName { get; set; }
        public string Ten { get; set; }
        public Nullable<bool> OrderIndex { get; set; } = null;
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
