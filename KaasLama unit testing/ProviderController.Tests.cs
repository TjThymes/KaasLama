using KaasLamaBackend.Controllers;
using KaasLamaBackend.Data.Data_Transfer_Object;
using KaasLamaBackend.Interfaces;
using KaasLamaBackend.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace KaasLama_unit_testing
{
    internal class ProviderControllerTests
    {
        private Mock<IProviderRepo> _providerRepoMock;
        private ProviderController _controller;


        public ProviderControllerTests() {
            _providerRepoMock = new Mock<IProviderRepo>();
            _controller = new ProviderController(_providerRepoMock.Object);
        }

        [Fact]
        public async Task ProviderRequestByID_BadRequest_WhenRequestIsNull()
        {
            Guid request = null;
            var result = await _controller.GetProvider();

        }

    }
}
