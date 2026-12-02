using Microsoft.EntityFrameworkCore;
using Restaurant.Data;
using Restaurant.Models;

namespace Restaurant.Services
{
    public class CartItemService : ICartItemService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        private readonly IUserSession _userSession;

        public CartItemService(IDbContextFactory<ApplicationDbContext> contextFactory, IUserSession userSession)
        {
            _contextFactory = contextFactory;
            _userSession = userSession;
        }

        public async Task<bool> AddItemToCart(CartItem item)
        {
            var userId = _userSession.CurrentUser!.Id;

            using (var context = _contextFactory.CreateDbContext())
            {
                var ownsCart = await context.Carts.AnyAsync(c => c.Id == item.CartId && c.UserId == userId);
                if (!ownsCart)
                {
                    return false;
                }

                var existing = await context.CartItems
                    .FirstOrDefaultAsync(x => x.CartId == item.CartId && x.MealId == item.MealId);

                if (existing != null)
                {
                    existing.Quantity += item.Quantity;
                }
                else
                {
                    context.CartItems.Add(item);
                }

                await context.SaveChangesAsync();
                return true;
            }
        }

        public async Task<bool> DeleteItemFromCart(CartItem item)
        {
            var userId = _userSession.CurrentUser!.Id;

            using (var context = _contextFactory.CreateDbContext())
            {
                var existing = await context.CartItems
                    .FirstOrDefaultAsync(x => x.Id == item.Id && x.Cart.UserId == userId);

                if (existing == null)
                {
                    return false;
                }

                context.CartItems.Remove(existing);
                await context.SaveChangesAsync();
                return true;
            }
        }
    }
}