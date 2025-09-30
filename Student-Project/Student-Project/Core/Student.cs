using System;

public class Student
{
    private string _firstName;
    private string _lastName;
    private string _email;
    private string _phone;

    public Student(string firstName, string lastName, string email, string phone)
    {
        _firstName = firstName;
        _lastName = lastName;
        _email = email;
        _phone = phone;
    }

    // Property Set
    public void SetFirstName(string firstName)
    {
        _firstName = firstName;
    }

    // Property Get
    public string GetFirstName()
    {
        return _firstName;
    }

    // C# Property (بديل عن __declspec(property))
    public string FirstName
    {
        get { return GetFirstName(); }
        set { SetFirstName(value); }
    }

    // Property Set
    public void SetLastName(string lastName)
    {
        _lastName = lastName;
    }

    // Property Get
    public string GetLastName()
    {
        return _lastName;
    }

    // C# Property
    public string LastName
    {
        get { return GetLastName(); }
        set { SetLastName(value); }
    }

    // Property Set
    public void SetEmail(string email)
    {
        _email = email;
    }

    // Property Get
    public string GetEmail()
    {
        return _email;
    }

    // C# Property
    public string Email
    {
        get { return GetEmail(); }
        set { SetEmail(value); }
    }

    // Property Set
    public void SetPhone(string phone)
    {
        _phone = phone;
    }

    // Property Get
    public string GetPhone()
    {
        return _phone;
    }

    // C# Property
    public string Phone
    {
        get { return GetPhone(); }
        set { SetPhone(value); }
    }

    public string FullName
    {
        get { return _firstName + " " + _lastName; }
    }
}