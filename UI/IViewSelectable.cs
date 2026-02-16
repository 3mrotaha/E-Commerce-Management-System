using System;
using System.Collections.Generic;
using System.Text;

namespace UI
{
    public interface IViewSelectable : IEquatable<IViewSelectable>
    {
        public event Action<IViewSelectable>? ViewClicked;
        public bool IsSelected();
        public void UnselectView();
    }
}
