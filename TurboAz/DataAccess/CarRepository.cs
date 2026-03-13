using Microsoft.EntityFrameworkCore;
using TurboAz.Entities;
using System.Collections.Generic;
using System.Linq;

namespace TurboAz.DataAccess
{
    public class CarRepository
    {
        private readonly AppDbContext _context = new();

        public void Add(Car car)
        {
            _context.Cars.Add(car);
            _context.SaveChanges();
        }

        public void Delete(int carId)
        {
            var car = _context.Cars.Find(carId);
            if (car != null)
            {
                _context.Cars.Remove(car);
                _context.SaveChanges();
            }
        }

        public void Update(Car car)
        {
            _context.Cars.Update(car);
            _context.SaveChanges();
        }

        public List<Car> GetFiltered(string? search = null, bool? isNew = null, decimal? minPrice = null, decimal? maxPrice = null)
        {
            var query = _context.Cars
                .Include(c => c.Brand)
                .Include(c => c.Color)
                .Include(c => c.User)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c =>
                    c.Brand.Name.ToLower().Contains(search.ToLower()) ||
                    c.Model.ToLower().Contains(search.ToLower()) ||
                    c.User.FullName.ToLower().Contains(search.ToLower()));
            }

            if (isNew.HasValue)
                query = query.Where(c => c.IsNew == isNew.Value);

            if (minPrice.HasValue)
                query = query.Where(c => c.Qiymet >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(c => c.Qiymet <= maxPrice.Value);

            return query.ToList();
        }

        public Brand GetOrCreateBrand(string name)
        {
            var brand = _context.Brands.FirstOrDefault(b => b.Name.ToLower() == name.ToLower());
            if (brand == null)
            {
                brand = new Brand { Name = name };
                _context.Brands.Add(brand);
                _context.SaveChanges();
            }
            return brand;
        }

        public Color GetOrCreateColor(string name)
        {
            var color = _context.Colors.FirstOrDefault(c => c.Name.ToLower() == name.ToLower());
            if (color == null)
            {
                color = new Color { Name = name };
                _context.Colors.Add(color);
                _context.SaveChanges();
            }
            return color;
        }

        public User GetOrCreateUser(string fullName, string phone)
        {
            var user = _context.Users.FirstOrDefault(u => u.Phone == phone);
            if (user == null)
            {
                user = new User { FullName = fullName, Phone = phone };
                _context.Users.Add(user);
                _context.SaveChanges();
            }
            return user;
        }
    }
}