using NBomber.CSharp;
using NBomber.Http.CSharp;
using System.Net.Http.Headers;

namespace SecureBankingApp.LoadTests;

public class LoadTestScenarios
{
    private const string BaseUrl = "https://localhost:7001";
    private const string BearerToken = "YOUR_TEST_TOKEN";

    public static void Main(string[] args)
    {
        Console.WriteLine("Secure Banking App - Load Testing");
        Console.WriteLine("==================================");
        Console.WriteLine("1. Transfer Funds Load Test");
        Console.WriteLine("2. Get Accounts Load Test");
        Console.WriteLine("3. Mixed Workload Test");
        Console.Write("\nSelect test (1-3): ");
        
        var choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                RunTransferLoadTest();
                break;
            case "2":
                RunGetAccountsLoadTest();
                break;
            case "3":
                RunMixedWorkloadTest();
                break;
            default:
                Console.WriteLine("Invalid choice");
                break;
        }
    }

    public static void RunTransferLoadTest()
    {
        using var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", BearerToken);

        var scenario = Scenario.Create("transfer_funds", async context =>
        {
            var request = Http.CreateRequest("POST", $"{BaseUrl}/api/accounts/transfer")
                .WithHeader("Content-Type", "application/json")
                .WithHeader("Authorization", $"Bearer {BearerToken}")
                .WithBody(new StringContent(
                    """
                    {
                        "fromAccountId": 1,
                        "toAccountId": 2,
                        "amount": 10.00,
                        "description": "Load test transfer"
                    }
                    """,
                    System.Text.Encoding.UTF8,
                    "application/json"));

            var response = await Http.Send(httpClient, request);
            return response;
        })
        .WithWarmUpDuration(TimeSpan.FromSeconds(10))
        .WithLoadSimulations(
            Simulation.Inject(rate: 100, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromMinutes(5)),
            Simulation.RampingInject(rate: 500, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromMinutes(2))
        );

        NBomberRunner
            .RegisterScenarios(scenario)
            .WithReportFormats(ReportFormat.Html, ReportFormat.Md)
            .Run();
    }

    public static void RunGetAccountsLoadTest()
    {
        using var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", BearerToken);

        var scenario = Scenario.Create("get_accounts", async context =>
        {
            var userId = $"test-user-{context.ScenarioInfo.ThreadId % 100}";
            var request = Http.CreateRequest("GET", $"{BaseUrl}/api/accounts/user/{userId}")
                .WithHeader("Authorization", $"Bearer {BearerToken}");

            var response = await Http.Send(httpClient, request);
            return response;
        })
        .WithWarmUpDuration(TimeSpan.FromSeconds(10))
        .WithLoadSimulations(
            Simulation.KeepConstant(copies: 1000, during: TimeSpan.FromMinutes(5))
        );

        NBomberRunner
            .RegisterScenarios(scenario)
            .WithReportFormats(ReportFormat.Html, ReportFormat.Md)
            .Run();
    }

    public static void RunMixedWorkloadTest()
    {
        using var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", BearerToken);

        var getAccountsScenario = Scenario.Create("get_accounts", async context =>
        {
            var request = Http.CreateRequest("GET", $"{BaseUrl}/api/accounts/1")
                .WithHeader("Authorization", $"Bearer {BearerToken}");
            return await Http.Send(httpClient, request);
        })
        .WithWarmUpDuration(TimeSpan.FromSeconds(5))
        .WithLoadSimulations(Simulation.KeepConstant(copies: 500, during: TimeSpan.FromMinutes(3)));

        var getBalanceScenario = Scenario.Create("get_balance", async context =>
        {
            var request = Http.CreateRequest("GET", $"{BaseUrl}/api/accounts/1/balance")
                .WithHeader("Authorization", $"Bearer {BearerToken}");
            return await Http.Send(httpClient, request);
        })
        .WithWarmUpDuration(TimeSpan.FromSeconds(5))
        .WithLoadSimulations(Simulation.KeepConstant(copies: 300, during: TimeSpan.FromMinutes(3)));

        var transferScenario = Scenario.Create("transfers", async context =>
        {
            var request = Http.CreateRequest("POST", $"{BaseUrl}/api/accounts/transfer")
                .WithHeader("Content-Type", "application/json")
                .WithHeader("Authorization", $"Bearer {BearerToken}")
                .WithBody(new StringContent(
                    """{"fromAccountId": 1, "toAccountId": 2, "amount": 5.00}""",
                    System.Text.Encoding.UTF8,
                    "application/json"));
            return await Http.Send(httpClient, request);
        })
        .WithWarmUpDuration(TimeSpan.FromSeconds(5))
        .WithLoadSimulations(Simulation.KeepConstant(copies: 200, during: TimeSpan.FromMinutes(3)));

        NBomberRunner
            .RegisterScenarios(getAccountsScenario, getBalanceScenario, transferScenario)
            .WithReportFormats(ReportFormat.Html, ReportFormat.Md)
            .Run();
    }
}
