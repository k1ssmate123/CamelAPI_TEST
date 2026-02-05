using CamelAPI.Data;
using CamelAPI.Endpoint;
using CamelAPI.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace CamelAPI.Test
{
    public class CamelApiFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
            
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<CamelDbContext>));
                if (descriptor != null) services.Remove(descriptor);

              
                services.AddDbContext<CamelDbContext>(options =>
                {
                    options.UseInMemoryDatabase("TestCamelDb");
                });
            });
        }
    }



    public class CamelTests : IClassFixture<CamelApiFactory>
    {
        private readonly HttpClient _client;

        public CamelTests(CamelApiFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetCamels_ReturnsSuccessAndEmptyList()
        {
            
            var response = await _client.GetAsync("/camels");

        
            response.EnsureSuccessStatusCode();
            var camels = await response.Content.ReadFromJsonAsync<List<Camel>>();
            Assert.NotNull(camels);
        }

        [Theory]
        [InlineData(1, true)]  // 1 or 2 humps should be valid
        [InlineData(2, true)]  
        [InlineData(3, false)] 
        public async Task CreateCamel_Validation_Works(int humpCount, bool shouldSucceed)
        {
           
            var newCamel = new Camel { Name = "Test Camel", HumpCount = humpCount };

     
            var response = await _client.PostAsJsonAsync("/camels", newCamel);

           
            if (shouldSucceed)
            {
                Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            }
            else
            {
                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            }
        }

        [Fact]
        public async Task GetCamelById_ReturnsNotFound_WhenCamelDoesNotExist()
        {
           
            var response = await _client.GetAsync("/camels/999"); //999 id doesnt exist


            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task UpdateCamel_ReturnsNoContent_WhenSuccessful()
        {
           
            var initialCamel = new { Name = "Original Camel", HumpCount = 1 };
            var postResponse = await _client.PostAsJsonAsync("/camels", initialCamel);
            var createdCamel = await postResponse.Content.ReadFromJsonAsync<Camel>();

          
            var updatedCamel = new Camel
            {
                Id = createdCamel.Id,
                Name = "New Name",
                HumpCount = 2,
                LastFed = DateTime.Now
            };
            var putResponse = await _client.PutAsJsonAsync($"/camels/{createdCamel.Id}", updatedCamel);

          
            Assert.Equal(HttpStatusCode.NoContent, putResponse.StatusCode);

            var getResponse = await _client.GetAsync($"/camels/{createdCamel.Id}");
            var finalCamel = await getResponse.Content.ReadFromJsonAsync<Camel>();
            Assert.Equal("New Name", finalCamel.Name);
            Assert.Equal(2, finalCamel.HumpCount);
        }

        [Fact]
        public async Task DeleteCamel_ReturnsNoContent_AndRemovesFromDb()
        {
        
            var camelToDelete = new { Name = "Camel To Delete", HumpCount = 1 };
            var postResponse = await _client.PostAsJsonAsync("/camels", camelToDelete);
            var createdCamel = await postResponse.Content.ReadFromJsonAsync<Camel>();

         
            var deleteResponse = await _client.DeleteAsync($"/camels/{createdCamel.Id}");

        
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

           
            var getResponse = await _client.GetAsync($"/camels/{createdCamel.Id}");
            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        }
    }
}