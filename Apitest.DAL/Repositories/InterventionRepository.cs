using System;
using System.Collections.Generic;
using System.Linq;
using Apitest.DAL.Interfaces;
using Apitest.DAL.Models;

namespace Apitest.DAL.Repositories
{
    public class InterventionRepository : IInterventionRepository
    {
        private static readonly List<Intervention> FakeData = new List<Intervention>
        {
            new Intervention
            {
                InstId = "INST.001/A",
                InterventionId = "INT(001)",
                Description = "Intervention avec points et slashes"
            },
            new Intervention
            {
                InstId = @"INST:002\B",
                InterventionId = "INT;002,X",
                Description = "Intervention avec deux-points et backslash"
            },
            new Intervention
            {
                InstId = "INST(003);C",
                InterventionId = "INT/003.Y",
                Description = "Intervention avec parentheses et point-virgule"
            },
            new Intervention
            {
                InstId = "INST,004:D",
                InterventionId = @"INT\004(Z)",
                Description = "Intervention avec virgule et backslash"
            },
            new Intervention
            {
                InstId = "SIMPLE-005",
                InterventionId = "INT-005",
                Description = "Intervention simple sans caracteres speciaux"
            }
        };

        public Intervention FindByInstId(string instId)
        {
            return FakeData.FirstOrDefault(
                i => string.Equals(i.InstId, instId, StringComparison.OrdinalIgnoreCase));
        }

        public Intervention FindByInstAndIntervention(string instId, string interventionId)
        {
            return FakeData.FirstOrDefault(
                i => string.Equals(i.InstId, instId, StringComparison.OrdinalIgnoreCase)
                  && string.Equals(i.InterventionId, interventionId, StringComparison.OrdinalIgnoreCase));
        }
    }
}
