using GreenLawnCare.Models;

namespace GreenLawnCare.Services;

/// <summary>
/// In-memory data store and business rules for the Green Lawn Care demo.
/// Each method notes the SRS requirement (REQ) it supports.
/// </summary>
public class LawnCareService
{
    public List<User> Users { get; } = new();
    public List<Property> Properties { get; } = new();
    public List<Service> Services { get; } = new();
    public List<QuoteRequest> Quotes { get; } = new();
    public List<Booking> Bookings { get; } = new();
    public List<Invoice> Invoices { get; } = new();
    public List<Review> Reviews { get; } = new();
    public List<ServiceClaim> Claims { get; } = new();
    public List<Message> Messages { get; } = new();

    // The logged-in user (simplified log in for the demo, UC-04)
    public User? CurrentUser { get; set; }

    public static readonly string[] ServiceArea = { "Fargo", "West Fargo", "Moorhead", "Dilworth", "Horace" };
    public static readonly string[] Plans = { "Basic", "Standard", "Premium" };

    private int nextId = 1000;
    private int NextId() => nextId++;

    public LawnCareService()
    {
        Seed();
    }

    // ---------- Lookups ----------
    public Service? GetService(int id) => Services.FirstOrDefault(s => s.Id == id);
    public Property? GetProperty(int id) => Properties.FirstOrDefault(p => p.Id == id);
    public User? GetUser(int id) => Users.FirstOrDefault(u => u.Id == id);
    public Booking? GetBooking(int id) => Bookings.FirstOrDefault(b => b.Id == id);

    public string ServiceName(int id) => GetService(id)?.Name ?? "Unknown";

    public string PropertyAddress(int id)
    {
        var p = GetProperty(id);
        return p is null ? "" : $"{p.Address}, {p.City}";
    }

    public string UserName(int? id) => id is null ? "Not assigned" : GetUser(id.Value)?.Name ?? "Unknown";

    public int CustomerIdForBooking(Booking b) => GetProperty(b.PropertyId)?.CustomerId ?? 0;

    public bool InServiceArea(string city) =>
        ServiceArea.Any(c => c.Equals(city.Trim(), StringComparison.OrdinalIgnoreCase));

    public decimal PlanMultiplier(string plan) => plan switch
    {
        "Standard" => 1.25m,
        "Premium" => 1.50m,
        _ => 1.00m
    };

    public decimal PriceFor(int serviceId, string plan)
    {
        var s = GetService(serviceId);
        return s is null ? 0 : Math.Round(s.BasePrice * PlanMultiplier(plan), 2);
    }

    // ---------- REQ-1: Customer Account Management ----------
    public string? Register(string name, string email, Role role, string address, string city)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(city))
            return "Please fill in every field.";
        if (!email.Contains('@'))
            return "Please enter a valid email address.";
        if (Users.Any(u => u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase)))
            return "An account with that email already exists.";
        if (!InServiceArea(city))
            return $"Sorry, {city} is outside our service area (Fargo–Moorhead and nearby towns).";

        var user = new User { Id = NextId(), Name = name.Trim(), Email = email.Trim(), Role = role };
        Users.Add(user);
        Properties.Add(new Property { Id = NextId(), CustomerId = user.Id, Address = address.Trim(), City = city.Trim() });
        CurrentUser = user;
        return null;
    }

    public List<Property> PropertiesFor(int customerId) =>
        Properties.Where(p => p.CustomerId == customerId).ToList();

    // REQ-1: customers update a property address
    public string? UpdateProperty(int propertyId, int customerId, string address, string city)
    {
        var p = GetProperty(propertyId);
        if (p is null || p.CustomerId != customerId) return "Property not found.";
        if (string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(city))
            return "Please enter the address and city.";
        if (!InServiceArea(city))
            return $"Sorry, {city} is outside our service area.";
        p.Address = address.Trim();
        p.City = city.Trim();
        return null;
    }

    public string? AddProperty(int customerId, string address, string city)
    {
        if (string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(city))
            return "Please enter the address and city.";
        if (!InServiceArea(city))
            return $"Sorry, {city} is outside our service area.";
        Properties.Add(new Property { Id = NextId(), CustomerId = customerId, Address = address.Trim(), City = city.Trim() });
        return null;
    }

    // UC-17: office staff view and edit customer records
    public List<User> Customers => Users.Where(u => u.IsCustomer).OrderBy(u => u.Name).ToList();

    public string? UpdateCustomer(int customerId, string name, string email, string? phone = null)
    {
        var u = GetUser(customerId);
        if (u is null || !u.IsCustomer) return "Customer not found.";
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email)) return "Name and email are required.";
        if (!email.Contains('@')) return "Please enter a valid email address.";
        if (Users.Any(x => x.Id != customerId && x.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase)))
            return "Another account already uses that email.";
        u.Name = name.Trim();
        u.Email = email.Trim();
        if (phone is not null) u.Phone = phone.Trim();
        return null;
    }

    // ---------- REQ-2: Service Requests and Quotes ----------
    public string? SubmitQuote(string name, string email, string address, string city, List<string> services)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(city))
            return "Please fill in your name, email, address, and city.";
        if (services.Count == 0)
            return "Please choose at least one service.";
        if (!InServiceArea(city))
            return $"Sorry, {city} is outside our service area (Fargo–Moorhead and nearby towns).";

        Quotes.Add(new QuoteRequest
        {
            Id = NextId(),
            Name = name.Trim(),
            Email = email.Trim(),
            Address = address.Trim(),
            City = city.Trim(),
            Services = string.Join(", ", services),
            CreatedAt = DateTime.Now
        });
        return null;
    }

    public string? RespondToQuote(int quoteId, decimal estimate, string note)
    {
        var q = Quotes.FirstOrDefault(x => x.Id == quoteId);
        if (q is null) return "Quote not found.";
        if (estimate <= 0) return "Please enter an estimate greater than $0.";
        q.Estimate = estimate;
        q.StaffNote = note;
        q.Status = QuoteStatus.Responded;
        q.RespondedBy = CurrentUser?.Name;
        return null;
    }

    // ---------- REQ-3 and REQ-4: Booking and Scheduling ----------
    public List<Booking> BookingsForCustomer(int customerId)
    {
        var ids = PropertiesFor(customerId).Select(p => p.Id).ToHashSet();
        return Bookings.Where(b => ids.Contains(b.PropertyId)).OrderBy(b => b.ScheduledDate).ToList();
    }

    public string? BookService(int propertyId, int serviceId, string plan, DateTime date)
    {
        if (GetProperty(propertyId) is null) return "Please choose a property.";
        var s = GetService(serviceId);
        if (s is null || !s.IsActive) return "Please choose a service.";
        if (date.Date <= DateTime.Today) return "Please choose a date after today.";

        Bookings.Add(new Booking
        {
            Id = NextId(),
            PropertyId = propertyId,
            ServiceId = serviceId,
            Plan = plan,
            ScheduledDate = date.Date.AddHours(9),
            Price = PriceFor(serviceId, plan),
            Status = BookingStatus.Scheduled
        });
        return null;
    }

    // Policy P-01: changes and cancellations need at least 48 hours' notice
    public bool CanChange(Booking b) =>
        (b.Status == BookingStatus.Scheduled || b.Status == BookingStatus.CrewAssigned) &&
        (b.ScheduledDate - DateTime.Now).TotalHours >= 48;

    public string? Reschedule(int bookingId, DateTime newDate)
    {
        var b = GetBooking(bookingId);
        if (b is null) return "Booking not found.";
        if (!CanChange(b)) return "Changes must be made at least 48 hours before the service. Please call the office.";
        if (newDate.Date <= DateTime.Today.AddDays(1)) return "Please choose a date at least 2 days from today.";
        b.ScheduledDate = newDate.Date.AddHours(9);
        return null;
    }

    public string? Cancel(int bookingId)
    {
        var b = GetBooking(bookingId);
        if (b is null) return "Booking not found.";
        if (!CanChange(b)) return "Cancellations must be made at least 48 hours before the service. Please call the office.";
        b.Status = BookingStatus.Canceled;
        return null;
    }

    public List<User> CrewMembers => Users.Where(u => u.IsCrew && u.IsActive).ToList();

    public void AssignCrew(int bookingId, int crewMemberId)
    {
        var b = GetBooking(bookingId);
        if (b is null) return;
        b.CrewMemberId = crewMemberId;
        if (b.Status == BookingStatus.Scheduled) b.Status = BookingStatus.CrewAssigned;
    }

    // UC-18: office staff can reschedule or cancel any upcoming visit (no 48-hour limit)
    public string? StaffReschedule(int bookingId, DateTime newDate)
    {
        var b = GetBooking(bookingId);
        if (b is null) return "Booking not found.";
        if (b.Status is BookingStatus.Completed or BookingStatus.Canceled) return "Only upcoming visits can be rescheduled.";
        if (newDate.Date < DateTime.Today) return "Please choose today or a future date.";
        var hour = b.ScheduledDate.Hour == 0 ? 9 : b.ScheduledDate.Hour;
        b.ScheduledDate = newDate.Date.AddHours(hour);
        return null;
    }

    public string? StaffCancel(int bookingId)
    {
        var b = GetBooking(bookingId);
        if (b is null) return "Booking not found.";
        if (b.Status is BookingStatus.Completed or BookingStatus.Canceled) return "Only upcoming visits can be canceled.";
        b.Status = BookingStatus.Canceled;
        return null;
    }

    // ---------- REQ-5: Employee Job Management ----------
    public List<Booking> JobsFor(int crewMemberId) =>
        Bookings.Where(b => b.CrewMemberId == crewMemberId && b.Status != BookingStatus.Canceled)
                .OrderBy(b => b.Status == BookingStatus.Completed)
                .ThenBy(b => b.ScheduledDate)
                .ToList();

    public void StartJob(int bookingId)
    {
        var b = GetBooking(bookingId);
        if (b is not null && b.Status == BookingStatus.CrewAssigned) b.Status = BookingStatus.InProgress;
    }

    public void AddPhoto(int bookingId, string type)
    {
        var b = GetBooking(bookingId);
        b?.Photos.Add($"{type} photo ({DateTime.Now:h:mm tt})");
    }

    // Completing a job creates the invoice (Policy P-03: pay after the work is done)
    public void CompleteJob(int bookingId, string notes)
    {
        var b = GetBooking(bookingId);
        if (b is null) return;
        b.Status = BookingStatus.Completed;
        b.CompletedAt = DateTime.Now;
        b.Notes = notes;
        if (!Invoices.Any(i => i.BookingId == bookingId))
        {
            var customerId = CustomerIdForBooking(b);
            var invoice = new Invoice
            {
                Id = NextId(),
                BookingId = bookingId,
                CustomerId = customerId,
                Amount = b.Price,
                DueDate = DateTime.Today.AddDays(14)
            };

            // Auto-pay: charge the customer's saved payment method right away
            if (GetUser(customerId)?.AutoPay == true)
            {
                invoice.Status = InvoiceStatus.Paid;
                invoice.PaidAt = DateTime.Now;
                invoice.Method = "Auto-pay (saved payment method)";
            }

            Invoices.Add(invoice);
        }
    }

    // ---------- REQ-7: Invoice and Payment Management ----------
    public List<Invoice> InvoicesFor(int customerId) =>
        Invoices.Where(i => i.CustomerId == customerId).OrderByDescending(i => i.DueDate).ToList();

    // Simulates the external Payment Processor (UC-15). Full card numbers are never stored.
    public string? PayInvoice(int invoiceId, string method, string cardNumber)
    {
        var inv = Invoices.FirstOrDefault(i => i.Id == invoiceId);
        if (inv is null) return "Invoice not found.";
        if (inv.Status == InvoiceStatus.Paid) return "This invoice is already paid.";

        if (method == "Card")
        {
            var digits = new string(cardNumber.Where(char.IsDigit).ToArray());
            if (digits.Length < 12) return "Payment declined: please enter a valid card number.";
            inv.Method = "Card ending in " + digits.Substring(digits.Length - 4);
        }
        else
        {
            inv.Method = "ACH bank transfer";
        }

        inv.Status = InvoiceStatus.Paid;
        inv.PaidAt = DateTime.Now;
        return null;
    }

    // ---------- REQ-8: Reviews and Service Claims ----------
    public Review? ReviewFor(int bookingId) => Reviews.FirstOrDefault(r => r.BookingId == bookingId);
    public ServiceClaim? ClaimFor(int bookingId) => Claims.FirstOrDefault(c => c.BookingId == bookingId);

    public string? AddReview(int bookingId, int rating, string comment)
    {
        if (ReviewFor(bookingId) is not null) return "You already reviewed this service.";
        if (rating < 1 || rating > 5) return "Please choose a rating from 1 to 5.";
        Reviews.Add(new Review { Id = NextId(), BookingId = bookingId, Rating = rating, Comment = comment.Trim() });
        return null;
    }

    // Policy P-02: problems must be reported within 5 days
    public bool CanReport(Booking b) =>
        b.Status == BookingStatus.Completed && b.CompletedAt.HasValue &&
        (DateTime.Now - b.CompletedAt.Value).TotalDays <= 5;

    public string? ReportProblem(int bookingId, string description)
    {
        var b = GetBooking(bookingId);
        if (b is null) return "Service not found.";
        if (!CanReport(b)) return "Problems must be reported within 5 days of the service.";
        if (string.IsNullOrWhiteSpace(description)) return "Please describe the problem.";
        Claims.Add(new ServiceClaim { Id = NextId(), BookingId = bookingId, Description = description.Trim() });
        return null;
    }

    public void ResolveClaim(int claimId, string resolution)
    {
        var c = Claims.FirstOrDefault(x => x.Id == claimId);
        if (c is null) return;
        c.Status = resolution == "Rejected" ? "Rejected" : "Resolved";
        c.Resolution = resolution;
        c.ResolvedBy = CurrentUser?.Name;
    }

    // ---------- REQ-8 / UC-14: Messages between customer and crew ----------
    public List<Message> MessagesFor(int bookingId) =>
        Messages.Where(m => m.BookingId == bookingId).OrderBy(m => m.SentAt).ToList();

    public string? SendMessage(int bookingId, int senderId, string text)
    {
        var b = GetBooking(bookingId);
        if (b is null) return "Job not found.";
        if (b.CrewMemberId is null) return "A crew member has not been assigned to this job yet.";
        var isCustomer = CustomerIdForBooking(b) == senderId;
        var isCrew = b.CrewMemberId == senderId;
        if (!isCustomer && !isCrew) return "Only the customer and the assigned crew member can message about this job.";
        if (string.IsNullOrWhiteSpace(text)) return "Please type a message.";

        Messages.Add(new Message { Id = NextId(), BookingId = bookingId, SenderId = senderId, Text = text.Trim(), SentAt = DateTime.Now });
        return null;
    }

    // ---------- REQ-6: Administrative Management ----------
    public void ToggleUser(int userId)
    {
        var u = GetUser(userId);
        if (u is not null) u.IsActive = !u.IsActive;
    }

    // ---------- Sample data ----------
    private void Seed()
    {
        Users.AddRange(new[]
        {
            new User { Id = 1, Name = "Sarah Johnson", Email = "sarah.johnson@email.com", Phone = "701-555-0142", Role = Role.ResidentialCustomer },
            new User { Id = 2, Name = "Fargo Mall", Email = "facilities@fargomall.com", Phone = "701-555-0190", Role = Role.CommercialCustomer },
            new User { Id = 3, Name = "Olivia Martin", Email = "olivia@greenlawncare.com", Role = Role.OfficeStaff },
            new User { Id = 4, Name = "Mike Anderson", Email = "mike@greenlawncare.com", Role = Role.Manager },
            new User { Id = 5, Name = "Alex Lee", Email = "alex@greenlawncare.com", Role = Role.Administrator },
            new User { Id = 6, Name = "Chris Brown", Email = "chris@greenlawncare.com", Role = Role.CrewMember },
            new User { Id = 7, Name = "Taylor Davis", Email = "taylor@greenlawncare.com", Role = Role.Technician }
        });

        Properties.AddRange(new[]
        {
            new Property { Id = 11, CustomerId = 1, Address = "1234 Elm St", City = "Fargo" },
            new Property { Id = 12, CustomerId = 2, Address = "4300 13th Ave S", City = "Fargo" },
            new Property { Id = 13, CustomerId = 2, Address = "101 8th St S", City = "Moorhead" }
        });

        Services.AddRange(new[]
        {
            new Service { Id = 21, Name = "Lawn Mowing", BasePrice = 45m },
            new Service { Id = 22, Name = "Fertilization", BasePrice = 60m, IsTreatment = true },
            new Service { Id = 23, Name = "Weed Control", BasePrice = 55m, IsTreatment = true },
            new Service { Id = 24, Name = "Aeration", BasePrice = 90m },
            new Service { Id = 25, Name = "Spring Cleanup", BasePrice = 120m },
            new Service { Id = 26, Name = "Snow Removal", BasePrice = 75m }
        });

        var today = DateTime.Today;
        Bookings.AddRange(new[]
        {
            new Booking { Id = 31, PropertyId = 11, ServiceId = 21, Plan = "Standard", ScheduledDate = today.AddDays(5).AddHours(9), Price = PriceFor(21, "Standard") },
            new Booking { Id = 32, PropertyId = 11, ServiceId = 22, Plan = "Basic", ScheduledDate = today.AddDays(1).AddHours(10), Price = PriceFor(22, "Basic"), Status = BookingStatus.CrewAssigned, CrewMemberId = 7 },
            new Booking { Id = 33, PropertyId = 12, ServiceId = 21, Plan = "Premium", ScheduledDate = today.AddDays(3).AddHours(8), Price = PriceFor(21, "Premium") },
            new Booking { Id = 34, PropertyId = 12, ServiceId = 21, Plan = "Basic", ScheduledDate = today.AddHours(13), Price = PriceFor(21, "Basic"), Status = BookingStatus.CrewAssigned, CrewMemberId = 6 },
            new Booking { Id = 35, PropertyId = 11, ServiceId = 21, Plan = "Standard", ScheduledDate = today.AddDays(-3).AddHours(9), Price = PriceFor(21, "Standard"), Status = BookingStatus.Completed, CrewMemberId = 6, CompletedAt = today.AddDays(-3).AddHours(11), Notes = "Mowed and edged front and back yard.", Photos = new List<string> { "Before photo (9:05 AM)", "After photo (10:55 AM)" } },
            new Booking { Id = 36, PropertyId = 13, ServiceId = 25, Plan = "Standard", ScheduledDate = today.AddDays(-10).AddHours(8), Price = PriceFor(25, "Standard"), Status = BookingStatus.Completed, CrewMemberId = 6, CompletedAt = today.AddDays(-10).AddHours(12), Notes = "Spring cleanup complete." }
        });

        Invoices.AddRange(new[]
        {
            new Invoice { Id = 41, BookingId = 35, CustomerId = 1, Amount = PriceFor(21, "Standard"), DueDate = today.AddDays(11) },
            new Invoice { Id = 42, BookingId = 36, CustomerId = 2, Amount = PriceFor(25, "Standard"), DueDate = today.AddDays(4), Status = InvoiceStatus.Paid, PaidAt = today.AddDays(-8), Method = "ACH bank transfer" }
        });

        // An open service claim so the Manager can demo UC-20
        Claims.Add(new ServiceClaim
        {
            Id = 71,
            BookingId = 35,
            Description = "A strip of grass along the back fence was missed.",
            ReportedAt = today.AddDays(-2).AddHours(15)
        });

        Messages.AddRange(new[]
        {
            new Message { Id = 61, BookingId = 32, SenderId = 1, Text = "Hi! The side gate code is 1234. Our dog will be inside.", SentAt = DateTime.Now.AddHours(-5) },
            new Message { Id = 62, BookingId = 32, SenderId = 7, Text = "Thanks Sarah, got it. See you tomorrow morning.", SentAt = DateTime.Now.AddHours(-4) },
            new Message { Id = 63, BookingId = 34, SenderId = 2, Text = "Please park in the north lot and start with the front entrance.", SentAt = DateTime.Now.AddHours(-2) }
        });

        Quotes.Add(new QuoteRequest
        {
            Id = 51,
            Name = "James Wilson",
            Email = "james.wilson@email.com",
            Address = "55 Oak Ave",
            City = "Moorhead",
            Services = "Lawn Mowing, Aeration",
            CreatedAt = DateTime.Now.AddHours(-3)
        });
    }
}
