using System;
using Azure.Data.Tables;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Queues
{
    public class Function1
    {
        private readonly ILogger<Function1> _logger;

        public Function1(ILogger<Function1> logger)
        {
            _logger = logger;
        }

        [Function("TableFunction")]
        [TableOutput("OutputTable", Connection = "AzureWebJobsStorage")]
        public static MyTableData Run(
            [QueueTrigger("table-items", Connection = "AzureWebJobsStorage")] string input,
            FunctionContext context)
        {
            var logger = context.GetLogger("TableFunction");
            logger.LogInformation($"Queue message received: {input}");

        
            return new MyTableData
            {
                PartitionKey = "queue",
                RowKey = Guid.NewGuid().ToString(),
                Text = $":) This is an output record from queue message: {input} created at {DateTime.UtcNow}"
            };
        }
    }

    public class MyTableData
    {
        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public string Text { get; set; }
    }
}
