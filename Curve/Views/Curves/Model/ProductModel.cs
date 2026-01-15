namespace CurveCollect.APP.Views.Curves.Model;

public class ProductModel
{
    
    public int Id { get; set; }
    public string Name { get; set; }
    
    public string Code { get; set; }

    public ProductModel(string name)
    {
        Name = name;
    }
    
    public override string ToString()
    {
        return Name;
    }
}