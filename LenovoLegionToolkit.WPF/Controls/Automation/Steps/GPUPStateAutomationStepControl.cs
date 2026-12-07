using LenovoLegionToolkit.Lib.Automation;
using LenovoLegionToolkit.Lib.Automation.Steps;
using LenovoLegionToolkit.WPF.Resources;
using Wpf.Ui.Common;

namespace LenovoLegionToolkit.WPF.Controls.Automation.Steps;

public class GPUPStateAutomationStepControl : AbstractComboBoxAutomationStepCardControl<GPUPStateAutomationStepState>
{
    public GPUPStateAutomationStepControl(GPUPStateAutomationStep step) : base(step)
    {
        Icon = SymbolRegular.DeveloperBoard24;
        Title = Resource.GPUPStateAutomationStepControl_Title;
        Subtitle = Resource.GPUPStateAutomationStepControl_Message;
    }

    protected override string ComboBoxItemDisplayName(GPUPStateAutomationStepState value) => value switch
    {
        GPUPStateAutomationStepState.P0Max => $"P0 · {Resource.DiscreteGPUControl_PStatePinMax}",
        GPUPStateAutomationStepState.P0NoPin => $"P0 · {Resource.DiscreteGPUControl_PStatePinNone}",
        _ => Resource.DiscreteGPUControl_PStateAuto
    };
}
