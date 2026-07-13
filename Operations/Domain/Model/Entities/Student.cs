namespace eb12258u20241d958.API.Operations.Domain.Model.Entities;

/// <summary>Student entity within the Operations bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public class Student
{
    /// <summary>Surrogate primary key.</summary>
    public int Id { get; private set; }

    /// <summary>First name of the student.</summary>
    public string FirstName { get; private set; }

    /// <summary>Last name of the student.</summary>
    public string LastName { get; private set; }

    /// <summary>District the student belongs to.</summary>
    public int DistrictId { get; private set; }

    /// <summary>Identifier of the parent of the student.</summary>
    public int ParentId { get; private set; }

    /// <summary>Default constructor for EF Core.</summary>
    public Student()
    {
        FirstName = string.Empty;
        LastName = string.Empty;
    }

    /// <summary>Creates a Student with the given data (used for initial seeding).</summary>
    /// <param name="firstName">The first name.</param>
    /// <param name="lastName">The last name.</param>
    /// <param name="districtId">The district id.</param>
    /// <param name="parentId">The parent id.</param>
    public Student(string firstName, string lastName, int districtId, int parentId)
    {
        FirstName = firstName;
        LastName = lastName;
        DistrictId = districtId;
        ParentId = parentId;
    }
}
