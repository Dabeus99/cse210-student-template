namespace Sandbox.Encapsulation;

public class Customer
{
    private string _name;
    private Address _address;

    public Customer(string name, Address address)
    {
        _name = name; 
        _address = address; 
    }

    public string GetName()
    {
        return _name;
    }

    public bool LivesInUsa()
    {
        return _address.IsInUsa();
    }

    public string GetFullAddress()
    {
        return _address.GetfullAddress();
    }
}
