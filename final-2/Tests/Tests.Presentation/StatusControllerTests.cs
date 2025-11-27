using Microsoft.AspNetCore.Mvc;
using Presentation.Controllers;

namespace Tests.Presentation
{
    [TestFixture]
    public class StatusControllerTests
    {
        private StatusController _controller;

        [OneTimeSetUp]
        public void BeforeEach()
        {
            _controller = new StatusController();
        }


        [Test]
        public void Test()
        {

            var result = _controller.GetStatus();

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.InstanceOf<OkResult>());
                Assert.That(((OkResult)result).StatusCode, Is.EqualTo(200));
            });

        }

    }
}
