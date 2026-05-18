namespace Lab3;

public interface IRenderer
{
    string Render(string shapeName);
}

public abstract class Shape
{
    protected Shape(IRenderer renderer)
    {
        Renderer = renderer;
    }

    protected IRenderer Renderer { get; }

    public abstract string Name { get; }

    public virtual void Draw()
    {
        Console.WriteLine(Renderer.Render(Name));
    }
}

public sealed class Circle : Shape
{
    public Circle(IRenderer renderer) : base(renderer)
    {
    }

    public override string Name => "Circle";
}

public sealed class Square : Shape
{
    public Square(IRenderer renderer) : base(renderer)
    {
    }

    public override string Name => "Square";
}

public sealed class Triangle : Shape
{
    public Triangle(IRenderer renderer) : base(renderer)
    {
    }

    public override string Name => "Triangle";
}

public sealed class VectorRenderer : IRenderer
{
    public string Render(string shapeName)
    {
        return $"Drawing {shapeName} as vector graphics";
    }
}

public sealed class RasterRenderer : IRenderer
{
    public string Render(string shapeName)
    {
        return $"Drawing {shapeName} as pixels";
    }
}