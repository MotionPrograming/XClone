namespace XClone.Domain.Entities;

public class User
{
    private Guid _id;
    private string _firstName;
    private string _lastName;
    private string _email;

    public User()
    {
        _id = Guid.NewGuid();
        _firstName = string.Empty;
        _lastName = string.Empty;
        _email = string.Empty;
    }

    public Guid Id
    {
        get { return _id; }
    }

    public string FirstName
    {
        get { return _firstName; }
        set { _firstName = value; }
    }

    public string LastName
    {
        get { return _lastName; }
        set { _lastName = value; }
    }

    public string Email
    {
        get { return _email; }
        set { _email = value; }
    }
}