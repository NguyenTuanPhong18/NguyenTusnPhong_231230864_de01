using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Ntp_231230864_de01.Models;

namespace Ntp_231230864_de01.Controllers
{
    public class NtpComputersController : Controller
    {
        private readonly NguyenTuanPhong_231230864_De01Context _context;
        public NtpComputersController(NguyenTuanPhong_231230864_De01Context context)
        {
            _context = context;
        }

        // GET: NtpComputers
        public async Task<IActionResult> Index()
        {
            return View(await _context.NtpComputers.ToListAsync());
        }

        // GET: NtpComputers/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ntpComputer = await _context.NtpComputers
                .FirstOrDefaultAsync(m => m.NtpComId == id);
            if (ntpComputer == null)
            {
                return NotFound();
            }

            return View(ntpComputer);
        }

        // GET: NtpComputers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: NtpComputers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NtpComId,NtpComName,NtpComPrice,NtpComImage,NtpComStatus")] NtpComputer ntpComputer)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ntpComputer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(ntpComputer);
        }

        // GET: NtpComputers/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ntpComputer = await _context.NtpComputers.FindAsync(id);
            if (ntpComputer == null)
            {
                return NotFound();
            }
            return View(ntpComputer);
        }

        // POST: NtpComputers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("NtpComId,NtpComName,NtpComPrice,NtpComImage,NtpComStatus")] NtpComputer ntpComputer)
        {
            if (id != ntpComputer.NtpComId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ntpComputer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NtpComputerExists(ntpComputer.NtpComId))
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
            return View(ntpComputer);
        }

        // GET: NtpComputers/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ntpComputer = await _context.NtpComputers
                .FirstOrDefaultAsync(m => m.NtpComId == id);
            if (ntpComputer == null)
            {
                return NotFound();
            }

            return View(ntpComputer);
        }

        // POST: NtpComputers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var ntpComputer = await _context.NtpComputers.FindAsync(id);
            if (ntpComputer != null)
            {
                _context.NtpComputers.Remove(ntpComputer);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NtpComputerExists(string id)
        {
            return _context.NtpComputers.Any(e => e.NtpComId == id);
        }
    }
}
