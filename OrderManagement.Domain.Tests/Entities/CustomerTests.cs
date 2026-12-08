using OrderManagement.Domain.Entities;

namespace OrderManagement.Domain.Tests.Entities;

public class CustomerTests
{
    private static Customer CreateCustomer(string? name = "John Doe", string? email = "john.doe@example.com", string? phone = null)
    {
        return new Customer(name!, email!, phone);
    }

    [Fact]
    public void Constructor_ShouldCreateValidCustomer()
    {
        string name = "John Doe";
        string email = "john.doe@example.com";
        string? phone = "123-456-7890";
        DateTime beforeCreateTime = DateTime.UtcNow;

        var customer = CreateCustomer(name, email, phone);

        DateTime afterCreateTime = DateTime.UtcNow;

        Assert.NotEqual(Guid.Empty, customer.Id);
        Assert.Equal(name, customer.Name);
        Assert.Equal(email, customer.Email);
        Assert.Equal(phone, customer.Phone);
        Assert.True(customer.IsActive);
        Assert.InRange(customer.CreatedAt, beforeCreateTime, afterCreateTime);
        Assert.Equal(DateTimeKind.Utc, customer.CreatedAt.Kind);
        Assert.Null(customer.UpdatedAt);
    }

    [Fact]
    public void Constructor_ShouldGenerateDifferentIds_ForDifferentCustomers()
    {       
        var customer1 = CreateCustomer();
        var customer2 = CreateCustomer();

        Assert.NotEqual(customer1.Id, customer2.Id);
    }

    [Fact]
    public void Constructor_ShouldSetPhoneToNull_WhenPhoneIsNotProvided()
    {

        var customer = new Customer("John Doe", "john.doe@example.com");
        Assert.Null(customer.Phone);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_ShouldThrowArgumentException_WhenNameIsNullOrEmpty(string? invalidName)
    {
        var exception = Assert.Throws<ArgumentException>(() => CreateCustomer(name: invalidName));
        Assert.Equal("name", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("invalid-email")]
    [InlineData(null)]
    [InlineData("@email.com")]
    [InlineData("cliente@")]
    [InlineData("John <john@email.com>")]
    [InlineData("<john@email.com>")]
    public void Constructor_ShouldThrowArgumentException_WhenEmailIsInvalid(string? invalidEmail)
    {
        var exception = Assert.Throws<ArgumentException>(() => CreateCustomer(email: invalidEmail));
        Assert.Equal("email", exception.ParamName);
    }

    [Fact]
    public void Constructor_ShouldTrimName_WhenNameContainsLeadingOrTrailingSpaces()
    {
        string name = "  John Doe  ";
        var customer = CreateCustomer(name: name);

        Assert.Equal("John Doe", customer.Name);
    }

    [Theory]
    [InlineData("JOHN.DOE@EXAMPLE.COM")]
    [InlineData("john.doe@EXAMPLE.COM")]
    [InlineData("  john.doe@example.com  ")]
    [InlineData("  JOHN.DOE@EXAMPLE.COM  ")]
    public void Constructor_ShouldNormalizeEmail(string email)
    {
        var customer = CreateCustomer(email: email);

        Assert.Equal("john.doe@example.com", customer.Email);

    }

    [Fact]
    public void Constructor_ShouldTrimPhone_WhenPhoneContainsLeadingOrTrailingSpaces()
    {
        string phone = "  123-456-7890  ";
        var customer = CreateCustomer(phone: phone);

        Assert.Equal("123-456-7890", customer.Phone);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_ShouldSetPhoneToNull_WhenPhoneIsNullOrWhiteSpace(string? phone)
    {
        var customer = CreateCustomer(phone: phone);
        Assert.Null(customer.Phone);
    }

    [Theory]
    [InlineData("Jane Doe")]
    [InlineData("  Jane Doe  ")]

    public void ChangeName_ShouldUpdateName_WhenValidNameIsProvided(string name)
    {
        var customer = CreateCustomer();
        DateTime beforeChange = DateTime.UtcNow;

        customer.ChangeName(name);

        DateTime afterChange = DateTime.UtcNow;

        Assert.Equal("Jane Doe", customer.Name);
        Assert.NotNull(customer.UpdatedAt);
        Assert.InRange(customer.UpdatedAt.Value, beforeChange, afterChange);
        Assert.Equal(DateTimeKind.Utc, customer.UpdatedAt.Value.Kind);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void ChangeName_ShouldThrowArgumentException_WhenNameIsInvalid(string? invalidName)
    {
        var customer = CreateCustomer();
        string originalName = customer.Name;
        DateTime? beforeChange = customer.UpdatedAt;

        var exception = Assert.Throws<ArgumentException>(() => customer.ChangeName(invalidName!));

        Assert.Equal("name", exception.ParamName);
        Assert.Equal(originalName, customer.Name);
        Assert.Equal(beforeChange, customer.UpdatedAt);
    }

    [Theory]
    [InlineData("John Doe")]
    [InlineData("  John Doe  ")]
    [InlineData("  John Doe")]
    [InlineData("John Doe  ")]

    public void ChangeName_ShouldNotUpdateCustomer_WhenNormalizedNameIsSame(string name)
    {
        var customer = CreateCustomer();
        string originalName = customer.Name;
        DateTime? updateDate = customer.UpdatedAt;

        customer.ChangeName(name);

        Assert.Equal(originalName, customer.Name);
        Assert.Equal(updateDate, customer.UpdatedAt);
    }

    [Fact]
    public void ChangeName_ShouldPreserveState_WhenInvalidNameIsProvidedAfterUpdate()
    {
        var customer = CreateCustomer();
        customer.ChangeName("Jane Doe");
        DateTime? beforeInvalidChange = customer.UpdatedAt;

        Assert.NotNull(beforeInvalidChange);
        var exception = Assert.Throws<ArgumentException>(() => customer.ChangeName("   "));

        Assert.Equal("name", exception.ParamName);
        Assert.Equal("Jane Doe", customer.Name);
        Assert.Equal(beforeInvalidChange, customer.UpdatedAt);
    }

    [Fact]
    public void ChangeName_ShouldPreserveTimestamp_WhenSameNameIsProvidedAfterUpdate()
    {
        var customer = CreateCustomer();
        customer.ChangeName("Jane Doe");
        DateTime? beforeSameChange = customer.UpdatedAt;

        Assert.NotNull(beforeSameChange);

        customer.ChangeName("  Jane Doe  ");

        Assert.Equal("Jane Doe", customer.Name);
        Assert.Equal(beforeSameChange, customer.UpdatedAt);
    }

    [Fact]
    public void ChangeName_ShouldUpdateName_WhenCustomerIsInactive()
    {
        var customer = CreateCustomer();

        customer.Deactivate();
        
        DateTime beforeChange = DateTime.UtcNow;
        
        customer.ChangeName("Jane Doe");
        
        DateTime afterChange = DateTime.UtcNow;
        
        Assert.Equal("Jane Doe", customer.Name);
        Assert.NotNull(customer.UpdatedAt);
        Assert.InRange(customer.UpdatedAt.Value, beforeChange, afterChange);
        Assert.Equal(DateTimeKind.Utc, customer.UpdatedAt.Value.Kind);
        Assert.False(customer.IsActive);
    }

    [Theory]
    [InlineData("valid@email.com")]
    [InlineData("VALID@EMAIL.COM")]
    [InlineData("    valid@email.com    ")]
    [InlineData("  VALID@EMAIL.COM  ")]
    public void ChangeEmail_ShouldUpdateEmail_WhenValidEmailIsProvided(string email)
    {
        var customer = CreateCustomer();
        DateTime beforeChange = DateTime.UtcNow;
        customer.ChangeEmail(email);

        DateTime afterChange = DateTime.UtcNow;

        Assert.Equal("valid@email.com", customer.Email);
        Assert.NotNull(customer.UpdatedAt);
        Assert.InRange(customer.UpdatedAt.Value, beforeChange, afterChange);
        Assert.Equal(DateTimeKind.Utc, customer.UpdatedAt.Value.Kind);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("invalid-email")]
    [InlineData(null)]
    [InlineData("@email.com")]
    [InlineData("cliente@")]
    [InlineData("John <john@email.com>")]
    [InlineData("<john@email.com>")]

    public void ChangeEmail_ShouldThrowArgumentException_WhenEmailIsInvalid(string? invalidEmail)
    {
        var customer = CreateCustomer();
        string originalEmail = customer.Email;
        DateTime? beforeChange = customer.UpdatedAt;

        var exception = Assert.Throws<ArgumentException>(() => customer.ChangeEmail(invalidEmail!));

        Assert.Equal("email", exception.ParamName);
        Assert.Equal(originalEmail, customer.Email);
        Assert.Equal(beforeChange, customer.UpdatedAt);
    }

    [Theory]
    [InlineData("john.doe@example.com")]
    [InlineData("  john.doe@example.com  ")]
    [InlineData("JOHN.DOE@EXAMPLE.COM")]
    [InlineData("  JOHN.DOE@EXAMPLE.COM  ")]
    public void ChangeEmail_ShouldNotUpdateCustomer_WhenNormalizedEmailIsSame(string email)
    {
        var customer = CreateCustomer();
        string originalEmail = customer.Email;
        DateTime? updateDate = customer.UpdatedAt;

        customer.ChangeEmail(email);

        Assert.Equal(originalEmail, customer.Email);
        Assert.Equal(updateDate, customer.UpdatedAt);
    }

    [Fact]
    public void ChangeEmail_ShouldPreserveState_WhenInvalidEmailIsProvidedAfterUpdate()
    {
        var customer = CreateCustomer();
        customer.ChangeEmail("john@email.com");
        DateTime? beforeInvalidChange = customer.UpdatedAt;

        Assert.NotNull(beforeInvalidChange);

        var exception = Assert.Throws<ArgumentException>(() => customer.ChangeEmail("   "));

        Assert.Equal("email", exception.ParamName);
        Assert.Equal("john@email.com", customer.Email);
        Assert.Equal(beforeInvalidChange, customer.UpdatedAt);
    }

    [Fact]
    public void ChangeEmail_ShouldPreserveTimestamp_WhenSameEmailIsProvidedAfterUpdate()
    {
        var customer = CreateCustomer();
        customer.ChangeEmail("john@email.com");
        DateTime? beforeSameChange = customer.UpdatedAt;

        Assert.NotNull(beforeSameChange);

        customer.ChangeEmail("  john@email.com  ");

        Assert.Equal("john@email.com", customer.Email);
        Assert.Equal(beforeSameChange, customer.UpdatedAt);
    }

    [Fact]
    public void ChangeEmail_ShouldUpdateEmail_WhenCustomerIsInactive()
    {
        var customer = CreateCustomer();
        customer.Deactivate();

        DateTime beforeChange = DateTime.UtcNow;

        customer.ChangeEmail("jane@email.com");

        DateTime afterChange = DateTime.UtcNow;

        Assert.Equal("jane@email.com", customer.Email);
        Assert.NotNull(customer.UpdatedAt);
        Assert.InRange(customer.UpdatedAt.Value, beforeChange, afterChange);
        Assert.Equal(DateTimeKind.Utc, customer.UpdatedAt.Value.Kind);
        Assert.False(customer.IsActive);
    }

    [Theory]
    [InlineData("123-456-7890")]
    [InlineData("  123-456-7890  ")]
    public void ChangePhone_ShouldUpdatePhone_WhenValidPhoneIsProvided(string phone)
    {
        var customer = CreateCustomer();
        DateTime beforeChange = DateTime.UtcNow;
        customer.ChangePhone(phone);

        DateTime afterChange = DateTime.UtcNow;

        Assert.Equal("123-456-7890", customer.Phone);
        Assert.NotNull(customer.UpdatedAt);
        Assert.InRange(customer.UpdatedAt.Value, beforeChange, afterChange);
        Assert.Equal(DateTimeKind.Utc, customer.UpdatedAt.Value.Kind);
    }

    [Theory]
    [InlineData("123-456-7890")]
    [InlineData("  123-456-7890  ")]
    [InlineData("  123-456-7890")]
    [InlineData("123-456-7890  ")]
    public void ChangePhone_ShouldNotUpdateCustomer_WhenNormalizedPhoneIsSame(string phone)
    {
        var customer = CreateCustomer(phone: "123-456-7890");
        string? originalPhone = customer.Phone;
        DateTime? updateDate = customer.UpdatedAt;

        customer.ChangePhone(phone);

        Assert.Equal(originalPhone, customer.Phone);
        Assert.Equal(updateDate, customer.UpdatedAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ChangePhone_ShouldRemovePhone_WhenPhoneIsNullOrWhiteSpace(string? phone)
    {
       
        var customer = CreateCustomer(phone: "123-456-7890");
        DateTime beforeChange = DateTime.UtcNow;

        customer.ChangePhone(phone);

        DateTime afterChange = DateTime.UtcNow;

        Assert.Null(customer.Phone);
        Assert.NotNull(customer.UpdatedAt);
        Assert.InRange(customer.UpdatedAt.Value, beforeChange, afterChange);
        Assert.Equal(DateTimeKind.Utc, customer.UpdatedAt.Value.Kind);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ChangePhone_ShouldNotUpdateCustomer_WhenPhoneIsAlreadyNull(string? phone)
    {
        var customer = CreateCustomer();
        DateTime? updateDate = customer.UpdatedAt;

        customer.ChangePhone(phone);

        Assert.Null(customer.Phone);
        Assert.Equal(updateDate, customer.UpdatedAt);
    }

    [Fact]
    public void ChangePhone_ShouldPreserveTimestamp_WhenSamePhoneIsProvidedAfterUpdate()
    {
        var customer = CreateCustomer();
        customer.ChangePhone("123-456-7890");
        DateTime? beforeSameChange = customer.UpdatedAt;

        Assert.NotNull(beforeSameChange);

        customer.ChangePhone("  123-456-7890  ");

        Assert.Equal("123-456-7890", customer.Phone);
        Assert.Equal(beforeSameChange, customer.UpdatedAt);
    }

    [Fact]
    public void ChangePhone_ShouldUpdatePhone_WhenCustomerIsInactive()
    {
        var customer = CreateCustomer();
        
        customer.Deactivate();
        
        DateTime beforeChange = DateTime.UtcNow;
        
        customer.ChangePhone("987-654-3210");
        
        DateTime afterChange = DateTime.UtcNow;
        
        Assert.Equal("987-654-3210", customer.Phone);
        Assert.NotNull(customer.UpdatedAt);
        Assert.InRange(customer.UpdatedAt.Value, beforeChange, afterChange);
        Assert.Equal(DateTimeKind.Utc, customer.UpdatedAt.Value.Kind);
        Assert.False(customer.IsActive);
    }

    [Fact]
    public void Activate_ShouldActivateCustomer_WhenCustomerIsInactive()
    {
        var customer = CreateCustomer();
        customer.Deactivate();
        DateTime beforeActivation = DateTime.UtcNow;

        Assert.False(customer.IsActive);

        customer.Activate();

        DateTime afterActivation = DateTime.UtcNow;

        Assert.True(customer.IsActive);
        Assert.NotNull(customer.UpdatedAt);
        Assert.InRange(customer.UpdatedAt.Value, beforeActivation, afterActivation);
        Assert.Equal(DateTimeKind.Utc, customer.UpdatedAt.Value.Kind);
    }

    [Fact]
    public void Activate_ShouldNotUpdateCustomer_WhenCustomerIsAlreadyActive()
    {
        var customer = CreateCustomer();
        DateTime? updateDate = customer.UpdatedAt;

        customer.Activate();
        
        Assert.True(customer.IsActive);
        Assert.Equal(updateDate, customer.UpdatedAt);
    }

    [Fact]
    public void Deactivate_ShouldDeactivateCustomer_WhenCustomerIsActive()
    {
        var customer = CreateCustomer();
        DateTime beforeDeactivation = DateTime.UtcNow;
       
        Assert.True(customer.IsActive);
        
        customer.Deactivate();
        
        DateTime afterDeactivation = DateTime.UtcNow;
        
        Assert.False(customer.IsActive);
        Assert.NotNull(customer.UpdatedAt);
        Assert.InRange(customer.UpdatedAt.Value, beforeDeactivation, afterDeactivation);
        Assert.Equal(DateTimeKind.Utc, customer.UpdatedAt.Value.Kind);
    }

    [Fact]
    public void Deactivate_ShouldNotUpdateCustomer_WhenCustomerIsAlreadyInactive()
    {
        var customer = CreateCustomer();

        customer.Deactivate();
        
        DateTime? updateDate = customer.UpdatedAt;

        Assert.False(customer.IsActive);
        Assert.NotNull(updateDate);

        customer.Deactivate();
        
        Assert.False(customer.IsActive);
        Assert.Equal(updateDate, customer.UpdatedAt);

    }
}
