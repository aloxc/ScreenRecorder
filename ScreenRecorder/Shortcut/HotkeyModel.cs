using System.Windows.Input;
namespace ScreenRecorder.Shortcut
{
    public class HotkeyModel
    {
        public HotkeyModel(ServiceName ServiceName, System.Windows.Input.Key Key, System.Windows.Input.ModifierKeys Modifiers, bool IsActive, ICommand command,string IconName = null)
        {
            this.ServiceName = ServiceName;
            this.Key = Key;
            this.Modifiers = Modifiers;
            this.IsActive = IsActive;
            Command = command;
            this.IconName = IconName;
        }

        public HotkeyModel() { }

        public bool IsActive { get; set; }
        public ICommand Command { get; }
        public string IconName { get; }
        public ServiceName ServiceName { get; set; }

        public System.Windows.Input.Key Key { get; set; }

        public System.Windows.Input.ModifierKeys Modifiers { get; set; }
    }
}
