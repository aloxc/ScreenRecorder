using System.Windows;
using Notifications.Wpf;

namespace ScreenRecorder.Notifications
{
    class CustomTemplateSelector : NotificationTemplateSelector
    {
        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is string)
            {
                return (container as FrameworkElement)?.FindResource("RedStringTemplate") as DataTemplate;
            }

            

            return base.SelectTemplate(item, container);
        }
    }
}
