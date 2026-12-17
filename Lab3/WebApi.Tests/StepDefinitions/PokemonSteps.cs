using System.Text.Json.Nodes;
using NUnit.Framework;
using RestSharp;
using TechTalk.SpecFlow;

namespace WebApi.Tests.StepDefinitions;

[Binding]
public sealed class PokemonSteps
{
    private readonly RestClient client = new(new RestClientOptions(
        "https://pokeapi.co/api/v2/")
    {
        Timeout = TimeSpan.FromSeconds(30)
    });
    private RestResponse response = null!;

    private void Request(RestRequest request)
    {
        request.AddHeader("Accept", "application/json");
        response = client.Execute(request);
        TestContext.Progress.WriteLine(
            $"GET /{request.Resource}: {(int)response.StatusCode}");
        Assert.That((int)response.StatusCode,
            Is.InRange(100, 599), response.ErrorMessage);
    }

    private JsonNode Json() => JsonNode.Parse(response.Content ?? "")!;

    [When(@"I request Pokemon ""([^""]+)""")]
    public void RequestPokemon(string name) =>
        Request(new RestRequest("pokemon/{name}/", Method.Get)
            .AddUrlSegment("name", name));

    [When(@"I request the first (\d+) Pokemon")]
    public void RequestList(int limit) =>
        Request(new RestRequest("pokemon/", Method.Get)
            .AddQueryParameter("limit", limit.ToString())
            .AddQueryParameter("offset", "0"));

    [Then(@"the Pokemon status is (\d+)")]
    public void Status(int expected) =>
        Assert.That((int)response.StatusCode, Is.EqualTo(expected),
            response.Content);

    [Then(@"its id is (\d+) and name is ""([^""]+)""")]
    public void Identity(int id, string name)
    {
        var data = Json();
        Assert.That(data["id"]!.GetValue<int>(), Is.EqualTo(id));
        Assert.That(data["name"]!.GetValue<string>(), Is.EqualTo(name));
    }

    [Then(@"its types include ""([^""]+)""")]
    public void Type(string expected)
    {
        var types = Json()["types"]!.AsArray()
            .Select(x => x!["type"]!["name"]!.GetValue<string>());
        Assert.That(types, Does.Contain(expected));
    }

    [Then(@"the list contains (\d+) entries and a next-page link")]
    public void List(int count)
    {
        var data = Json();
        var results = data["results"]!.AsArray();
        Assert.That(results.Count, Is.EqualTo(count));
        Assert.That(data["count"]!.GetValue<int>(), Is.GreaterThan(count));
        Assert.That(data["next"]!.GetValue<string>(), Is.Not.Empty);
        foreach (var item in results)
        {
            Assert.That(item!["name"]!.GetValue<string>(), Is.Not.Empty);
            Assert.That(item["url"]!.GetValue<string>(), Does.StartWith("https://"));
        }
    }

    [AfterScenario("pokemon")]
    public void CleanUp() => client.Dispose();
}



