using LifeOps.Domain;

public class EmailProcessor
{
    public List<DomainEvent> Process(EmailReceived email)
    {
        var events = new List<DomainEvent>();

        // Very basic rule logic (temporary)
        if (email.Body.Contains("₹") || email.Body.Contains("Rs"))
        {
            events.Add(new ExpenseDetected
            {
                Amount = 500,
                Merchant = "Unknown",
                Date = DateTime.UtcNow
            });
        }

        if (email.Body.Contains("due") || email.Body.Contains("tomorrow"))
        {
            events.Add(new ReminderDetected
            {
                Title = email.Subject,
                DueDate = DateTime.UtcNow.AddDays(1)
            });
        }

        return events;
    }
}
