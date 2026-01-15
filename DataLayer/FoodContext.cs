using BusinessLayer;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DataLayer
{
    public class FoodContext : IDb<Food, int>
    {
        private readonly AppDbContext context;

        public FoodContext()
        {
            context = new AppDbContext();
        }

        public void Create(Food item)
        {
            context.Foods.Add(item);
            context.SaveChanges();
        }

        public Food Read(int key, bool useNavigationalProperties = false, bool isReadOnly = false)
        {
            IQueryable<Food> query = context.Foods;

            if (isReadOnly)
                query = query.AsNoTracking();

            return query.FirstOrDefault(f => f.Id == key);
        }

        public List<Food> ReadAll(bool useNavigationalProperties = false, bool isReadOnly = false)
        {
            IQueryable<Food> query = context.Foods;

            if (isReadOnly)
                query = query.AsNoTracking();

            return query.ToList();
        }

        public void Update(Food item, bool useNavigationalProperties = false)
        {
            Food existing = Read(item.Id);

            if (existing != null)
            {
                context.Entry(existing).CurrentValues.SetValues(item);
                context.SaveChanges();
            }
        }

        public void Delete(int key)
        {
            Food item = Read(key);

            if (item != null)
            {
                context.Foods.Remove(item);
                context.SaveChanges();
            }
        }
    }
}
