using NextStepMVC.Models;
using System.Collections.Generic;

namespace NextStepMVC.Repositories.Interfaces
{
    public interface IOpportunityRepository : IRepository<Opportunity>
    {
        List<Opportunity> Search(string search);
    }
}
