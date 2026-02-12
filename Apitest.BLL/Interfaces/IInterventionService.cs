using Apitest.DAL.Models;

namespace Apitest.BLL.Interfaces
{
    public interface IInterventionService
    {
        Intervention GetByInstId(string instId);
        Intervention GetByInstAndIntervention(string instId, string interventionId);
    }
}
