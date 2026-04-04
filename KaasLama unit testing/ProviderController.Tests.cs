using Azure.Core;
using KaasLamaBackend.Controllers;
using KaasLamaBackend.Data.Data_Transfer_Object;
using KaasLamaBackend.Interfaces;
using KaasLamaBackend.Models;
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
    public class ProviderControllerTests
    {
        private Mock<IProviderRepo> _providerRepoMock;
        private ProviderController _controller;


        public ProviderControllerTests() {
            _providerRepoMock = new Mock<IProviderRepo>();
            _controller = new ProviderController(_providerRepoMock.Object);
        }


        // ProviderRequestByID

        [Fact]
        public async Task ProviderRequestByID_Ok_WhenRequestIsValid()
        {
            Guid request = new Guid();

            var fakeProviderReturn = new CareProvider()
            {
                CareProvider_ID = request,
                Name = "John Pork"       
            };

            _providerRepoMock.Setup(r => r.RequestProviderAsync(It.IsAny<Guid>())).ReturnsAsync(fakeProviderReturn);
            var result = await _controller.GetProvider(request);

            var okRequest = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<ApiResponseRegisterDto>(okRequest.Value);

            Assert.True(body.Success);
            Assert.Equal("Provider found", body.Message);
        }

        [Fact]
        public async Task ProviderRequestByID_BadRequest_WhenRequestIsNotExisting()
        {
            Guid request = new Guid();

            CareProvider fakeProviderReturn = null;
            
            _providerRepoMock.Setup(r => r.RequestProviderAsync(It.IsAny<Guid>())).ReturnsAsync(fakeProviderReturn);
            var result = await _controller.GetProvider(request);

            var okRequest = Assert.IsType<NotFoundObjectResult>(result);
            var body = Assert.IsType<ApiResponseRegisterDto>(okRequest.Value);

            Assert.False(body.Success);
            Assert.Equal("Provider not found", body.Message);
        }

        // ListProviders

        [Fact]
        public async Task ListProviderRequest_Ok_ValidRequest()
        {
            var fakeProvidersReturn = new List<CareProvider>
                {
                    new CareProvider{ CareProvider_ID = Guid.NewGuid(), Name = "John Pork" },
                    new CareProvider{ CareProvider_ID = Guid.NewGuid(), Name = "Jose Puerco"}
                };

            _providerRepoMock.Setup(r => r.GetCareProvidersAsync()).ReturnsAsync(fakeProvidersReturn);
            var result = await _controller.GetProvidersList();

            var okRequest = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<ApiResponseRegisterDto>(okRequest.Value);

            Assert.True(body.Success);
            Assert.Equal("Providers found", body.Message);
            Assert.Equal(fakeProvidersReturn, body.ListDataProviders);
        }

        [Fact]
        public async Task ListProviderRequest_NotFound_NoProviders()
        {
            var fakeProvidersReturn = new List<CareProvider>();

            _providerRepoMock.Setup(r => r.GetCareProvidersAsync()).ReturnsAsync(fakeProvidersReturn);
            var result = await _controller.GetProvidersList();

            var okRequest = Assert.IsType<NotFoundObjectResult>(result);
            var body = Assert.IsType<ApiResponseRegisterDto>(okRequest.Value);

            Assert.False(body.Success);
            Assert.Equal("Providers not found", body.Message);
        }

        // Post Provider

        [Fact]
        public async Task PostProvider_BadRequest_WhenRequestIsNull()
        {
            CareProvider request = null;

            var result = await _controller.AddProvider(request);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            dynamic body = Assert.IsType<ApiResponseRegisterDto>(badRequest.Value);

            Assert.False(body.Success);
            Assert.Equal("Request is Null", body.Message);
        }

        [Fact]
        public async Task PostProvider_Ok_WhenValidRequest()
        {
            var request = new CareProvider()
            {
                CareProvider_ID = Guid.NewGuid(),
                Name = "John Pork"
            };

            _providerRepoMock.Setup(r => r.CreateProviderAsync(It.IsAny<CareProvider>())).ReturnsAsync(request);
            var result = await _controller.AddProvider(request);

            var okRequest = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<ApiResponseRegisterDto>(okRequest.Value);

            Assert.True(body.Success);
            Assert.Equal("Provider added", body.Message);
            Assert.Equal(request, body.DataProvider);
        }

        [Fact]
        public async Task PostProvider_BadRequest_WhenInvalidRequest()
        {
            var request = new CareProvider()
            {
                Name = ""
            };

            _providerRepoMock.Setup(r => r.CreateProviderAsync(It.IsAny<CareProvider>())).ReturnsAsync(request);
            var result = await _controller.AddProvider(request);

            var okRequest = Assert.IsType<BadRequestObjectResult>(result);
            var body = Assert.IsType<ApiResponseRegisterDto>(okRequest.Value);

            Assert.False(body.Success);
            Assert.Equal("Name is empty, request invalid", body.Message);
        }

    }
}
