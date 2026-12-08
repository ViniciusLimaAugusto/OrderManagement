using System.Net.Mail;
namespace OrderManagement.Domain.Entities;

public class Customer
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string? Phone { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public Customer(string name, string email, string? phone = null)
    {
        Name = ValidateAndNormalizeName(name);
        Email = ValidateAndNormalizeEmail(email);
        Phone = NormalizePhone(phone);
        Id = Guid.NewGuid();
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = null;
    }

    private static string ValidateAndNormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be null or empty.", nameof(name));
        }

        return name.Trim();
    }

    private static string ValidateAndNormalizeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email cannot be null or empty.", nameof(email));
        }
        
        email = email.Trim().ToLowerInvariant();
        try
        {
            var mailAddress = new MailAddress(email);

            if (mailAddress.Address != email)
            {
                throw new ArgumentException("Invalid email format.", nameof(email));
            }

            return mailAddress.Address;

        }
        catch (FormatException)
        {
            throw new ArgumentException("Invalid email format.", nameof(email));
        }
    }

    private static string? NormalizePhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
        {
            return null;
        }

        return phone.Trim();
    }

    private void UpdateTimestamp()
    {
        UpdatedAt = DateTime.UtcNow;
    }

    public void ChangeName(string name)
    {
        name = ValidateAndNormalizeName(name);

        if (Name == name)
        {
            return;
        }

        Name = name;
        UpdateTimestamp();
    }

    public void ChangeEmail(string email)
    {
        email = ValidateAndNormalizeEmail(email);
        if (Email == email)
        {
            return;
        }
        Email = email;
        UpdateTimestamp();
    }

    public void ChangePhone(string? phone)
    {
        phone = NormalizePhone(phone);
        if (Phone == phone)
        {
            return;
        }
        Phone = phone;
        UpdateTimestamp();
    }

    public void Activate()
    {
        if (!IsActive)
        {
            IsActive = true;
            UpdateTimestamp();
        }
    }

    public void Deactivate()
    {
        if (IsActive)
        {
            IsActive = false;
            UpdateTimestamp();
        }
    }

}
