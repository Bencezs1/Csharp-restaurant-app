using Microsoft.EntityFrameworkCore;
using Restaurant.Data;
using Restaurant.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Services
{
    public class CartService : ICartService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public CartService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<Cart?> GetCart(int id)
        {
            using (var context = _contextFactory.CreateDbContext())
            {
                return await context.Carts
                    .Include(x => x.User)
                    .Include(x => x.Items)
                    .ThenInclude(x => x.Meal)
                    .FirstOrDefaultAsync(x => x.Id == id);
            }
        }
    }
}
