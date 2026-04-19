using app.Reposetories;
using Domain.Entites;
using infrastucther.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace infrastucther.Reposetories
{
    public class UserReposetories<T> : IGenerirReposetories<T>where T : class
    {
        private readonly DBconict _context;
        private readonly DbSet<T> _dbSet;

        public UserReposetories(DBconict context) {
            _context = context; 
            _dbSet = _context.Set<T>();
        }

        
    }
}
