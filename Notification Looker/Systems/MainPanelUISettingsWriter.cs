using Colossal.UI.Binding;
using NotificationLooker.Settings;

namespace NotificationLooker.Systems
{
    internal class MainPanelUISettingsWriter : IWriter<NotificationLookerSetting>
    {
        public void Write(IJsonWriter writer, NotificationLookerSetting value)
        {
            writer.TypeBegin("mainPanelUISettings");

            writer.PropertyName("mainPanelShow");
            writer.Write(value.MainPanelShow);

            writer.PropertyName("mainPanelX");
            writer.Write(value.MainPanelX);

            writer.PropertyName("mainPanelY");
            writer.Write(value.MainPanelY);

            writer.PropertyName("mainButtonX");
            writer.Write(value.MainButtonX);

            writer.PropertyName("mainButtonY");
            writer.Write(value.MainButtonY);

            writer.TypeEnd();
        }
    }
}