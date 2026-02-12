using Apitest.DAL.Repositories;
using NUnit.Framework;

namespace Apitest.Tests.DAL
{
    [TestFixture]
    public class InterventionRepositoryTests
    {
        private InterventionRepository _repository;

        [SetUp]
        public void SetUp()
        {
            _repository = new InterventionRepository();
        }

        [Test]
        public void FindByInstId_WithDotAndSlash_ReturnsIntervention()
        {
            var result = _repository.FindByInstId("INST.001/A");

            Assert.IsNotNull(result);
            Assert.AreEqual("INST.001/A", result.InstId);
            Assert.AreEqual("INT(001)", result.InterventionId);
        }

        [Test]
        public void FindByInstId_WithColonAndBackslash_ReturnsIntervention()
        {
            var result = _repository.FindByInstId(@"INST:002\B");

            Assert.IsNotNull(result);
            Assert.AreEqual(@"INST:002\B", result.InstId);
        }

        [Test]
        public void FindByInstId_WithParenthesesAndSemicolon_ReturnsIntervention()
        {
            var result = _repository.FindByInstId("INST(003);C");

            Assert.IsNotNull(result);
            Assert.AreEqual("INST(003);C", result.InstId);
        }

        [Test]
        public void FindByInstId_WithComma_ReturnsIntervention()
        {
            var result = _repository.FindByInstId("INST,004:D");

            Assert.IsNotNull(result);
            Assert.AreEqual("INST,004:D", result.InstId);
        }

        [Test]
        public void FindByInstId_CaseInsensitive_ReturnsIntervention()
        {
            var result = _repository.FindByInstId("inst.001/a");

            Assert.IsNotNull(result);
            Assert.AreEqual("INST.001/A", result.InstId);
        }

        [Test]
        public void FindByInstId_NotFound_ReturnsNull()
        {
            var result = _repository.FindByInstId("INEXISTANT");

            Assert.IsNull(result);
        }

        [Test]
        public void FindByInstAndIntervention_MatchingPair_ReturnsIntervention()
        {
            var result = _repository.FindByInstAndIntervention("INST.001/A", "INT(001)");

            Assert.IsNotNull(result);
            Assert.AreEqual("INST.001/A", result.InstId);
            Assert.AreEqual("INT(001)", result.InterventionId);
        }

        [Test]
        public void FindByInstAndIntervention_WithSpecialChars_ReturnsIntervention()
        {
            var result = _repository.FindByInstAndIntervention(@"INST:002\B", "INT;002,X");

            Assert.IsNotNull(result);
            Assert.AreEqual(@"INST:002\B", result.InstId);
            Assert.AreEqual("INT;002,X", result.InterventionId);
        }

        [Test]
        public void FindByInstAndIntervention_WrongInterventionId_ReturnsNull()
        {
            var result = _repository.FindByInstAndIntervention("INST.001/A", "WRONG");

            Assert.IsNull(result);
        }

        [Test]
        public void FindByInstAndIntervention_WrongInstId_ReturnsNull()
        {
            var result = _repository.FindByInstAndIntervention("WRONG", "INT(001)");

            Assert.IsNull(result);
        }

        [Test]
        public void FindByInstAndIntervention_BothWrong_ReturnsNull()
        {
            var result = _repository.FindByInstAndIntervention("WRONG", "ALSO_WRONG");

            Assert.IsNull(result);
        }
    }
}
