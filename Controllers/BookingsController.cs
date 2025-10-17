using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AirliineManagementSystem.Data;
using AirliineManagementSystem.Models;

namespace AirliineManagementSystem.Controllers
{
    public class BookingsController : Controller
    {
        private readonly AppDbContext _context;

        public BookingsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Bookings
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Bookings.Include(b => b.Flight).Include(b => b.Passenger);
            return View(await appDbContext.ToListAsync());
        }

        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .Include(b => b.Flight)
                .Include(b => b.Passenger)
                .FirstOrDefaultAsync(m => m.BookingId == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // GET: Bookings/Create
        public IActionResult Create()
        {
            ViewData["FlightId"] = new SelectList(_context.Flights, "FlightId", "FlightNumber");
            ViewData["PassengerId"] = new SelectList(_context.Passengers, "PassengerId", "Name");
            return View();
        }

        // POST: Bookings/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookingId,BookingDate,FlightId,PassengerId,SeatNumber,TotalFare")] Booking booking)
        {
            if (ModelState.IsValid)
            {
                var flight = await _context.Flights.FindAsync(booking.FlightId);
                

                if (flight == null)
                {
                    ModelState.AddModelError("", "Selected fligth not founded.");
                }
                
                int bookedSeats = _context.Bookings.Count(b => b.FlightId == booking.FlightId);

                if (bookedSeats >= flight.TotalSeats)
                {
                    ModelState.AddModelError("", "No seats available for this flight.");
                    ViewData["FlightId"] = new SelectList(_context.Flights, "FlightId", "FlightNumber", booking.FlightId);
                    ViewData["PassengerId"] = new SelectList(_context.Passengers, "PassengerId", "Name", booking.PassengerId);
                    return View(booking);
                }

                // Calculate total fare
                booking.TotalFare = flight.TicketPrice;
                booking.BookingDate = DateTime.Now;

                await _context.AddAsync(booking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            //if (!ModelState.IsValid)
            //{
            //    var errors = ModelState.Values
            //                  .SelectMany(v => v.Errors)
            //                  .Select(e => e.ErrorMessage)
            //                  .ToList();

            //    Console.WriteLine(string.Join(", ", errors));
            //}
            ViewData["FlightId"] = new SelectList(_context.Flights, "FlightId", "FlightNumber", booking.FlightId);
            ViewData["PassengerId"] = new SelectList(_context.Passengers, "PassengerId", "Name", booking.PassengerId);

            return View(booking);
        }

        // GET: Bookings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }
            ViewData["FlightId"] = new SelectList(_context.Flights, "FlightId", "FlightNumber", booking.FlightId);
            ViewData["PassengerId"] = new SelectList(_context.Passengers, "PassengerId", "Name", booking.PassengerId);
            return View(booking);
        }

        // POST: Bookings/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookingId,BookingDate,FlightId,PassengerId,SeatNumber,TotalFare")] Booking booking)
        {
            if (id != booking.BookingId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(booking);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookingExists(booking.BookingId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["FlightId"] = new SelectList(_context.Flights, "FlightId", "FlightNumber", booking.FlightId);
            ViewData["PassengerId"] = new SelectList(_context.Passengers, "PassengerId", "Name", booking.PassengerId);
            return View(booking);
        }

        // GET: Bookings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .Include(b => b.Flight)
                .Include(b => b.Passenger)
                .FirstOrDefaultAsync(m => m.BookingId == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookingExists(int id)
        {
            return _context.Bookings.Any(e => e.BookingId == id);
        }
    }
}
