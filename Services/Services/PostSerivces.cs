using Core;
using Core.Enum;
using Core.Extention;
using Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Services.Enum;
using Services.FilterModel;
using Services.Interfaces;
using Services.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services.Services
{
    public class PostSerivces : IPostSerivces
    {
        private readonly ILogger<PostSerivces> logger;
        private readonly BatdongsanContext context;
        public PostSerivces(ILogger<PostSerivces> _logger, BatdongsanContext _context)
        {
            logger = _logger;
            context = _context;
        }
        public PostResult UpdatePost(int Id, Post post, List<PostProperty> postProperty = null, List<Hashtag> hashTag = null, int[] IdsImage = null)
        {
            PostResult postResult = new PostResult();
            try
            {
                var local = context.Set<Post>()
                .Local
                .FirstOrDefault(entry => entry.PostId.Equals(Id));
                post.Created = DateTime.Now;
                post.Updated = DateTime.Now;
                post.UserId =AccessControl.UserId;
                if (local != null)
                {
                    // detach
                    context.Entry(local).State = EntityState.Detached;
                }
                else
                    context.Entry(post).State = EntityState.Modified;
                 context.Entry(post).Property(x=>x.Created).IsModified = false;
                var result = context.Posts.Update(post);
                context.SaveChanges();
                if(hashTag != null)
                    if(!CreateTagForPost(result.Entity.PostId, hashTag))
                    {
                        postResult.Code = "warn";
                        postResult.MessageError.Add("Tạo Tag bị lỗi");
                    }
                if(postProperty != null)
                    if (!UpdateProprety(result.Entity.PostId, postProperty))
                    {
                        postResult.Code =  "warn";
                        postResult.MessageError.Add("Tạo thuộc tính bị lỗi");
                    }
                if(IdsImage != null)
                    if (!UpdateImage(result.Entity.PostId, IdsImage))
                    {
                        postResult.Code =  "warn";
                        postResult.MessageError.Add("Tạo thuộc tính bị lỗi");
                    }
                return postResult;
            }
            catch (Exception ex)
            {
                postResult.Code =  "error";
                postResult.MessageError.Add("Cập nhập bị lỗi!");
                logger.LogError("Error CreatePost",ex);
                return postResult;
            }
        }
        public bool UpdateStatus(int Id, int Status)
        {
            try
            {
                var result = context.Posts.FirstOrDefault(x=>x.PostId == Id);
                result.Status = Status;
                context.Posts.Attach(result);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError("UpdateStatus error",ex);
                return false;
            }
        }
        public bool UpdatePost(Post post)
        {
            try
            {
                post.Updated = DateTime.Now;
                var result = context.Posts.Update(post);
                int? IdPost = result?.Entity?.PostId;
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError("Error UpdatePost",ex);
                return false;
            }
        }
        public PostResult CreatePost(Post post,List<PostProperty> postProperty = null,List<Hashtag> hashTag = null,int[] IdsImage = null)
        {
            PostResult postResult = new PostResult();
            try
            {
                post.Created = DateTime.Now;
                post.Updated = DateTime.Now;
                post.UserId =AccessControl.UserId;
                var result = context.Posts.Add(post);
                context.SaveChanges();
                if(hashTag != null)
                    if(!CreateTagForPost(result.Entity.PostId, hashTag))
                    {
                        postResult.Code =  "warn";
                        postResult.MessageError.Add("Tạo Tag bị lỗi");
                    }
                if(postProperty != null)
                    if (!UpdateProprety(result.Entity.PostId, postProperty))
                    {
                        postResult.Code =  "warn";
                        postResult.MessageError.Add("Tạo thuộc tính bị lỗi");
                    }
                if(IdsImage != null)
                    if (!UpdateImage(result.Entity.PostId, IdsImage))
                    {
                        postResult.Code =  "warn";
                        postResult.MessageError.Add("Tạo thuộc tính bị lỗi");
                    }
                return postResult;
            }
            catch (Exception ex)
            {
                logger.LogError("Error CreatePost",ex);
                return postResult;
            }
        }


        public Post CreatePost(Post post, List<PostProperty> postProperty = null)
        {
            try
            {
                var result = context.Posts.Add(post);
                context.SaveChanges();
                return result.Entity;
            }
            catch (Exception ex)
            {
                logger.LogError("Error CreatePost", ex);
                return null;
            }
        }

        public Post CreatePost(Post post)
        {
            throw new NotImplementedException();
        }

        public bool DeletePost(Post post)
        {
            try
            {
                var lstProperty = context.PostProperties.Where(x => x.PostId == post.PostId);
                if (lstProperty?.Count() > 0)
                {
                    DeletePropretyOfPost(post.PostId);
                }
                context.Posts.Remove(post);
                context.SaveChanges();
                return true;

            }
            catch (Exception ex)
            {
                logger.LogError("Error CreatePost", ex);
                return false;
            }
        }

        public Post GetById(int Id)
        {
            try
            {
                 return context.Posts.Include(x=>x.Category)
                .Include(x => x.PostProperties)
                .Include(x => x.ImagePosts).ThenInclude(y=>y.Image)
                .FirstOrDefault(x=>x.PostId == Id);
            }
            catch (Exception ex)
            {
                logger.LogError("Error GetById",ex);
                return null;
            }
        }

        public async Task<Post> GetPostByIdAsync(int Id)
        {
            return await context.Posts
                .Include(x => x.ImagePosts)
                    .ThenInclude(y=>y.Image)
                .Include(x => x.HashtagPost)
                    .ThenInclude(y => y.Hashtag)
                .Include(x => x.PostProperties)
                    .ThenInclude(y => y.Property)
                .Include(x => x.Category)
                .Include(x => x.Territories)
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.PostId == Id);
        }

        public IEnumerable<Post> GetPosts(FilterPost filterPost, out int TotalRows)
        {
            IEnumerable<Post> query = context.Posts.AsQueryable();
            try
            {

                TotalRows = 0;
                  if (filterPost.UserId != 0)
                    query = query.Where(x => x.UserId == filterPost.UserId).AsQueryable();
                if (filterPost.FromPrice > 0)
                    query = query.Where(x => x.Price > filterPost.FromPrice).AsQueryable();
                if (filterPost.ToPrice > 0 && (filterPost.FromPrice < filterPost.ToPrice))
                    query = query.Where(x => x.Price < filterPost.ToPrice).AsQueryable();
                if (filterPost.Status != 0)
                    query = query.Where(x => x.Status == filterPost.Status).AsQueryable();
                if (!string.IsNullOrEmpty(filterPost.Titile))
                    query = query.Where(x => x.Title.Contains(filterPost.Titile)).AsQueryable();
                 if (filterPost.FromDate != null)
                    query = query.Where(x => x.UploadTime > filterPost.FromDate).AsQueryable();
                TotalRows = query.Count();
                query = Extention.Paging<Post>(query, filterPost.PageSize, filterPost.PageIndex);
                query = OrderByPost(query, filterPost.OrderBy);
                return query;
            }
            catch (Exception ex)
            {
                logger.LogError("Error GetPosts", ex);
                TotalRows = 0;
                return null;
            }

        }

        public async Task<(List<Post>, int)> GetPostsAsync(FilterPost filterPost)
        {
            var query = context.Posts.Include(x => x.Category)
                .Include(x => x.ImagePosts).ThenInclude(y=>y.Image).AsQueryable();
            var TotalRows = 0;
            try
            {

                if (filterPost.FromPrice > 0)
                    query = query.Where(x => x.Price > filterPost.FromPrice).AsQueryable();
                if (filterPost.ToPrice > 0 && (filterPost.FromPrice < filterPost.ToPrice))
                    query = query.Where(x => x.Price < filterPost.ToPrice).AsQueryable();
                if (filterPost.Status != 0)
                    query = query.Where(x => x.Status == filterPost.Status).AsQueryable();
                if (!string.IsNullOrEmpty(filterPost.Titile))
                    query = query.Where(x => x.Title.Contains(filterPost.Titile)).AsQueryable();
                if (filterPost.CategoryId > 0)
                    query = query.Where(x => x.CategoryId == filterPost.CategoryId);
                if (filterPost.TerritoriesId > 0)
                    query = query.Where(x => x.TerritoriesId == filterPost.TerritoriesId);
                if (filterPost.FromArea > 0)
                    query = query.Where(x => x.With * x.Length >= filterPost.FromArea);
                if(filterPost.ToPrice > 0)
                    query = query.Where(x => x.With * x.Length <= filterPost.ToPrice);
                if (filterPost.DirectionType > 0)
                    query = query.Where(x => x.DirectionType == filterPost.DirectionType);
                if (filterPost.Contract > 0)
                    query = query.Where(x => x.Contract == filterPost.Contract);
                TotalRows = await query.CountAsync();
                query = query.Take(filterPost.PageSize).Skip((filterPost.PageIndex - 1) * filterPost.PageSize);
                query = OrderByPost(query, filterPost.OrderBy);
                return (await query.ToListAsync(), TotalRows);
            }
            catch (Exception ex)
            {
                logger.LogError("Error GetPosts", ex);
                return (new List<Post>(), TotalRows);
            }

        }


    #region Method
      private bool UpdateImage(int postId,int[] lstImageId)
        {
            List<ImagePost> lstImage = new List<ImagePost>();
            try
            {
                var oldImagePosts  = context.ImagePosts.Where(x=>x.PostId == postId);
                if(oldImagePosts?.Count() > 0)
                {
                    context.ImagePosts.RemoveRange(oldImagePosts);
                    context.SaveChanges();
                }
                int index = 1;
                foreach (var item in lstImageId)
                {
                    lstImage.Add(new ImagePost() { 
                        ImageId = item,
                        PostId = postId,
                        Index = index
                    });
                    index++;
                }
                context.ImagePosts.AddRange(lstImage);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError("error UpdateImage",ex);
                return false;
            }
           
        }
        private bool CreateTagForPost(int PostId,List<Hashtag> hashtag)
        {
            List<HashtagPost> hsPost = new List<HashtagPost>();
            try
            {
                context.HashTags.AddRange(hashtag);
                context.SaveChanges();
                foreach (var item in hashtag)
                {
                    hsPost.Add(new HashtagPost()
                    {
                        HashtagId = item.HashtagId,
                        PostId = PostId
                    });
                }
                context.HashTagPost.AddRange(hsPost);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError("error CreateTagForPost",ex);
                return false;
            }
        }
        private bool UpdateProprety(int postId,List<PostProperty> postProperties)
        {
            try
            {
                var oldProprety  = context.PostProperties.Where(x=>x.PostId == postId);
                if(oldProprety?.Count() > 0)
                {
                    context.PostProperties.RemoveRange(oldProprety);
                    context.SaveChanges();
                }
                postProperties.ForEach((item) =>
                {
                    item.PostId = postId;
                });
                context.PostProperties.AddRange(postProperties);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError("UpdateProprety error",ex);
                return false;
            }
        }
        private bool DeletePropretyOfPost(int PostId)
        {
            logger.LogInformation(string.Format("DeletePropretyOfPost with Id:{0}",PostId));
            try
            {
                var lstProprety = context.PostProperties.Where(x=>x.PostId == PostId);
                if(lstProprety?.Count()> 0)
                {
                    context.PostProperties.RemoveRange(lstProprety);
                    context.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError("Error DeletePropretyOfPost",ex);
                return false;
            }
        }
        private IEnumerable<Post> OrderByPost(IEnumerable<Post> lstPost, int[] OrderByType)
        {
            if (OrderByType != null)
            {
                foreach (var orderItem in OrderByType)
                {
                    switch (orderItem)
                    {
                        case (int)PostOrderByType.OrderByPirce:
                            lstPost = lstPost.OrderBy(x => x.Price);
                            break;
                        case (int)PostOrderByType.OrderByPirceDesc:
                            lstPost = lstPost.OrderByDescending(x => x.Price);
                            break;
                        case (int)PostOrderByType.OrderByAcreage:
                            lstPost = lstPost.OrderBy(x => x.Length).ThenBy(x => x.With);
                            break;
                        case (int)PostOrderByType.OrderByAcreageDesc:
                            lstPost = lstPost.OrderByDescending(x => x.Length).ThenByDescending(x => x.With);
                            break;
                        case (int)PostOrderByType.OrderByUploadTime:
                            lstPost = lstPost.OrderBy(x => x.UploadTime);
                            break;
                        case (int)PostOrderByType.OrderByUploadTimeDesc:
                            lstPost = lstPost.OrderByDescending(x => x.UploadTime);
                            break;
                        default:
                            break;
                    }
                }
            }

            return lstPost;
        }

        private IQueryable<Post> OrderByPost(IQueryable<Post> lstPost, int[] OrderByType)
        {
            if (OrderByType != null)
            {
                foreach (var orderItem in OrderByType)
                {
                    switch (orderItem)
                    {
                        case (int)PostOrderByType.OrderByPirce:
                            lstPost = lstPost.OrderBy(x => x.Price);
                            break;
                        case (int)PostOrderByType.OrderByPirceDesc:
                            lstPost = lstPost.OrderByDescending(x => x.Price);
                            break;
                        case (int)PostOrderByType.OrderByAcreage:
                            lstPost = lstPost.OrderBy(x => x.Length).ThenBy(x => x.With);
                            break;
                        case (int)PostOrderByType.OrderByAcreageDesc:
                            lstPost = lstPost.OrderByDescending(x => x.Length).ThenByDescending(x => x.With);
                            break;
                        default:
                            break;
                    }
                }
            }

            return lstPost;
        }
        #endregion


    }
}
