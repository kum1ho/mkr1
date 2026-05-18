namespace Lab3;

public interface ILightNodeVisitor
{
    void VisitText(LightTextNode text);

    void VisitElement(LightElementNode element);

    void VisitPlainElement(PlainLightElementNode element);
}

public abstract class LightNodeVisitor : ILightNodeVisitor
{
    public virtual void VisitText(LightTextNode text)
    {
    }

    public virtual void VisitElement(LightElementNode element)
    {
        foreach (var child in element.Children)
        {
            child.Accept(this);
        }
    }

    public virtual void VisitPlainElement(PlainLightElementNode element)
    {
        foreach (var child in element.Children)
        {
            child.Accept(this);
        }
    }
}

public sealed class ElementStatisticsVisitor : LightNodeVisitor
{
    private readonly Dictionary<string, int> tagCounts = new(StringComparer.OrdinalIgnoreCase);

    public int ElementCount { get; private set; }

    public int TextNodeCount { get; private set; }

    public int TextLength { get; private set; }

    public IReadOnlyDictionary<string, int> TagCounts => tagCounts;

    public override void VisitText(LightTextNode text)
    {
        TextNodeCount++;
        TextLength += text.Text.Length;
    }

    public override void VisitElement(LightElementNode element)
    {
        ElementCount++;
        CountTag(element.TagName);
        base.VisitElement(element);
    }

    public override void VisitPlainElement(PlainLightElementNode element)
    {
        ElementCount++;
        CountTag(element.TagName);
        base.VisitPlainElement(element);
    }

    private void CountTag(string tagName)
    {
        if (tagCounts.TryGetValue(tagName, out var count))
        {
            tagCounts[tagName] = count + 1;
            return;
        }

        tagCounts[tagName] = 1;
    }
}

public static class LightNodeTraversals
{
    public static IEnumerable<LightNode> DepthFirst(LightNode root)
    {
        if (root == null)
        {
            yield break;
        }

        var stack = new Stack<LightNode>();
        stack.Push(root);

        while (stack.Count > 0)
        {
            var node = stack.Pop();
            yield return node;

            var children = node.Children;
            for (var index = children.Count - 1; index >= 0; index--)
            {
                stack.Push(children[index]);
            }
        }
    }

    public static IEnumerable<LightNode> BreadthFirst(LightNode root)
    {
        if (root == null)
        {
            yield break;
        }

        var queue = new Queue<LightNode>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var node = queue.Dequeue();
            yield return node;

            foreach (var child in node.Children)
            {
                queue.Enqueue(child);
            }
        }
    }
}

public interface ILightCommand
{
    void Execute();

    void Undo();
}

public sealed class LightCommandInvoker
{
    private readonly Stack<ILightCommand> history = new();

    public void Execute(ILightCommand command)
    {
        command.Execute();
        history.Push(command);
    }

    public bool UndoLast()
    {
        if (history.Count == 0)
        {
            return false;
        }

        var command = history.Pop();
        command.Undo();
        return true;
    }
}

public sealed class AddClassCommand : ILightCommand
{
    private readonly LightElementNode element;
    private readonly string cssClass;

    public AddClassCommand(LightElementNode element, string cssClass)
    {
        this.element = element;
        this.cssClass = cssClass;
    }

    public void Execute()
    {
        element.AddClass(cssClass);
    }

    public void Undo()
    {
        element.RemoveClass(cssClass);
    }
}

public sealed class AddChildCommand : ILightCommand
{
    private readonly LightElementNode element;
    private readonly LightNode child;

    public AddChildCommand(LightElementNode element, LightNode child)
    {
        this.element = element;
        this.child = child;
    }

    public void Execute()
    {
        element.AddChild(child);
    }

    public void Undo()
    {
        element.RemoveChild(child);
    }
}

public sealed class RemoveChildCommand : ILightCommand
{
    private readonly LightElementNode element;
    private readonly LightNode child;

    public RemoveChildCommand(LightElementNode element, LightNode child)
    {
        this.element = element;
        this.child = child;
    }

    public void Execute()
    {
        element.RemoveChild(child);
    }

    public void Undo()
    {
        element.AddChild(child);
    }
}

public sealed class ApplyStylesCommand : ILightCommand
{
    private readonly LightElementNode element;
    private readonly IReadOnlyDictionary<string, string> styles;
    private readonly Dictionary<string, string> previous = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> added = new(StringComparer.OrdinalIgnoreCase);

    public ApplyStylesCommand(LightElementNode element, IReadOnlyDictionary<string, string> styles)
    {
        this.element = element;
        this.styles = styles;
    }

    public void Execute()
    {
        foreach (var (key, value) in styles)
        {
            if (element.InlineStyles.TryGetValue(key, out var existing))
            {
                previous[key] = existing;
            }
            else
            {
                added.Add(key);
            }
        }

        element.ApplyStyles(styles);
    }

    public void Undo()
    {
        foreach (var key in added)
        {
            element.RemoveStyle(key);
        }

        if (previous.Count > 0)
        {
            element.ApplyStyles(previous);
        }
    }
}

public interface IRenderState
{
    string Render(LightElementNode node);
}

public sealed class VisibleRenderState : IRenderState
{
    public string Render(LightElementNode node)
    {
        return node.RenderDefault();
    }
}

public sealed class HiddenRenderState : IRenderState
{
    public string Render(LightElementNode node)
    {
        return string.Empty;
    }
}

public sealed class CommentRenderState : IRenderState
{
    public string Render(LightElementNode node)
    {
        return $"<!-- {node.TagName} is hidden -->";
    }
}

public sealed class LifecycleAwareElementNode : LightElementNode
{
    private readonly List<string> events = new();

    public LifecycleAwareElementNode(string tagName, LightElementDisplayType displayType, LightElementClosingType closingType)
        : base(tagName, displayType, closingType)
    {
    }

    public IReadOnlyList<string> Events => events;

    protected override void OnCreated()
    {
        events.Add($"OnCreated: <{TagName}>");
    }

    protected override void OnInserted(LightNode child)
    {
        events.Add($"OnInserted: {DescribeNode(child)} into <{TagName}>");
    }

    protected override void OnRemoved(LightNode child)
    {
        events.Add($"OnRemoved: {DescribeNode(child)} from <{TagName}>");
    }

    protected override void OnStylesApplied()
    {
        events.Add($"OnStylesApplied: <{TagName}>");
    }

    protected override void OnClassListApplied()
    {
        events.Add($"OnClassListApplied: <{TagName}>");
    }

    protected override void OnTextRendered(string text)
    {
        events.Add($"OnTextRendered: <{TagName}> = {text}");
    }

    private static string DescribeNode(LightNode node)
    {
        return node switch
        {
            LightElementNode element => $"<{element.TagName}>",
            LightTextNode text => $"Text({text.Text})",
            _ => node.GetType().Name
        };
    }
}
