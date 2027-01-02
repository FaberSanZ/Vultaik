using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Vultaik
{
    public class Panel : UIElement
    {
        public Vector4 BackgroundColor { get; set; }


        protected override void OnRender(UIRenderer render, Vector2 position)
        {
            // TODO: trasparent background color not rendered correctly
            render.DrawRectangle(position, Size, BackgroundColor);
        }
    }
}
