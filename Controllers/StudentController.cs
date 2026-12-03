using Microsoft.AspNetCore.Mvc;
using NextStepMVC.Models;
using NextStepMVC.Repositories.Interfaces;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;

namespace NextStepMVC.Controllers
{
    public class StudentController : Controller
    {
        private readonly IOpportunityRepository _repository;
        private readonly IMemoryCache _cache;

        public StudentController(IOpportunityRepository repository,IMemoryCache cache)
        {
            _repository = repository;
            _cache = cache;
        }
        public IActionResult Index(string search)
        {
            string version = _cache.Get<string>("OpportunityCacheVersion") ?? "0";

            string cacheKey = "StudentOpportunities_" + version + "_" + (search ?? "");

            if (!_cache.TryGetValue(cacheKey, out List<Opportunity> opportunities))
            {
                opportunities = _repository.Search(search);

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(5));

                _cache.Set(cacheKey, opportunities, cacheOptions);
            }

            return View(opportunities);
        }

        [HttpGet]
        public IActionResult Search(string search)
        {
            string version = _cache.Get<string>("OpportunityCacheVersion") ?? "0";

            string cacheKey = "StudentOpportunities_" + version + "_" + (search ?? "");

            if (!_cache.TryGetValue(cacheKey, out List<Opportunity> opportunities))
            {
                opportunities = _repository.Search(search);

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(5));

                _cache.Set(cacheKey, opportunities, cacheOptions);
            }

            return PartialView("_OpportunityResults", opportunities);
        }


        public IActionResult Details(int id)
        {
            var opportunity = _repository.GetById(id);

            if (opportunity == null)
            {
                return NotFound();
            }

            // Serialization: Convert opportunity object into JSON
            string json = JsonSerializer.Serialize(opportunity);

            // Store JSON in Session
            HttpContext.Session.SetString("RecentlyViewed", json);

            return View(opportunity);
        }

        public IActionResult RecentlyViewed()
        {
            // Retrieve JSON string from Session
            string json = HttpContext.Session.GetString("RecentlyViewed");

            if (string.IsNullOrEmpty(json))
            {
                return Content("You have not viewed any opportunities yet.");
            }

            // Deserialization
            var opportunity = JsonSerializer.Deserialize<Opportunity>(json);

            return View(opportunity);
        }

    }
}
