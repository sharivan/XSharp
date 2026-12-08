# Apply only the reviewed adapter change; canonicalize line endings for matching
# so both Windows PowerShell and PowerShell7 recognize an already-patched file.
function Set-XSharpSdlAdapterSource {
    param([Parameter(Mandatory=$true)][string]$Path)
$text = [IO.File]::ReadAllText($Path).Replace("`r`n", "`n")
$old = 'result = IDXGIFactory2_EnumAdapters(data->dxgiFactory, 0, &data->dxgiAdapter);'
$replacement = @'
/* XSharp: the managed host resolves a physical DXGI adapter at startup.
       Keep upstream's index-zero default when no preference was supplied. */
    const char *xsharpAdapter = SDL_GetHint("XSHARP_D3D11_ADAPTER");
    const int xsharpAdapterIndex = xsharpAdapter ? SDL_atoi(xsharpAdapter) : 0;
    result = IDXGIFactory2_EnumAdapters(data->dxgiFactory, xsharpAdapterIndex, &data->dxgiAdapter);
    if (SUCCEEDED(result)) {
        SDL_SetHint("XSHARP_D3D11_ADAPTER_ACTIVE", xsharpAdapter ? xsharpAdapter : "0");
    }
'@
$replacement = $replacement.Replace("`r`n", "`n")
if ($text.Contains($old)) { [IO.File]::WriteAllText($Path, $text.Replace($old, $replacement), [Text.UTF8Encoding]::new($false)) }
elseif (-not $text.Contains($replacement)) { throw 'Unexpected SDL adapter-selection source; refusing an unreviewed patch.' }
}
