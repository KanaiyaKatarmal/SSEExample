using System.Net.ServerSentEvents;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Content("""
<!DOCTYPE html>
<html>
<body>
<h2>Live Job Progress</h2>
<div id="log"></div>

<script>
    const evt = new EventSource("/progress");

    // Default messages
    evt.onmessage = function(e) {
        document.getElementById("log").innerHTML += 
            "<p>" + e.data + "</p>";
    };

    // Custom completed event
    evt.addEventListener("completed", function (e) {
        document.getElementById("log").innerHTML += 
            "<p><strong>" + e.data + "</strong></p>";

        evt.close(); // 🔥 Stop reconnect
    });
</script>
</body>
</html>
""", "text/html"));


// SSE endpoint
app.MapGet("/progress", () =>
{
    async IAsyncEnumerable<SseItem<string>> Stream()
    {
        for (int i = 1; i <= 10; i++)
        {
            yield return new SseItem<string>(
                data: $"Step {i} completed"
            );

            await Task.Delay(1000);
        }

        // 🔥 Send custom event
        yield return new SseItem<string>(
            data: "Job Finished ✅",
            eventType: "completed"
        );
    }

    return Results.ServerSentEvents(Stream());
});

app.Run();