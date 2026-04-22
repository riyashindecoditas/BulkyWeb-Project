using Bulky.DataAccess.Data;
using Bulky.DataAccess.Repository.IRepository;
using Bulky.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Bulky.DataAccess.Repository;

namespace Bulky.DataAccess.Repository
{
    public class CategoryRepository : Repository1<Category> , ICategoryRepository
    {
        private ApplicationDbContext _db;
        public CategoryRepository(ApplicationDbContext db) : base(db)
            {
            _db = db;
        }

       
        public void Update(Category obj)
        {
           _db.Categories.Update(obj);
        }
    }
}
