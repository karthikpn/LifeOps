using LifeOps.Infrastructure;

var queue = new MemoryQueue<EmailReceived>();
var eventStore = new MemoryEventStore();
var processor = new EmailProcessor();

// Simulate incoming email
queue.Enqueue(new EmailReceived
{
    MessageId = Guid.NewGuid().ToString(),
    From = "bank@axis.com",
    Subject = "Electricity Bill",
    Body = "Your bill of ₹2140 is due tomorrow."
});

// Worker loop
while (queue.TryDequeue(out var email))
{
    Console.WriteLine($"Processing: {email.Subject}");

    var domainEvents = processor.Process(email);

    foreach (var evt in domainEvents)
    {
        eventStore.Append(evt);
        Console.WriteLine($"Event Generated: {evt.GetType().Name}");
    }
}

Console.WriteLine("All Events:");
foreach (var evt in eventStore.GetAll())
{
    Console.WriteLine(evt);
}
