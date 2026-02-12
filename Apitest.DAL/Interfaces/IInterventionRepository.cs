using Apitest.DAL.Models;

namespace Apitest.DAL.Interfaces
{
    public interface IInterventionRepository
    {
        Intervention FindByInstId(string instId);
        Intervention FindByInstAndIntervention(string instId, string interventionId);
    }
}
