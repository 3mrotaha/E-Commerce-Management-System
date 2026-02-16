using System;
using System.Collections.Generic;
using System.Text;

namespace UI
{
    public interface INavigatable
    {
        public event Action<UserControl>? NavigationRequested;
    }
}
