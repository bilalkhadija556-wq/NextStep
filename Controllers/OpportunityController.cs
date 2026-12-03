using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextStepMVC.Models;
using NextStepMVC.Repositories.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.AspNetCore.SignalR;
using NextStepMVC.Hubs;

namespace NextStepMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class OpportunityController : Controller
    {
        private readonly IOpportunityRepository _repository;
        private readonly IMemoryCache _cache;
        private readonly IHubContext<NotificationHub> _hubContext;

        public OpportunityController(IOpportunityRepository repository,IMemoryCache cache,IHubContext<NotificationHub> hubContext)
        {
            _repository = repository;
            _cache = cache;
            _hubContext = hubContext;
        }

        // Display all opportunities
        public IActionResult Index()
        {
            var opportunities = _repository.GetAll();

            return View(opportunities);
        }

        // Open the Add Opportunity form
        public IActionResult Create(string type)
        {
            Opportunity opportunity = new Opportunity();

            opportunity.Type = type;

            return View(opportunity);
        }
        // Save the new opportunity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Opportunity opportunity)
        {
            if (ModelState.IsValid)
            {
                _repository.Add(opportunity);

                _cache.Set("OpportunityCacheVersion", Guid.NewGuid().ToString());

                string message = "A new " + opportunity.Type +
                                 " opportunity has been added: " +
                                 opportunity.Title;

                await _hubContext.Clients.All.SendAsync(
                    "ReceiveNotification", message);

                return RedirectToAction("Index");
            }

            return View(opportunity);
        }

        // Open the Edit Opportunity form
        public IActionResult Edit(int id)
        {
            var opportunity = _repository.GetById(id);

            if (opportunity == null)
            {
                return NotFound();
            }

            return View(opportunity);
        }

        // Save the updated opportunity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Opportunity opportunity)
        {
            if (ModelState.IsValid)
            {
                _repository.Update(opportunity);
                _cache.Set("OpportunityCacheVersion", Guid.NewGuid().ToString());

                return Json(new
                {
                    success = true,
                    message = "Opportunity updated successfully."
                });
            }

            return BadRequest(ModelState);
        }

        // Delete an opportunity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var opportunity = _repository.GetById(id);

            if (opportunity == null)
                return NotFound();

            _repository.Delete(id);

            _cache.Set("OpportunityCacheVersion", Guid.NewGuid().ToString());

            var opportunities = _repository.GetAll();

            return PartialView("~/Views/Admin/_OpportunityRows.cshtml", opportunities);
        }
    }
}
