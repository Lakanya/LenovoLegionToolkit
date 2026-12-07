using System;
using System.Threading;
using System.Threading.Tasks;
using LenovoLegionToolkit.Lib.Controllers;
using LenovoLegionToolkit.Lib.Utils;

namespace LenovoLegionToolkit.Lib.Automation.Steps;

public class GPUPStateAutomationStep(GPUPStateAutomationStepState state)
    : IAutomationStep<GPUPStateAutomationStepState>
{
    private readonly GPUController _controller = IoCContainer.Resolve<GPUController>();

    public GPUPStateAutomationStepState State { get; } = state;

    public Task<GPUPStateAutomationStepState[]> GetAllStatesAsync() => Task.FromResult(Enum.GetValues<GPUPStateAutomationStepState>());

    public Task<bool> IsSupportedAsync() => Task.FromResult(_controller.IsSupported());

    public async Task RunAsync(AutomationContext context, AutomationEnvironment environment, CancellationToken token)
    {
        if (!_controller.IsSupported())
            return;

        // The choice is saved like the one made in the discrete GPU window, so the
        // controller applies it again when the GPU wakes up or LLT restarts.
        var result = State switch
        {
            GPUPStateAutomationStepState.P0Max => await _controller.SetPStateAsync(0, PStatePinMode.Max).ConfigureAwait(false),
            GPUPStateAutomationStepState.P0NoPin => await _controller.SetPStateAsync(0, PStatePinMode.None).ConfigureAwait(false),
            _ => await _controller.SetPStateAsync(GPUController.AutoPStateId).ConfigureAwait(false)
        };

        Log.Instance.Trace($"GPU P-State step ran. [state={State}, result={result}]");
    }

    IAutomationStep IAutomationStep.DeepCopy() => new GPUPStateAutomationStep(State);
}
