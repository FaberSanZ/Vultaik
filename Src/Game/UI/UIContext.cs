using System;
using System.Collections.Generic;
using System.Text;
using System.Numerics;

namespace Vultaik
{
    public sealed class UIContext
    {
        public Panel Root { get; set; } = new();

        public void Render(UIRenderer renderer, Vector2 viewportSize)
        {

            Root.Size = viewportSize;

            renderer.Begin(viewportSize);
            Root.Render(renderer, Vector2.Zero);
        }
    }
}
