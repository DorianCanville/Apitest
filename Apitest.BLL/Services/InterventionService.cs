using Apitest.BLL.Interfaces;
using Apitest.DAL.Interfaces;
using Apitest.DAL.Models;

namespace Apitest.BLL.Services
{
    public class InterventionService : IInterventionService
    {
        private readonly IInterventionRepository _repository;

        public InterventionService(IInterventionRepository repository)
        {
            _repository = repository;
        }

        public Intervention GetByInstId(string instId)
        {
            return _repository.FindByInstId(instId);
        }

        public Intervention GetByInstAndIntervention(string instId, string interventionId)
        {
            return _repository.FindByInstAndIntervention(instId, interventionId);
        }
    }
}
