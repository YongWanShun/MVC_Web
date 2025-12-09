using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;

namespace MVC_crud.Controllers
{
    // 简单的 ViewModel 用来模拟文章数据，实际开发时请移至 Models 文件夹
    public class ForumPostViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public string AuthorAvatar { get; set; } = string.Empty; // 暂时用颜色或首字母代替图片
        public DateTime CreatedAt { get; set; }
        public int ViewCount { get; set; }
        public int ReplyCount { get; set; }
        public string Category { get; set; } = string.Empty;
    }

    public class ForumController : Controller
    {
        public IActionResult Forum()
        {
            // 模拟数据库中的文章数据
            var posts = new List<ForumPostViewModel>
            {
                new ForumPostViewModel
                {
                    Id = 1,
                    Title = "標題",
                    Content = "内容",
                    AuthorName = "作者",
                    AuthorAvatar = "#0d6efd", // 蓝色
                    CreatedAt = DateTime.Now.AddHours(-2),
                    ViewCount = 120,
                    ReplyCount = 15,
                    Category = "分類"
                },
                new ForumPostViewModel
                {
                    Id = 2,
                    Title = "標題",
                    Content = "内容",
                    AuthorName = "作者",
                    AuthorAvatar = "#dc3545", // 红色
                    CreatedAt = DateTime.Now.AddDays(-1),
                    ViewCount = 85,
                    ReplyCount = 8,
                    Category = "分類"
                },
                new ForumPostViewModel
                {
                    Id = 3,
                    Title = "標題",
                    Content = "内容",
                    AuthorName = "作者",
                    AuthorAvatar = "#198754", // 绿色
                    CreatedAt = DateTime.Now.AddDays(-3),
                    ViewCount = 340,
                    ReplyCount = 42,
                    Category = "分類"
                }
            };

            return View(posts);
        }
    }
}