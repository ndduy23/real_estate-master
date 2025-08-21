

using Core.Models;
using Services.FilterModel;
using Services.Result;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IPostSerivces
    {
        bool UpdateStatus(int Id,int Status);
        PostResult CreatePost(Post post,List<PostProperty> postProperty = null,List<Hashtag> hashTag = null,int[] IdsImage = null);
        Post GetById(int Id);
        PostResult UpdatePost(int Id,Post post,List<PostProperty> postProperty = null,List<Hashtag> hashTag = null,int[] IdsImage = null);
        bool DeletePost(Post post);
        IEnumerable<Post>  GetPosts(FilterPost filterPost,out int TotalRows);
        Post CreatePost(Post post);
        bool UpdatePost(Post post);
        Task<(List<Post>, int)> GetPostsAsync(FilterPost filterPost);
        Task<Post> GetPostByIdAsync(int Id);
    }
}
