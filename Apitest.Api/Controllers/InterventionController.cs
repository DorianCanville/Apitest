using System.Net;
using System.Web.Http;
using Apitest.BLL.Interfaces;

namespace Apitest.Api.Controllers
{
    public class InterventionController : ApiController
    {
        private readonly IInterventionService _service;

        public InterventionController(IInterventionService service)
        {
            _service = service;
        }

        /// <summary>
        /// Route 1 : recherche par InstId (supporte tous les caracteres speciaux, y compris /).
        /// Le parametre catch-all {*instId} capture tout le segment apres "api/inst/".
        /// Exemple : GET api/inst/INST.001/A  -> instId = "INST.001/A"
        /// </summary>
        [HttpGet]
        [Route("api/inst/{*instId}")]
        public IHttpActionResult GetByInstId(string instId)
        {
            if (string.IsNullOrEmpty(instId))
                return BadRequest("Le parametre instId est requis.");

            var result = _service.GetByInstId(instId);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Route 2 : recherche par InstId + InterventionId.
        /// Les caracteres speciaux (. : ; , ( ) \) sont supportes directement dans l'URL.
        /// Le caractere / doit etre encode en %2F cote client.
        /// Exemple : GET api/inst/INST.001%2FA/intervention/INT(001)
        /// </summary>
        [HttpGet]
        [Route("api/inst/{instId}/intervention/{interventionId}")]
        public IHttpActionResult GetByInstAndIntervention(string instId, string interventionId)
        {
            if (string.IsNullOrEmpty(instId))
                return BadRequest("Le parametre instId est requis.");
            if (string.IsNullOrEmpty(interventionId))
                return BadRequest("Le parametre interventionId est requis.");

            var result = _service.GetByInstAndIntervention(instId, interventionId);
            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}
