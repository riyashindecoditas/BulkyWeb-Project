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
    public class OrderHeaderRepository : Repository1<OrderHeader> , IOrderHeaderRepository
    {
        private ApplicationDbContext _db;
        public OrderHeaderRepository(ApplicationDbContext db) : base(db)
            {
            _db = db;
        }

       
        public void Update(OrderHeader obj)
        {
           _db.OrderHeaders.Update(obj);
        }
    }
}
