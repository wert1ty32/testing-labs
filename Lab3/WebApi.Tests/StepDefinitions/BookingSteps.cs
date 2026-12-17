using System.Text.Json.Nodes;
using NUnit.Framework;
using RestSharp;
using TechTalk.SpecFlow;

namespace WebApi.Tests.StepDefinitions;

[Binding]
public sealed class BookingSteps
{
    private readonly RestClient client = new(new RestClientOptions(
        "https://restful-booker.herokuapp.com")
    {
        Timeout = TimeSpan.FromSeconds(30)
    });
    private RestResponse response = null!;
    private string token = "";
    private int bookingId;
    private readonly object initial;
    private readonly object updated;

    public BookingSteps()
    {
        var name = "Lab3-" + Guid.NewGuid().ToString("N")[..10];
        initial = new
        {
            firstname = name,
            lastname = "Test",
            totalprice = 150,
            depositpaid = true,
            bookingdates = new
            {
                checkin = "2027-01-10", checkout = "2027-01-15"
            },
            additionalneeds = "Breakfast"
        };
        updated = new
        {
            firstname = name,
            lastname = "Lab3",
            totalprice = 220,
            depositpaid = false,
            bookingdates = new
            {
                checkin = "2027-01-12", checkout = "2027-01-18"
            },
            additionalneeds = "Dinner"
        };
    }

    private string BookingPath => $"booking/{bookingId}";

    private RestResponse Send(string path, Method method,
        object? body = null, bool authorize = false)
    {
        var request = new RestRequest(path, method);
        request.AddHeader("Accept", "application/json");
        if (body != null)
            request.AddJsonBody(body);
        if (authorize)
            request.AddHeader("Cookie", $"token={token}");

        var result = client.Execute(request);
        TestContext.Progress.WriteLine(
            $"{method} /{path}: {(int)result.StatusCode}");
        Assert.That((int)result.StatusCode, Is.InRange(100, 599),
            result.ErrorMessage);
        return result;
    }

    private static JsonNode Json(RestResponse r) =>
        JsonNode.Parse(r.Content ?? "")!;

    private static JsonNode Expected(object data) =>
        System.Text.Json.JsonSerializer.SerializeToNode(data)!;

    private static void Match(JsonNode actual, object data)
    {
        Assert.That(JsonNode.DeepEquals(actual, Expected(data)), Is.True,
            $"Expected: {Expected(data)}; actual: {actual}");
    }

    [Given("I have a valid Booker token")]
    public void Authorize()
    {
        // Credentials are public demo values from the API documentation.
        response = Send("auth", Method.Post,
            new { username = "admin", password = "password123" });
        BookerStatus(200);
        token = Json(response)["token"]?.GetValue<string>() ?? "";
        Assert.That(token, Is.Not.Empty);
    }

    [When("I create a booking")]
    public void Create()
    {
        response = Send("booking", Method.Post, initial);
        BookerStatus(200);
        bookingId = Json(response)["bookingid"]!.GetValue<int>();
        Assert.That(bookingId, Is.Positive);
    }

    [Given("I have created a booking")]
    public void GivenCreated()
    {
        Create();
        CreatedData();
    }

    [Then("the created booking has the submitted data")]
    public void CreatedData() => Match(Json(response)["booking"]!, initial);

    [When("I read the booking")]
    public void Read() => response = Send(BookingPath, Method.Get);

    [When("I update the booking with valid authorization")]
    public void Update() =>
        response = Send(BookingPath, Method.Put, updated, true);

    [When("I update the booking without authorization")]
    public void UpdateWithoutToken() =>
        response = Send(BookingPath, Method.Put, updated);

    [When("I delete the booking")]
    public void Delete() => response = Send(BookingPath, Method.Delete,
        authorize: true);

    [Then(@"the Booker status is (\d+)")]
    public void BookerStatus(int code) =>
        Assert.That((int)response.StatusCode, Is.EqualTo(code),
            response.Content);

    [Then("the returned booking equals the submitted data")]
    public void InitialData() => Match(Json(response), initial);

    [Then("the returned booking equals the updated data")]
    public void UpdatedData() => Match(Json(response), updated);

    [AfterScenario("booker")]
    public void CleanUp()
    {
        // Delete only the booking created by this scenario.
        try
        {
            if (bookingId > 0 && token.Length > 0)
            {
                var check = Send(BookingPath, Method.Get);
                if ((int)check.StatusCode == 200 &&
                    Json(check)["firstname"]?.GetValue<string>() ==
                    Expected(initial)["firstname"]?.GetValue<string>())
                {
                    var deleted = Send(BookingPath, Method.Delete,
                        authorize: true);
                    Assert.That((int)deleted.StatusCode,
                        Is.AnyOf(201, 404));
                }
            }
        }
        finally
        {
            client.Dispose();
        }
    }
}



