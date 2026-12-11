using AAPTForNet.Models;
using APKInstaller.Helpers;
using Windows.ApplicationModel.Resources;
using Windows.UI.Core;

namespace APKInstaller.ViewModels.ToolsPages
{
    public sealed partial class InformationViewModel : ViewModelBase
    {
        private readonly ResourceLoader _loader = ResourceLoader.GetForViewIndependentUse("InfosPage");

        public string TitleFormat => _loader.GetString("TitleFormat");
        public string FeaturesHeaderFormat => _loader.GetString("FeaturesHeaderFormat");
        public string PermissionsHeaderFormat => _loader.GetString("PermissionsHeaderFormat");
        public string DependenciesHeaderFormat => _loader.GetString("DependenciesHeaderFormat");

        public ApkInfo ApkInfo
        {
            get;
            set
            {
                if (field != value)
                {
                    field = value;
                    UpdateInfos(value);
                    RaisePropertyChangedEvent();
                }
            }
        }

        public string Features { get; set => SetProperty(ref field, value); }
        public string Permissions { get; set => SetProperty(ref field, value); }
        public string AppLocaleName { get; set => SetProperty(ref field, value); }

        public InformationViewModel(ApkInfo info, CoreDispatcher dispatcher) : base(dispatcher) => ApkInfo = info ?? new ApkInfo();

        private void UpdateInfos(ApkInfo value)
        {
            Features = string.Join('\n', value.Features);
            Permissions = string.Join('\n', value.Permissions);
            AppLocaleName = value.GetLocaleLabel();
        }
    }
}
