namespace GreenLawnCare.Models;

// User roles from SRS Section 2.3 (two customer types, five employee types)
public enum Role
{
    ResidentialCustomer,
    CommercialCustomer,
    OfficeStaff,
    Manager,
    Administrator,
    CrewMember,
    Technician
}

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public Role Role { get; set; }
    public bool IsActive { get; set; } = true;
    public bool AutoPay { get; set; }

    public bool IsCustomer => Role is Role.ResidentialCustomer or Role.CommercialCustomer;
    public bool IsOffice => Role is Role.OfficeStaff or Role.Manager;
    public bool IsCrew => Role is Role.CrewMember or Role.Technician;

    public string RoleName => Role switch
    {
        Role.ResidentialCustomer => "Residential Customer",
        Role.CommercialCustomer => "Commercial Customer",
        Role.OfficeStaff => "Office Staff",
        Role.Manager => "Manager",
        Role.Administrator => "Administrator",
        Role.CrewMember => "Crew Member",
        Role.Technician => "Technician",
        _ => Role.ToString()
    };
}

public class Property
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string Address { get; set; } = "";
    public string City { get; set; } = "";
}

public class Service
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal BasePrice { get; set; }
    public bool IsTreatment { get; set; }
    public bool IsActive { get; set; } = true;
}

public enum QuoteStatus { Pending, Responded }

public class QuoteRequest
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Address { get; set; } = "";
    public string City { get; set; } = "";
    public string Services { get; set; } = "";
    public decimal? Estimate { get; set; }
    public string? StaffNote { get; set; }
    public string? RespondedBy { get; set; }
    public QuoteStatus Status { get; set; } = QuoteStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public enum BookingStatus { Scheduled, CrewAssigned, InProgress, Completed, Canceled }

public class Booking
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public int ServiceId { get; set; }
    public string Plan { get; set; } = "Basic";
    public DateTime ScheduledDate { get; set; }
    public decimal Price { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Scheduled;
    public int? CrewMemberId { get; set; }
    public string? Notes { get; set; }
    public DateTime? CompletedAt { get; set; }
    public List<string> Photos { get; set; } = new();
}

public enum InvoiceStatus { Unpaid, Paid }

public class Invoice
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public DateTime DueDate { get; set; }
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Unpaid;
    public DateTime? PaidAt { get; set; }
    public string? Method { get; set; }
}

public class Review
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = "";
}

public class ServiceClaim
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public string Description { get; set; } = "";
    public DateTime ReportedAt { get; set; } = DateTime.Now;
    public string Status { get; set; } = "Open";
    public string? Resolution { get; set; }
    public string? ResolvedBy { get; set; }
}

// UC-14: messages between a customer and the crew member assigned to their job
public class Message
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int SenderId { get; set; }
    public string Text { get; set; } = "";
    public DateTime SentAt { get; set; } = DateTime.Now;
}
