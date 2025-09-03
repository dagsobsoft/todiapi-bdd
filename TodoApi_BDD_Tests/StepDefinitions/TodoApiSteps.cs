using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Reqnroll;
using TodoApi_BDD_Tests.Infrastructure;
using TodoApi_BDD.Dtos;
using TodoApi_BDD.Repositories;
using Xunit;

namespace TodoApi_BDD_Tests.StepDefinitions;

[Binding]
public class TodoApiSteps
{
    private readonly ScenarioContext _scenarioContext;
    private CustomWebApplicationFactory<Program> _apiFactory;
    private readonly TodoDbContext _dbContext;

    public TodoApiSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
        var dbOptions = new DbContextOptionsBuilder().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

        _dbContext = new TodoDbContext(dbOptions);
        _dbContext.Database.EnsureCreated();
        
        var dbContextFactory = new Mock<IDbContextFactory<TodoDbContext>>();
        dbContextFactory.Setup(x => x.CreateDbContext()).Returns(_dbContext);

        _apiFactory =
            new CustomWebApplicationFactory<Program>(new TodoRepository(dbContextFactory.Object),
                dbContextFactory.Object);
    }

    [Given("the following todo items exists in the database")]
    public void GivenTheFollowingTodoItemsExistsInTheDatabase(Table table)
    {
        var todoItems = table.CreateSet<TodoItem>();
        _dbContext.TodoItems.AddRange(todoItems);
        _dbContext.SaveChanges();
    }

    [When("I call GET endpoint (.*)")]
    public async Task WhenICallGetEndpoint(string endpoint)
    {
        var client = _apiFactory.CreateClient();
        var response = await client.GetAsync(endpoint);
        _scenarioContext.Add("response", response);
    }

    [Then("the returned response status code is {int}")]
    public void ThenTheReturnedResponseStatusCodeIs(int statusCode)
    {
        var actualResponse = _scenarioContext.Get<HttpResponseMessage>("response");
        var actualResponseCode = (int)actualResponse.StatusCode;

        actualResponseCode.Should().Be(statusCode);
    }

    [Then("the returned response is")]
    public async Task ThenTheReturnedResponseIs(string json)
    {
        var expected =
            JsonSerializer.Deserialize<IEnumerable<TodoItem>>(json,
                new JsonSerializerOptions(JsonSerializerDefaults.Web));
        
        var actualResponse = _scenarioContext.Get<HttpResponseMessage>("response");
        var actualResponseContent = await actualResponse.Content.ReadAsStringAsync();
        
        var actualResponseTodoItems =
            JsonSerializer.Deserialize<IEnumerable<TodoItem>>(actualResponseContent,
                new JsonSerializerOptions(JsonSerializerDefaults.Web));
        
        expected.Should().BeEquivalentTo(actualResponseTodoItems);
    }

    [When("I call POST endpoint (.*) with payload")]
    public async Task WhenICallPostEndpointTodoAddWithPayload(string endpoint, string payload)
    {
        var client = _apiFactory.CreateClient();
        var response = await client.PostAsync(endpoint, new StringContent(payload, 
            new MediaTypeHeaderValue("application/json")));
        _scenarioContext.Add("response", response);
    }

    [Then("the following todo item exists in database")]
    public void ThenTheFollowingTodoItemExistsInDatabase(Table table)
    {
        var todoItem = table.CreateInstance<TodoItem>();
        var itemInTheDatabase = _dbContext.TodoItems.FirstOrDefault(x => 
            x.Title == todoItem.Title && x.Text == todoItem.Text);

        itemInTheDatabase.Should().NotBeNull();
    }

    [When("I call PUT endpoint (.*) with payload")]
    public async Task WhenICallPutEndpointWithPayload(string endpoint, string payload)
    {
        var client = _apiFactory.CreateClient();
        var response = await client.PutAsync(endpoint, new StringContent(payload, 
            new MediaTypeHeaderValue("application/json")));
        _scenarioContext.Add("response", response);
    }
}