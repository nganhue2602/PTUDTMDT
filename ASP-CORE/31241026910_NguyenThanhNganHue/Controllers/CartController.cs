
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _31241026910_NguyenThanhNganHue.Data;
using _31241026910_NguyenThanhNganHue.Models;

namespace _31241026910_NguyenThanhNganHue.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string CartKey = "MovieCart";

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        private List<CartItem> GetCart()
        {
            var json = HttpContext.Session.GetString(CartKey);

            return string.IsNullOrEmpty(json)
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(json)
                    ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString(
                CartKey, JsonSerializer.Serialize(cart));
        }

        public IActionResult Index()
        {
            return View(GetCart());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int id)
        {
            var movie = await _context.Movies
                .FirstOrDefaultAsync(m => m.ID == id);

            if (movie == null) return NotFound();

            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.MovieID == id);

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    MovieID = movie.ID,
                    Title = movie.Title ?? "",
                    PicturePath = movie.PicturePath ?? "",
                    Price = movie.Price,
                    Quantity = 1
                });
            }
            else
            {
                item.Quantity++;
            }

            SaveCart(cart);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Increase(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.MovieID == id);
            if (item != null) item.Quantity++;

            SaveCart(cart);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Decrease(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.MovieID == id);

            if (item != null)
            {
                item.Quantity--;
                if (item.Quantity <= 0) cart.Remove(item);
            }

            SaveCart(cart);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id)
        {
            var cart = GetCart();
            cart.RemoveAll(x => x.MovieID == id);

            SaveCart(cart);
            return RedirectToAction(nameof(Index));
        }

[HttpGet]
public IActionResult Checkout()
{
    if (!GetCart().Any())
        return RedirectToAction(nameof(Index));

    return View(new ShippingDetail());
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Checkout(ShippingDetail detail)
{
    var cart = GetCart();

    if (!cart.Any())
    {
        ModelState.AddModelError(
            "", "Giỏ hàng đang trống.");
    }

    if (detail.DeliveryDate.Date < DateTime.Today)
    {
        ModelState.AddModelError(
            nameof(detail.DeliveryDate),
            "Ngày giao hàng không được trong quá khứ.");
    }

    if (!ModelState.IsValid)
        return View(detail);

    var order = new HoaDon
    {
        NgayLap = DateTime.Now,
        TongTien = cart.Sum(x => x.Total)
    };

    foreach (var item in cart)
    {
        order.ChiTietHoaDons.Add(new ChiTietHoaDon
        {
            MaMovie = item.MovieID,
            SoLuong = item.Quantity
        });
    }

    _context.HoaDons.Add(order);
    _context.ShippingDetails.Add(detail);

    await _context.SaveChangesAsync();

    HttpContext.Session.Remove(CartKey);

    return RedirectToAction(
        nameof(CheckoutCompleted),
        new { id = order.MaHoaDon });
}

[HttpGet]
public IActionResult CheckoutCompleted(int id)
{
    ViewBag.OrderId = id;
    return View();
}

    }

}
