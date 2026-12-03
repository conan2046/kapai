# Public conditions are maintained once; daily tasks only reference an event ID.
function Convert-EventInteger($Raw,[string]$Name,[long]$Min=0,[long]$Max=2147483647) {
    if([string]$Raw -notmatch '^[0-9]+$'){throw "Expected event integer: $Name=$Raw"}
    $n=[long]$Raw;if($n -lt $Min -or $n -gt $Max){throw "Event integer outside range: $Name=$Raw"};return $n
}
function Get-UnityGlobalEventData([string]$Root) {
    $supported=@(1,2,3,4,5,6,7,8,9,10,11,12,13,14,16,17,18,20,21,25,30,31,32,33,34,35,36,37,38,39,40,41,42,43,44,45,46,47,48,49,50,51,52,54,55,56,57,59,60,1002,1003,1004,1005,1006,1007,1008,1009,1010,1011,1012,1013,1014,1100,1101,1102,1103,1104,1105,1106,1107,1108,1109,1110,1111,1112,1113,1114,1115,1116,1117,1119,1120,1121,1122,1123,1124,1125,1126,1127,1128,1129,1130,1131,1132,1133,1134,1135,1136,1137,1138,1139,1140,1141,1142,1143,1144)
    $events=[Collections.Generic.List[object]]::new();$allIds=@{};$byId=@{};$uiIds=$null;$functionIds=$null
    foreach($r in @(Read-UnityVisualExcelRows (Join-Path $Root 'unitydata/excel/event_config.xlsx') -SheetName event -RejectFormulas)){
        $id=Convert-EventInteger $r.id 'event.id' 1
        if($allIds.ContainsKey($id)){throw "Duplicate event ID $id"};$allIds[$id]=$true
        $enabled=Convert-EventInteger $r.enabled "event $id enabled" 0 1
        if(-not $enabled){continue}
        $e=[ordered]@{id=$id;name=[string]$r.name}
        foreach($k in @('type','num','param1','param2','count_start','cycle')){
            $max=if($k -eq 'param1' -and $e.type -in @(25,1014)){[long]4294967295}else{[long]2147483647}
            $e[$k]=Convert-EventInteger $r[$k] "event $id $k" 0 $max
        }
        $e.enabled=1
        if($e.type -notin $supported -or $e.num -lt 1 -or $e.param2 -ne 0 -and $e.type -notin @(1006,1008,1013,1014) -or ($e.type -eq 1006 -and $e.param2 -gt 5) -or ($e.type -in @(1008,1013,1014) -and $e.param2 -gt 4) -or $e.cycle -gt 1 -or $e.count_start -notin @(1,2,3) -or
            ($e.count_start -eq 1 -and -not ($e.type -in @(20,21,25,30,41,42,45,48,49,1006,1008,1009,1011,1012,1013,1014,1130) -or ($e.type -eq 40 -and $e.num -eq 1))) -or
            ($e.type -eq 1009 -and ($e.num -ne 1 -or $e.param1 -lt 1 -or $e.param1 -gt 65535 -or $e.count_start -ne 1)) -or
            ($e.type -eq 1011 -and ($e.num -ne 1 -or $e.param1 -lt 1)) -or
            ($e.type -eq 1012 -and ($e.num -ne 1 -or $e.count_start -ne 1 -or $e.param1 -lt 1)) -or
            ($e.type -in @(1013,1014) -and ($e.num -ne 1 -or $e.count_start -ne 1 -or $e.param1 -lt 1)) -or
            ($e.type -in @(20,21,41) -and $e.param1 -gt 255) -or
            ($e.type -in @(42,45,48,49) -and $e.param1 -gt 65535) -or
            ($e.type -eq 1130 -and ($e.num -ne 1 -or $e.param1 -ne 0 -or $e.count_start -ne 1)) -or
             (($e.cycle -eq 1) -ne ($e.count_start -eq 3))){throw "Unsupported enabled event contract: $id"}
        if($e.type -eq 1011){
            if($null -eq $uiIds){$uiIds=@{};foreach($ui in @(Read-UnityVisualExcelRows (Join-Path $Root 'unitydata/excel/ui_config.xlsx') -SheetName ui_registry -RejectFormulas)){if([int]$ui.enabled -eq 1 -and [int]$ui.track_first -eq 1){$uiIds[[long]$ui.ui_id]=$true}}}
            if(-not $uiIds.ContainsKey($e.param1)){throw "Unknown UI identity for event $id"}
        }
        if($e.type -eq 1012){
            if($null -eq $functionIds){$functionIds=@{};foreach($f in @(Read-UnityVisualExcelRows (Join-Path $Root 'unitydata/excel/function.xlsx') -SheetName Sheet1 -RejectFormulas)){if([int]$f.steam_enabled -ne 0){$functionIds[[long]$f.function_id]=$true}}}
            if(-not $functionIds.ContainsKey($e.param1)){throw "Unknown function identity for event $id"}
        }
        $events.Add($e);$byId[$id]=$e
    }
    if(-not $events.Count){throw 'Global event table has no enabled conditions.'}
    $tasks=[Collections.Generic.List[object]]::new();$taskIds=@{}
    foreach($r in @(Read-UnityVisualExcelRows (Join-Path $Root 'unitydata/excel/daily.xlsx') -SheetName Sheet1 -RejectFormulas)){
        if($r.Contains('condition')){throw 'daily.condition is retired; maintain event_id.'}
        $id=Convert-EventInteger $r.id 'daily.id' 1 65535
        if($taskIds.ContainsKey($id)){throw "Duplicate task $id"};$taskIds[$id]=$true
        $eid=Convert-EventInteger $r.event_id "daily $id event_id" 1
        if(-not $byId.ContainsKey($eid)){throw "Task $id references missing/disabled event $eid"}
        $t=[ordered]@{id=$id;type=(Convert-EventInteger $r.type "daily $id type");daily=[int]($byId[$eid].cycle -eq 1);
            level=(Convert-EventInteger $r.level "daily $id level");show=(Convert-EventInteger $r.show "daily $id show");des=[string]$r.des;event_id=$eid}
        $raw=[string]$r.reward
        try{$reward=ConvertFrom-Json -InputObject $raw -AsHashtable -NoEnumerate}
        catch{$reward=ConvertFrom-Json -InputObject ('['+$raw+']') -AsHashtable -NoEnumerate}
        if($reward -isnot [array]){throw "Invalid reward array task $id"}
        if($reward.Count -and $reward[0] -isnot [Collections.IList]){$reward=,@($reward)}
        foreach($a in $reward){
            if($a.Count -ne 3){throw "Invalid reward tuple task $id"}
            foreach($n in $a){if($n -isnot [int] -and $n -isnot [long] -or $n -lt 0){throw "Invalid reward value task $id"}}
        }
        $t.reward=$reward;$t.jump=Convert-EventInteger $r.jump "daily $id jump"
        $tasks.Add($t)
    }
    if(-not $tasks.Count){throw 'Daily task source is empty.'}
    foreach($t in $tasks){if($t.show -gt 0 -and -not $taskIds.ContainsKey($t.show)){throw "Unknown task predecessor $($t.show)"}}
    foreach($e in $events){if($e.type -eq 1009 -and -not $taskIds.ContainsKey($e.param1)){throw "Unknown completed-task target $($e.param1)"}}
    $taskById=@{};foreach($t in $tasks){$taskById[[long]$t.id]=$t}
    foreach($t in $tasks){
        $seen=@{};$cursor=[long]$t.id
        while($true){
            if($seen.ContainsKey($cursor)){throw "Cyclic completed-task condition at task $cursor"}
            $seen[$cursor]=$true;$condition=$byId[[long]$taskById[$cursor].event_id]
            if($condition.type -ne 1009){break}
            $cursor=[long]$condition.param1
        }
    }
    return @{events=$events.ToArray();tasks=$tasks.ToArray()}
}
function Add-UnityGlobalEventWrites($Data) {
    foreach($entry in @(@('event',$Data.events),@('daily',$Data.tasks))){
        $name=$entry[0]+'.json';$content=(Json @($entry[1]))+"`n"
        if($Mode -in @('Server','Both')){
            Add-Write ('unitydata/export/server/generated/json_server/'+$name) $content $null
            if($ApplyRuntime){Add-Write ('unityserver/config/json/'+$name) $content $null}
        }
        if($Mode -in @('Client','Both')){
            Add-Write ('unitydata/export/client/source/Configs/'+$name) $content $null
            if($ApplyRuntime){Add-Write ('unityclient/Assets/Resources/ProjectXData/Configs/'+$name) $content $null}
        }
    }
    if($Mode -in @('Client','Both')){
        # Deprecated presentation snapshot remains a generated ID-only projection,
        # preserving its GUID while eliminating its independent condition arrays.
        $projection=@(foreach($t in $Data.tasks){[ordered]@{id=$t.id;type=$t.type;daily=$t.daily;show=$t.show;des=$t.des;event_id=$t.event_id;jump=$t.jump}})
        $content=(Json @{items=$projection})+"`n"
        Add-Write 'unitydata/export/client/source/Tasks/daily_tasks.json' $content $null
        if($ApplyRuntime){Add-Write 'unityclient/Assets/Resources/ProjectXData/Tasks/daily_tasks.json' $content $null}
    }
}
