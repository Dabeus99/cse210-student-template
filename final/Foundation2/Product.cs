using System.Collections.Specialized;

namespace Sandbox.Encapsulation;

public class Product
{
private string _name;
private string _productId;
private double _pricePerUnit;
private int _quantity; //quanity of each product



public Product(string name, string productId, double _pricePerUnitunit, int quantity) 
{
_name = name;  
_productId = productId;
_pricePerUnit = _pricePerUnitunit;
_quantity = quantity;
}

public string GetName()
    {
        return _name;
    }

public string GetProductId()
    {
        return _productId;
    }

public double GetTotalCost()
    {
        return _pricePerUnit * _quantity;
    }

}
