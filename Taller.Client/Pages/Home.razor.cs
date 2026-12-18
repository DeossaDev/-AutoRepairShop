/*
 * Lógica de la pantalla de inicio (Home.razor).
 * Solo carga el módulo JS de la página (Home.razor.js) y lo libera al salir.
 */
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Taller.Client.Pages;

public partial class Home : IAsyncDisposable
{
    [Inject]
    private IJSRuntime JS { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private IJSObjectReference? modulo;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender) return;

        modulo = await JS.InvokeAsync<IJSObjectReference>("import", "./Pages/Home.razor.js");
        await modulo.InvokeVoidAsync("activar");
    }

    public async ValueTask DisposeAsync()
    {
        if (modulo is null) return;

        await modulo.InvokeVoidAsync("desactivar");
        await modulo.DisposeAsync();
    }

    private void GoToHomeMotorBike()
    {
        Navigation.NavigateTo("motorbike/home");
    }
}
