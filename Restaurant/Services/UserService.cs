using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Restaurant.Data;
using Restaurant.Models;
using Restaurant.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Services
{
    public class UserService : IUserService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
        public UserService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<User?> LoginUserAsync(string username, string password)
        {
            ValidateLogin(username, password);

            using (var context = _contextFactory.CreateDbContext())
            {
                var user = await context.Users
                .Include(x => x.Cart)
                .FirstOrDefaultAsync(x => x.Username == username);

                if (user == null || !await PasswordHasher.VerifyPassword(password, user.Password))
                    return null;

                return user;
            }
        }

        public async Task<User> UpdateUserAsync(User updated)
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                { 
                    context.Users.Update(updated);
                    await context.SaveChangesAsync();
                    return updated;
                }
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Could not update user in database.", ex);
            }
        }

        public async Task<bool> DeleteUserAsync(User user)
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    context.Users.Remove(user);
                    await context.SaveChangesAsync();

                    return true;
                }
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("Could not delete user from database.", ex);
            }
        }


        public async Task<bool> RegisterUserAsync(
                string firstName,
                string lastName,
                string username,
                string email,
                string password)
        {
            ValidateRegistration(
                firstName,
                lastName,
                username,
                email,
                password);


            if (await UsernameExistsAsync(username))
            {
                throw new InvalidOperationException(
                    "Username already exists.");
            }


            if (await EmailExistsAsync(email))
            {
                throw new InvalidOperationException(
                    "Email already exists.");
            }

            var cart = new Cart();

            var user = new User
            {
                FirstName = firstName,
                LastName = lastName,
                Username = username,
                Email = email,
                Password = await PasswordHasher.HashPassword(password)
            };

            user.Cart = cart;


            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    context.Users.Add(user);
                    await context.SaveChangesAsync();

                    return true;
                }
            }
            catch (DbUpdateException ex) when (ex.InnerException is MySqlException { ErrorCode: MySqlErrorCode.DuplicateKeyEntry } dup)
            {
                if (dup.Message.Contains("IX_Users_Username"))
                    throw new InvalidOperationException("Username already exists.", ex);

                if (dup.Message.Contains("IX_Users_Email"))
                    throw new InvalidOperationException("Email already exists.", ex);

                throw new InvalidOperationException("Username or email already exists.", ex);
            }
            catch (DbUpdateException ex)
            {
                throw new Exception(
                    "Could not save user to database.", ex);
            }
        }


        public async Task<bool> UsernameExistsAsync(string username)
        {
            using (var context = _contextFactory.CreateDbContext())
            {
                return await context.Users
                   .AnyAsync(x => x.Username == username);
            }
        }


        public async Task<bool> EmailExistsAsync(string email)
        {
            using (var context = _contextFactory.CreateDbContext())
            {
                return await context.Users
                    .AnyAsync(x => x.Email == email);
            }   
        }



        private static void ValidateLogin(
            string username,
            string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException(
                    "Username is required.");

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException(
                    "Password is required.");
        }


        private static void ValidateRegistration(
            string firstName,
            string lastName,
            string username,
            string email,
            string password)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException(
                    "First name is required.");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException(
                    "Last name is required.");

            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException(
                    "Username is required.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException(
                    "Email is required.");

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException(
                    "Password is required.");
        }
    }
}
