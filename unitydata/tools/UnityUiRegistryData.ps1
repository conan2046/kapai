function Get-UnityUiRegistryData([string]$Root) {
    $book = Join-Path $Root 'unitydata/excel/ui_config.xlsx'
    $ids = @{}; $keys = @{}; $rows = [Collections.Generic.List[object]]::new()
    foreach ($r in @(Read-UnityVisualExcelRows $book -SheetName 'ui_registry' -RejectFormulas)) {
        $id = Convert-EventInteger $r.ui_id 'ui_registry.ui_id' 1
        $key = ([string]$r.key).Trim()
        $enabled = Convert-EventInteger $r.enabled "ui_registry $id enabled" 0 1
        $tracked = Convert-EventInteger $r.track_first "ui_registry $id track_first" 0 1
        $kind = ([string]$r.kind).Trim()
        $remark = ([string]$r.remark).Trim()
        if ($kind -notin @('页面','非页面','已屏蔽','登录前','未接入') -or -not $remark) { throw "Missing UI classification or reason: $id / $key" }
        if (($kind -eq '页面') -ne [bool]$tracked) { throw "Only classified pages may track first entry: $id / $key" }
        if ($ids.ContainsKey($id) -or [string]::IsNullOrWhiteSpace($key) -or $keys.ContainsKey($key)) { throw "Duplicate or empty UI identity: $id / $key" }
        $reference = Join-Path $Root "unityclient/Assets/Prefabs/Catalog/$key.asset"
        if (-not (Test-Path -LiteralPath $reference)) { throw "UI registry reference not found: $key" }
        $ids[$id] = $true; $keys[$key] = $true
        if (-not $enabled -and $tracked) { throw "Disabled UI cannot track first entry: $id" }
        if ($enabled) { $rows.Add([ordered]@{ui_id=$id;key=$key;name=[string]$r.name;source=[string]$r.source;parent_key=[string]$r.parent_key;enabled=1;track_first=$tracked}) }
    }
    if (-not $rows.Count) { throw 'UI registry is empty.' }
    $catalog = Join-Path $Root 'unityclient/Assets/Prefabs/Catalog/Catalog.asset'
    $catalogText = [IO.File]::ReadAllText($catalog, [Text.Encoding]::UTF8)
    $catalogKeys = [regex]::Matches($catalogText, '(?m)^  - key: ([^\r\n]+)')
    if (-not $catalogKeys.Count) { throw 'UI prefab catalog is empty.' }
    foreach ($match in $catalogKeys) {
        $key = $match.Groups[1].Value.Trim()
        if (-not $keys.ContainsKey($key)) { throw "UI catalog entry has no stable ID: $key" }
    }
    return $rows.ToArray()
}
function Add-UnityUiRegistryWrites($Data) {
    $content = (Json @($Data)) + "`n"
    if ($Mode -in @('Client','Both')) {
        Add-Write 'unitydata/export/client/source/Configs/ui_registry.json' $content $null
        if ($ApplyRuntime) { Add-Write 'unityclient/Assets/Resources/ProjectXData/Configs/ui_registry.json' $content $null }
    }
    if ($Mode -in @('Server','Both')) {
        Add-Write 'unitydata/export/server/generated/json_server/ui_registry.json' $content $null
        if ($ApplyRuntime) { Add-Write 'unityserver/config/json/ui_registry.json' $content $null }
    }
}
