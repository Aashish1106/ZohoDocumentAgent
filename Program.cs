using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.SemanticKernel;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("==================================================");
        Console.WriteLine("  SYSTEMS & AUTOMATION: ZOHO AGENT PIPELINE V1.0  ");
        Console.WriteLine("==================================================\n");

        // 1. Initialize Zoho Authentication
        // (In an enterprise app, these would be in Azure Key Vault or environment variables)
        string clientId = "YOUR_CLIENT_ID";
        string clientSecret = "YOUR_CLIENT_SECRET";
        string refreshToken = "YOUR_REFRESH_TOKEN";

        using var httpClient = new HttpClient();
        var authManager = new ZohoAuthManager(httpClient, clientId, clientSecret, refreshToken);

        // 2. Initialize Semantic Kernel
        var builder = Kernel.CreateBuilder();
        var kernel = builder.Build();

        // 3. Register our custom Zoho Plugin into the Kernel
        var zohoPlugin = kernel.ImportPluginFromObject(new ZohoDocumentPlugin(authManager), "ZohoAgent");

        // 4. Define the target records
        string targetDealId = "1285821000000541193";
        string targetQuoteId = "3889164000000041035";

        // 5. Autonomously Execute the Skill via the Kernel
        var result = await kernel.InvokeAsync(zohoPlugin["MergeOpportunityDocuments"], new KernelArguments
        {
            { "dealId", targetDealId },
            { "quoteId", targetQuoteId }
        });

        Console.WriteLine($"\n[Kernel Orchestrator Result] -> {result}");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}