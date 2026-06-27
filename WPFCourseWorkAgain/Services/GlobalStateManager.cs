using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Добавьте в WPFCourseWorkAgain.Services новый класс
namespace WPFCourseWorkAgain.Services
{
    public class GlobalStateManager
    {
        private static GlobalStateManager _instance;
        private static readonly object _lock = new object();

        public event EventHandler DataUpdated;

        public static GlobalStateManager Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new GlobalStateManager();
                    }
                    return _instance;
                }
            }
        }

        private GlobalStateManager() { }

        public void NotifyDataUpdated()
        {
            DataUpdated?.Invoke(this, EventArgs.Empty);
        }
    }
}