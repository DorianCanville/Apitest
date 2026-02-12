using Apitest.BLL.Services;
using Apitest.DAL.Interfaces;
using Apitest.DAL.Models;
using Moq;
using NUnit.Framework;

namespace Apitest.Tests.BLL
{
    [TestFixture]
    public class InterventionServiceTests
    {
        private Mock<IInterventionRepository> _mockRepository;
        private InterventionService _service;

        [SetUp]
        public void SetUp()
        {
            _mockRepository = new Mock<IInterventionRepository>();
            _service = new InterventionService(_mockRepository.Object);
        }

        [Test]
        public void GetByInstId_DelegatesToRepository()
        {
            var expected = new Intervention
            {
                InstId = "INST.001/A",
                InterventionId = "INT(001)",
                Description = "Test"
            };
            _mockRepository
                .Setup(r => r.FindByInstId("INST.001/A"))
                .Returns(expected);

            var result = _service.GetByInstId("INST.001/A");

            Assert.AreEqual(expected, result);
            _mockRepository.Verify(r => r.FindByInstId("INST.001/A"), Times.Once);
        }

        [Test]
        public void GetByInstId_NotFound_ReturnsNull()
        {
            _mockRepository
                .Setup(r => r.FindByInstId("INEXISTANT"))
                .Returns((Intervention)null);

            var result = _service.GetByInstId("INEXISTANT");

            Assert.IsNull(result);
        }

        [Test]
        public void GetByInstAndIntervention_DelegatesToRepository()
        {
            var expected = new Intervention
            {
                InstId = @"INST:002\B",
                InterventionId = "INT;002,X",
                Description = "Test"
            };
            _mockRepository
                .Setup(r => r.FindByInstAndIntervention(@"INST:002\B", "INT;002,X"))
                .Returns(expected);

            var result = _service.GetByInstAndIntervention(@"INST:002\B", "INT;002,X");

            Assert.AreEqual(expected, result);
            _mockRepository.Verify(
                r => r.FindByInstAndIntervention(@"INST:002\B", "INT;002,X"),
                Times.Once);
        }

        [Test]
        public void GetByInstAndIntervention_NotFound_ReturnsNull()
        {
            _mockRepository
                .Setup(r => r.FindByInstAndIntervention("X", "Y"))
                .Returns((Intervention)null);

            var result = _service.GetByInstAndIntervention("X", "Y");

            Assert.IsNull(result);
        }
    }
}
