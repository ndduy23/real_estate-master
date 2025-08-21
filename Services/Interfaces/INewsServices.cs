using Core.Models;
using Services.FilterModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface INewsServices
    {
        public Task<(List<News>, int)> GetNewsAsync(FilterNews filter);

        public Task<News> GetNewsByIdAsync(int id);

        Task<News> UpdateAsync(int id, News news);

        Task<News> CreateAsync(News news);
    }
}
