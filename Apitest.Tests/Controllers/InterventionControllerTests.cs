using System.Net;
using System.Web.Http;
using System.Web.Http.Results;
using Apitest.Api.Controllers;
using Apitest.BLL.Interfaces;
using Apitest.DAL.Models;
using Moq;
using NUnit.Framework;

namespace Apitest.Tests.Controllers
{
    [TestFixture]
    public class InterventionControllerTests
    {
        private Mock<IInterventionService> _mockService;
        private InterventionController _controller;

        [SetUp]
        public void SetUp()
        {
            _mockService = new Mock<IInterventionService>();
            _controller = new InterventionController(_mockService.Object);
        }

        [TearDown]
        public void TearDown()
        {
            _controller.Dispose();
        }

        // --- GetByInstId ---

        [Test]
        public void GetByInstId_Found_ReturnsOkWithIntervention()
        {
            var expected = new Intervention
            {
                InstId = "INST.001/A",
                InterventionId = "INT(001)",
                Description = "Test"
            };
            _mockService
                .Setup(s => s.GetByInstId("INST.001/A"))
                .Returns(expected);

            var actionResult = _controller.GetByInstId("INST.001/A");

            var okResult = actionResult as OkNegotiatedContentResult<Intervention>;
            Assert.IsNotNull(okResult);
            Assert.AreEqual("INST.001/A", okResult.Content.InstId);
        }

        [Test]
        public void GetByInstId_NotFound_ReturnsNotFound()
        {
            _mockService
                .Setup(s => s.GetByInstId("INEXISTANT"))
                .Returns((Intervention)null);

            var actionResult = _controller.GetByInstId("INEXISTANT");

            Assert.IsInstanceOf<NotFoundResult>(actionResult);
        }

        [Test]
        public void GetByInstId_EmptyString_ReturnsBadRequest()
        {
            var actionResult = _controller.GetByInstId("");

            Assert.IsInstanceOf<BadRequestErrorMessageResult>(actionResult);
        }

        [Test]
        public void GetByInstId_Null_ReturnsBadRequest()
        {
            var actionResult = _controller.GetByInstId(null);

            Assert.IsInstanceOf<BadRequestErrorMessageResult>(actionResult);
        }

        [Test]
        public void GetByInstId_SpecialChars_DotSlash_CallsServiceCorrectly()
        {
            _mockService
                .Setup(s => s.GetByInstId("INST.001/A"))
                .Returns(new Intervention { InstId = "INST.001/A" });

            _controller.GetByInstId("INST.001/A");

            _mockService.Verify(s => s.GetByInstId("INST.001/A"), Times.Once);
        }

        [Test]
        public void GetByInstId_SpecialChars_ColonBackslash_CallsServiceCorrectly()
        {
            _mockService
                .Setup(s => s.GetByInstId(@"INST:002\B"))
                .Returns(new Intervention { InstId = @"INST:002\B" });

            _controller.GetByInstId(@"INST:002\B");

            _mockService.Verify(s => s.GetByInstId(@"INST:002\B"), Times.Once);
        }

        [Test]
        public void GetByInstId_SpecialChars_ParenthesesSemicolon_CallsServiceCorrectly()
        {
            _mockService
                .Setup(s => s.GetByInstId("INST(003);C"))
                .Returns(new Intervention { InstId = "INST(003);C" });

            _controller.GetByInstId("INST(003);C");

            _mockService.Verify(s => s.GetByInstId("INST(003);C"), Times.Once);
        }

        // --- GetByInstAndIntervention ---

        [Test]
        public void GetByInstAndIntervention_Found_ReturnsOkWithIntervention()
        {
            var expected = new Intervention
            {
                InstId = "INST.001/A",
                InterventionId = "INT(001)",
                Description = "Test"
            };
            _mockService
                .Setup(s => s.GetByInstAndIntervention("INST.001/A", "INT(001)"))
                .Returns(expected);

            var actionResult = _controller.GetByInstAndIntervention("INST.001/A", "INT(001)");

            var okResult = actionResult as OkNegotiatedContentResult<Intervention>;
            Assert.IsNotNull(okResult);
            Assert.AreEqual("INST.001/A", okResult.Content.InstId);
            Assert.AreEqual("INT(001)", okResult.Content.InterventionId);
        }

        [Test]
        public void GetByInstAndIntervention_NotFound_ReturnsNotFound()
        {
            _mockService
                .Setup(s => s.GetByInstAndIntervention("X", "Y"))
                .Returns((Intervention)null);

            var actionResult = _controller.GetByInstAndIntervention("X", "Y");

            Assert.IsInstanceOf<NotFoundResult>(actionResult);
        }

        [Test]
        public void GetByInstAndIntervention_EmptyInstId_ReturnsBadRequest()
        {
            var actionResult = _controller.GetByInstAndIntervention("", "INT(001)");

            Assert.IsInstanceOf<BadRequestErrorMessageResult>(actionResult);
        }

        [Test]
        public void GetByInstAndIntervention_EmptyInterventionId_ReturnsBadRequest()
        {
            var actionResult = _controller.GetByInstAndIntervention("INST.001/A", "");

            Assert.IsInstanceOf<BadRequestErrorMessageResult>(actionResult);
        }

        [Test]
        public void GetByInstAndIntervention_SpecialChars_CallsServiceCorrectly()
        {
            _mockService
                .Setup(s => s.GetByInstAndIntervention(@"INST:002\B", "INT;002,X"))
                .Returns(new Intervention { InstId = @"INST:002\B", InterventionId = "INT;002,X" });

            _controller.GetByInstAndIntervention(@"INST:002\B", "INT;002,X");

            _mockService.Verify(
                s => s.GetByInstAndIntervention(@"INST:002\B", "INT;002,X"),
                Times.Once);
        }
    }
}
