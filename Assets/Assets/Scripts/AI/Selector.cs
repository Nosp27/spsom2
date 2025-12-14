using System;
using Unity.Properties;

namespace Unity.Behavior
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(
        name: "Selector",
        description: "Executes branches in order until one succeeds or all fail.",
        category: "Flow",
        id: "5A1DC0CC-D39E-49D6-A17B-253E33A90C08")]
    internal class SelectorComposite : Composite
    {
        [CreateProperty] int m_CurrentChild;

        /// <inheritdoc cref="OnStart" />
        protected override Status OnStart()
        {
            m_CurrentChild = 0;
            return StartChild(m_CurrentChild);
        }

        /// <inheritdoc cref="OnUpdate" />
        protected override Status OnUpdate()
        {
            var currentChild = Children[m_CurrentChild];
            Status childStatus = currentChild.CurrentStatus;
            if (childStatus == Status.Failure)
            {
                return StartChild(++m_CurrentChild);
            }
            return childStatus == Status.Running ? Status.Waiting : childStatus;
        }

        protected Status StartChild(int childIndex)
        {
            if (m_CurrentChild >= Children.Count)
            {
                return Status.Failure;
            }
            var childStatus = StartNode(Children[childIndex]);
            return childStatus switch
            {
                Status.Failure => childIndex + 1 >= Children.Count ? Status.Failure : Status.Running,
                Status.Running => Status.Waiting,
                _ => childStatus
            };
        }
    }
}