using System.Text;

namespace Lab3;

public static class Program
{
    public static void Main()
    {
        Console.WriteLine("=== Task 1: Adapter ===");
        RunAdapterDemo();
        Console.WriteLine();

        Console.WriteLine("=== Task 2: Decorator ===");
        RunDecoratorDemo();
        Console.WriteLine();

        Console.WriteLine("=== Task 3: Bridge ===");
        RunBridgeDemo();
        Console.WriteLine();

        Console.WriteLine("=== Task 4: Proxy ===");
        RunProxyDemo();
        Console.WriteLine();

        Console.WriteLine("=== Task 5: Composite / LightHTML ===");
        RunCompositeDemo();
        Console.WriteLine();

        Console.WriteLine("=== Task 6: Flyweight ===");
        RunFlyweightDemo();

        Console.WriteLine();
        Console.WriteLine("=== MCR1: Behavioral patterns for LightHTML ===");
        RunBehavioralPatternsDemo();
    }

    private static void RunAdapterDemo()
    {
        var logger = new Logger();
        logger.Log("Console logger is ready.");
        logger.Warn("This is a warning in orange.");
        logger.Error("This is an error in red.");

        var logFilePath = Path.Combine(Path.GetTempPath(), "lab3-file-logger.txt");
        if (File.Exists(logFilePath))
        {
            File.Delete(logFilePath);
        }

        IAppLogger fileLogger = new FileLoggerAdapter(new FileWriter(logFilePath));
        fileLogger.Log("Adapter created a file logger.");
        fileLogger.Warn("Warnings also go to the file.");
        fileLogger.Error("Errors are recorded as well.");

        Console.WriteLine($"File logger output: {logFilePath}");
        Console.WriteLine(File.ReadAllText(logFilePath).TrimEnd());
    }

    private static void RunDecoratorDemo()
    {
        IHero hero = new Warrior("Ragnar");
        hero = new WeaponDecorator(hero, "Steel Sword", 8);
        hero = new ArmorDecorator(hero, "Knight Armor", 5);
        hero = new ArtifactDecorator(hero, "Ring of Strength", 4, 1);
        hero = new WeaponDecorator(hero, "Dagger", 2);

        Console.WriteLine(hero.Description());
        Console.WriteLine($"Attack: {hero.Attack}");
        Console.WriteLine($"Defense: {hero.Defense}");
    }

    private static void RunBridgeDemo()
    {
        Shape[] shapes =
        {
            new Circle(new VectorRenderer()),
            new Circle(new RasterRenderer()),
            new Square(new VectorRenderer()),
            new Square(new RasterRenderer()),
            new Triangle(new VectorRenderer()),
            new Triangle(new RasterRenderer())
        };

        foreach (var shape in shapes)
        {
            shape.Draw();
        }
    }

    private static void RunProxyDemo()
    {
        var bookPath = GetWorkspaceFilePath("data", "book.txt");
        var secretPath = GetWorkspaceFilePath("data", "secret.txt");

        ITextReader checker = new SmartTextChecker(new SmartTextReader());
        var checkedBook = checker.ReadFile(bookPath);
        Console.WriteLine($"Preview characters in first row: {new string(checkedBook[0])}");

        ITextReader locker = new SmartTextReaderLocker(new SmartTextReader(), @"secret\.txt$");
        locker.ReadFile(secretPath);
    }

    private static void RunCompositeDemo()
    {
        var bookLines = ReadBookLines();
        var tree = DocumentBuilder.BuildFlyweightTree(bookLines);

        Console.WriteLine($"Root tag: {tree.TagName}");
        Console.WriteLine($"Child count: {tree.ChildCount}");
        Console.WriteLine("outerHTML:");
        Console.WriteLine(tree.OuterHtml());
        Console.WriteLine("innerHTML:");
        Console.WriteLine(tree.InnerHtml());
    }

    private static void RunFlyweightDemo()
    {
        var bookLines = ReadBookLines();
        var memoryLines = CreateLargeBookLines(bookLines, 500);

        var plainMeasure = DocumentBuilder.MeasurePlainTree(memoryLines);
        var flyweightMeasure = DocumentBuilder.MeasureFlyweightTree(memoryLines);

        Console.WriteLine($"Plain retained memory: {plainMeasure.RetainedBytes:N0} bytes");
        Console.WriteLine($"Flyweight retained memory: {flyweightMeasure.RetainedBytes:N0} bytes");
        Console.WriteLine($"Saved retained memory: {plainMeasure.RetainedBytes - flyweightMeasure.RetainedBytes:N0} bytes");
    }

    private static void RunBehavioralPatternsDemo()
    {
        var root = new LifecycleAwareElementNode("section", LightElementDisplayType.Block, LightElementClosingType.Paired);
        var header = new LifecycleAwareElementNode("h2", LightElementDisplayType.Block, LightElementClosingType.Paired);
        header.SetText("Behavioral patterns demo");

        var paragraph = new LightElementNode("p", LightElementDisplayType.Block, LightElementClosingType.Paired);
        paragraph.SetText("This paragraph uses commands, state, and visitor patterns.");

        root.AddChild(header);
        root.AddChild(paragraph);

        var invoker = new LightCommandInvoker();
        invoker.Execute(new AddClassCommand(paragraph, "lead"));
        invoker.Execute(new ApplyStylesCommand(paragraph, new Dictionary<string, string>
        {
            ["color"] = "navy",
            ["font-weight"] = "bold"
        }));

        invoker.UndoLast();

        paragraph.SetRenderState(new CommentRenderState());

        var depthCount = 0;
        foreach (var _ in LightNodeTraversals.DepthFirst(root))
        {
            depthCount++;
        }

        var breadthCount = 0;
        foreach (var _ in LightNodeTraversals.BreadthFirst(root))
        {
            breadthCount++;
        }

        Console.WriteLine($"Depth-first nodes: {depthCount}");
        Console.WriteLine($"Breadth-first nodes: {breadthCount}");

        var statsVisitor = new ElementStatisticsVisitor();
        root.Accept(statsVisitor);

        Console.WriteLine($"Elements: {statsVisitor.ElementCount}");
        Console.WriteLine($"Text nodes: {statsVisitor.TextNodeCount}");

        Console.WriteLine("Lifecycle events:");
        foreach (var entry in root.Events)
        {
            Console.WriteLine(entry);
        }

        foreach (var entry in header.Events)
        {
            Console.WriteLine(entry);
        }

        Console.WriteLine("Rendered HTML:");
        Console.WriteLine(root.OuterHtml());
    }

    private static string[] CreateLargeBookLines(IReadOnlyList<string> seedLines, int repeatCount)
    {
        var lines = new List<string>(seedLines.Count * repeatCount);
        lines.Add(seedLines[0]);

        for (var repeatIndex = 0; repeatIndex < repeatCount; repeatIndex++)
        {
            for (var lineIndex = 1; lineIndex < seedLines.Count; lineIndex++)
            {
                lines.Add(seedLines[lineIndex]);
            }
        }

        return lines.ToArray();
    }

    private static string[] ReadBookLines()
    {
        var bookPath = GetWorkspaceFilePath("data", "book.txt");
        if (!File.Exists(bookPath))
        {
            return new[]
            {
                "LightHTML Demo Book",
                "A short chapter",
                "This paragraph explains how a tiny markup tree can still represent a document.",
                "    This line is intentionally indented to become a quotation block.",
                "Another ordinary paragraph that stays longer than twenty characters.",
                "Tiny note",
                "    Another quoted fragment to show repeated structure.",
                "Final paragraph for the sample book layout."
            };
        }

        return File.ReadAllLines(bookPath);
    }

    private static string GetWorkspaceFilePath(params string[] segments)
    {
        return Path.GetFullPath(Path.Combine(segments));
    }
}

public enum LightElementDisplayType
{
    Block,
    Inline
}

public enum LightElementClosingType
{
    Paired,
    SelfClosing
}

public abstract class LightNode
{
    public abstract string OuterHtml();

    public abstract void Accept(ILightNodeVisitor visitor);

    public virtual string InnerHtml()
    {
        return string.Empty;
    }

    public virtual IReadOnlyList<LightNode> Children => Array.Empty<LightNode>();

    protected static string EscapeHtml(string value)
    {
        return value
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;");
    }
}

public sealed class LightTextNode : LightNode
{
    public LightTextNode(string text)
    {
        Text = text;
    }

    public string Text { get; }

    public override string OuterHtml()
    {
        return EscapeHtml(Text);
    }

    public override void Accept(ILightNodeVisitor visitor)
    {
        visitor.VisitText(this);
    }
}

public sealed record ElementMetadata(string TagName, LightElementDisplayType DisplayType, LightElementClosingType ClosingType);

public static class ElementMetadataFlyweightFactory
{
    private static readonly Dictionary<string, ElementMetadata> Cache = new(StringComparer.OrdinalIgnoreCase);

    public static ElementMetadata Get(string tagName, LightElementDisplayType displayType, LightElementClosingType closingType)
    {
        var key = $"{tagName}|{displayType}|{closingType}";
        if (Cache.TryGetValue(key, out var metadata))
        {
            return metadata;
        }

        metadata = new ElementMetadata(tagName, displayType, closingType);
        Cache[key] = metadata;
        return metadata;
    }
}

public class LightElementNode : LightNode
{
    private readonly ElementMetadata metadata;
    private readonly List<string> cssClasses = new();
    private readonly List<LightNode> children = new();
    private readonly Dictionary<string, string> inlineStyles = new(StringComparer.OrdinalIgnoreCase);
    private IRenderState renderState = new VisibleRenderState();

    public LightElementNode(string tagName, LightElementDisplayType displayType, LightElementClosingType closingType)
        : this(ElementMetadataFlyweightFactory.Get(tagName, displayType, closingType))
    {
    }

    private LightElementNode(ElementMetadata metadata)
    {
        this.metadata = metadata;
        OnCreated();
    }

    public string TagName => metadata.TagName;

    public LightElementDisplayType DisplayType => metadata.DisplayType;

    public LightElementClosingType ClosingType => metadata.ClosingType;

    public IReadOnlyList<string> CssClasses => cssClasses;

    public IReadOnlyDictionary<string, string> InlineStyles => inlineStyles;

    public override IReadOnlyList<LightNode> Children => children;

    public int ChildCount => children.Count;

    public void AddClass(string cssClass)
    {
        if (!string.IsNullOrWhiteSpace(cssClass))
        {
            cssClasses.Add(cssClass);
            OnClassListApplied();
        }
    }

    public bool RemoveClass(string cssClass)
    {
        if (string.IsNullOrWhiteSpace(cssClass))
        {
            return false;
        }

        var removed = cssClasses.Remove(cssClass);
        if (removed)
        {
            OnClassListApplied();
        }

        return removed;
    }

    public void ApplyStyles(IReadOnlyDictionary<string, string> styles)
    {
        if (styles == null || styles.Count == 0)
        {
            return;
        }

        foreach (var (key, value) in styles)
        {
            if (!string.IsNullOrWhiteSpace(key))
            {
                inlineStyles[key.Trim()] = value?.Trim() ?? string.Empty;
            }
        }

        OnStylesApplied();
    }

    public bool RemoveStyle(string propertyName)
    {
        if (string.IsNullOrWhiteSpace(propertyName))
        {
            return false;
        }

        var removed = inlineStyles.Remove(propertyName.Trim());
        if (removed)
        {
            OnStylesApplied();
        }

        return removed;
    }

    public void AddChild(LightNode child)
    {
        children.Add(child);
        OnInserted(child);
    }

    public bool RemoveChild(LightNode child)
    {
        var removed = children.Remove(child);
        if (removed)
        {
            OnRemoved(child);
        }

        return removed;
    }

    public void SetText(string text)
    {
        children.Clear();
        children.Add(new LightTextNode(text));
        OnTextRendered(text);
    }

    public void SetRenderState(IRenderState state)
    {
        renderState = state ?? throw new ArgumentNullException(nameof(state));
    }

    public override string InnerHtml()
    {
        var builder = new StringBuilder();
        foreach (var child in children)
        {
            builder.Append(child.OuterHtml());
        }

        return builder.ToString();
    }

    public override string OuterHtml()
    {
        return renderState.Render(this);
    }

    internal string RenderDefault()
    {
        var classAttribute = cssClasses.Count == 0 ? string.Empty : $" class=\"{string.Join(' ', cssClasses)}\"";
        var styleAttribute = inlineStyles.Count == 0
            ? string.Empty
            : $" style=\"{string.Join(';', inlineStyles.Select(style => $"{style.Key}:{style.Value}"))}\"";

        if (ClosingType == LightElementClosingType.SelfClosing)
        {
            return $"<{TagName}{classAttribute}{styleAttribute} />";
        }

        return $"<{TagName}{classAttribute}{styleAttribute}>{InnerHtml()}</{TagName}>";
    }

    public override void Accept(ILightNodeVisitor visitor)
    {
        visitor.VisitElement(this);
    }

    protected virtual void OnCreated()
    {
    }

    protected virtual void OnInserted(LightNode child)
    {
    }

    protected virtual void OnRemoved(LightNode child)
    {
    }

    protected virtual void OnStylesApplied()
    {
    }

    protected virtual void OnClassListApplied()
    {
    }

    protected virtual void OnTextRendered(string text)
    {
    }
}

public sealed class PlainLightElementNode : LightNode
{
    private readonly PlainElementMetadata metadata;
    private readonly List<string> cssClasses = new();
    private readonly List<LightNode> children = new();

    public PlainLightElementNode(PlainElementMetadata metadata)
    {
        this.metadata = metadata;
    }

    public int ChildCount => children.Count;

    public string TagName => metadata.TagName;

    public override IReadOnlyList<LightNode> Children => children;

    public void AddClass(string cssClass)
    {
        if (!string.IsNullOrWhiteSpace(cssClass))
        {
            cssClasses.Add(cssClass);
        }
    }

    public void AddChild(LightNode child)
    {
        children.Add(child);
    }

    public override string InnerHtml()
    {
        var builder = new StringBuilder();
        foreach (var child in children)
        {
            builder.Append(child.OuterHtml());
        }

        return builder.ToString();
    }

    public override string OuterHtml()
    {
        var classAttribute = cssClasses.Count == 0 ? string.Empty : $" class=\"{string.Join(' ', cssClasses)}\"";

        if (metadata.ClosingType == LightElementClosingType.SelfClosing)
        {
            return $"<{metadata.TagName}{classAttribute} />";
        }

        return $"<{metadata.TagName}{classAttribute}>{InnerHtml()}</{metadata.TagName}>";
    }

    public override void Accept(ILightNodeVisitor visitor)
    {
        visitor.VisitPlainElement(this);
    }
}

public sealed record PlainElementMetadata(string TagName, LightElementDisplayType DisplayType, LightElementClosingType ClosingType);

public sealed class DocumentBuilder
{
    public static TreeMeasure MeasurePlainTree(IReadOnlyList<string> lines)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        var baseline = GC.GetTotalMemory(true);
        var allocationStart = GC.GetAllocatedBytesForCurrentThread();

        var root = BuildPlainTree(lines);

        GC.KeepAlive(root);
        var retained = GC.GetTotalMemory(true) - baseline;
        var allocated = GC.GetAllocatedBytesForCurrentThread() - allocationStart;

        return new TreeMeasure(root, retained, allocated);
    }

    public static TreeMeasure MeasureFlyweightTree(IReadOnlyList<string> lines)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        var baseline = GC.GetTotalMemory(true);
        var allocationStart = GC.GetAllocatedBytesForCurrentThread();

        var root = BuildFlyweightTree(lines);

        GC.KeepAlive(root);
        var retained = GC.GetTotalMemory(true) - baseline;
        var allocated = GC.GetAllocatedBytesForCurrentThread() - allocationStart;

        return new TreeMeasure(root, retained, allocated);
    }

    private static PlainLightElementNode BuildPlainTree(IReadOnlyList<string> lines)
    {
        var root = new PlainLightElementNode(new PlainElementMetadata("article", LightElementDisplayType.Block, LightElementClosingType.Paired));

        for (var index = 0; index < lines.Count; index++)
        {
            root.AddChild(CreatePlainNode(lines[index], index == 0));
        }

        return root;
    }

    public static LightElementNode BuildFlyweightTree(IReadOnlyList<string> lines)
    {
        var root = new LightElementNode("article", LightElementDisplayType.Block, LightElementClosingType.Paired);

        for (var index = 0; index < lines.Count; index++)
        {
            root.AddChild(CreateFlyweightNode(lines[index], index == 0));
        }

        return root;
    }

    private static PlainLightElementNode CreatePlainNode(string line, bool isFirstLine)
    {
        var (tagName, displayType, closingType, text) = ClassifyLine(line, isFirstLine);
        var node = new PlainLightElementNode(new PlainElementMetadata(tagName, displayType, closingType));
        node.AddChild(new LightTextNode(text));
        return node;
    }

    private static LightElementNode CreateFlyweightNode(string line, bool isFirstLine)
    {
        var (tagName, displayType, closingType, text) = ClassifyLine(line, isFirstLine);
        var node = new LightElementNode(tagName, displayType, closingType);
        node.AddChild(new LightTextNode(text));
        return node;
    }

    private static (string TagName, LightElementDisplayType DisplayType, LightElementClosingType ClosingType, string Text) ClassifyLine(string line, bool isFirstLine)
    {
        if (isFirstLine)
        {
            return ("h1", LightElementDisplayType.Block, LightElementClosingType.Paired, line.Trim());
        }

        if (line.Length > 0 && char.IsWhiteSpace(line[0]))
        {
            return ("blockquote", LightElementDisplayType.Block, LightElementClosingType.Paired, line.TrimStart());
        }

        if (line.Length < 20)
        {
            return ("h2", LightElementDisplayType.Block, LightElementClosingType.Paired, line.Trim());
        }

        return ("p", LightElementDisplayType.Block, LightElementClosingType.Paired, line.Trim());
    }
}

public sealed record TreeMeasure(LightNode Root, long RetainedBytes, long AllocatedBytes);