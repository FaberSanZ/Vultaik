using System;
using System.Collections.Generic;
using System.Text;

namespace Vultaik
{
    public abstract class UIElement
    {
        private readonly List<UIElement> _children = new();

        public UIElement Parent{ get; set; }

        public IReadOnlyList<UIElement> Children => _children;

        public bool IsVisible { get; set; } = true;
        public bool IsEnabled { get; set; } = true;

        public UIElement() { }

        public void AddChild(UIElement child)
        {
            if (child.Parent != null)
                throw new InvalidOperationException("Child already has a parent.");

            for(UIElement? element = this; element != null; element = element.Parent)
            {
                if (element == child)
                    throw new InvalidOperationException("Cannot add a child that is an ancestor of this element.");
            }

            child.Parent = this;
            _children.Add(child);
        }


        public void RemoveChild(UIElement child)
        {
            if (_children.Remove(child))
                child.Parent = null;
        }
    }
}
