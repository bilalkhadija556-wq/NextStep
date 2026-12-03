
using Microsoft.AspNetCore.Mvc;
using NextStepMVC.Repositories.Interfaces;

namespace NextStepMVC.ViewComponents
{
    public class OpportunityStatsViewComponent : ViewComponent
    {
        private readonly IOpportunityRepository _repository;

        public OpportunityStatsViewComponent(
            IOpportunityRepository repository)
        {
            _repository = repository;
        }

        public IViewComponentResult Invoke()
        {
            var opportunities = _repository.GetAll();

            int total = opportunities.Count();
            int internships = opportunities.Count(o => o.Type == "Internship");
            int scholarships = opportunities.Count(o => o.Type == "Scholarship");

            var statistics = new
            {
                Total = total,
                Internships = internships,
                Scholarships = scholarships
            };

            return View(statistics);
        }
    }
}
