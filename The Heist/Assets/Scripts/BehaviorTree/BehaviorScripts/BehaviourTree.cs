using System.Text;
using UnityEngine;

public class BehaviourTree : Node
{
    readonly IPolicy policy;

    public BehaviourState currentState = BehaviourState.END; // Initialize to a default state.

    public BehaviourState CurrentState
    {
        get { return currentState; }
        private set { currentState = value; } // Encapsulate setter for potential future logic.
    }

    public BehaviourTree(string name, IPolicy policy = null) : base(name)
    {
        this.policy = policy ?? Policies.RunForever;
    }

    public override Status Process()
    {
        Status status = children[currentChild].Process();
        if (policy.ShouldReturn(status))
        {
            return status;
        }

        currentChild = (currentChild + 1) % children.Count;
        return Status.Running;
    }

    public void PrintTree()
    {
        StringBuilder sb = new StringBuilder();
        PrintNode(this, 0, sb);
        Debug.Log(sb.ToString());
    }

    static void PrintNode(Node node, int indentLevel, StringBuilder sb)
    {
        sb.Append(' ', indentLevel * 2).AppendLine(node.name);
        foreach (Node child in node.children)
        {
            PrintNode(child, indentLevel + 1, sb);
        }
    }
}