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
    public class CompanyRepository : Repository1<Company> , ICompanyRepository
    {
        private ApplicationDbContext _db;
        public CompanyRepository(ApplicationDbContext db) : base(db)
            {
            _db = db;
        }

       
        public void Update(Company obj)
        {
           _db.Companies.Update(obj);
        }
    }
}
