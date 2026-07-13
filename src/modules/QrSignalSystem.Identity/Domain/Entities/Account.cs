namespace QrSignalSystem.Identity.Domain.Entities;

public class Account 
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string? FirstName { get; private set; }
    public string? SecondName { get; private set; }
    public string? LastName { get; private set; }
    public string? PhoneNumber { get; private set;  }
    public string? Country { get; private set; }
    public string? City { get; private set;  }
    public DateTime? UpdatedAt { get; private set;  }

    private Account() { }

    public Account(Guid userId)
    {
        if(userId == Guid.Empty)
            throw new ArgumentNullException("UserId is required", nameof(userId));

        Id = Guid.NewGuid();
        UserId = userId;
    }

    public void UpdateProfile(
        string? firstName,
        string? secondName,
        string? lastName,
        string? phoneNumber,
        string? country,
        string? city)
    {
        UpdatePersonalInfo(firstName, secondName, lastName);
        UpdateContactInfo(phoneNumber, country, city);
    }

    public void UpdatePersonalInfo(string? firstName, string? secondName, string? lastName)
    {
        FirstName = firstName?.Trim();
        SecondName = secondName?.Trim();
        LastName = lastName?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateContactInfo(string? phoneNumber, string? country, string? city)
    {
        PhoneNumber = phoneNumber;
        Country = country;
        City = city;
        UpdatedAt = DateTime.UtcNow;
    }
}
