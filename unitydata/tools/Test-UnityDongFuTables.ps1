# Field and reference validation invoked by the existing Unity-owned export chain.
function Test-UnityDongFuTables($Tables, [string]$Root, $ItemRows=$null) {
    $schema = Get-Content (Join-Path $PSScriptRoot 'dongfu-schema.json') -Raw -Encoding UTF8 | ConvertFrom-Json -AsHashtable
    foreach ($definition in $schema.tables) {
        $rows = @($Tables[$definition.name])
        if (-not $rows.Count) { throw "DongFu table has no field example: $($definition.name)" }
        foreach ($row in $rows) {
            $rowId=if($definition.name -eq 'dongfu_material_shop'){$row.item_id}else{$row.id}
            if ($rowId -lt 1 -or $row.enabled -notin @(0,1)) { throw "DongFu invalid id/enabled: $($definition.name)" }
            foreach ($field in $definition.fields) {
                if (-not $row.Contains($field.key)) { throw "DongFu missing field: $($definition.name).$($field.key)" }
                $value = $row[$field.key]
                if ($field.type -eq 'number' -and $value -lt 0) { throw "DongFu negative field: $($field.key)" }
                if ($field.type -eq 'resource-cost' -and $null -ne $value) {
                    if($value -isnot [array] -or $value.Count -ne 2 -or $value[0] -ne 60054 -or "$($value[1])" -notmatch '^\d+$') { throw 'Spirit cost must be [60054,nonnegative quantity] or null.' }
                }
                if ($field.type -eq 'json') {
                    if ($value -isnot [array]) { throw "DongFu expected array: $($field.key)" }
                    if ($field.key -in @('cost_items','outputs','attributes','combat_attributes')) {
                        $ids=@{}
                        foreach ($pair in $value) {
                            if ($pair -isnot [array] -or $pair.Count -ne 2 -or "$($pair[0])" -notmatch '^\d+$' -or "$($pair[1])" -notmatch '^\d+$' -or $pair[0] -lt 1 -or $pair[1] -lt 1 -or $ids.ContainsKey([string]$pair[0])) {
                                throw "DongFu invalid/duplicate resource or attribute pair: $($field.key)"
                            }
                            $ids[[string]$pair[0]]=$true
                        }
                    } else {
                        $seen=@{}
                        foreach ($id in $value) {
                            $minimum=if($definition.name -eq 'dongfu_effect' -and $field.key -eq 'target_positions'){0}else{1}
                            if ("$id" -notmatch '^\d+$' -or $id -lt $minimum -or $seen.ContainsKey([string]$id)) { throw "DongFu invalid/duplicate member: $($field.key)" }
                            $seen[[string]$id]=$true
                        }
                    }
                }
            }
        }
    }
    $enumFields=@{
        dongfu_building=@{function_type=@('garden','spirit','alchemy','forge','library')}
        dongfu_effect=@{effect_kind=@('permanent_attribute','experience');target_scope=@('lineup','player_experience','positions','player')}
        dongfu_book_reward=@{condition_kind=@('book','count','combination','complete');target_scope=@('lineup')}
        dongfu_settings=@{activation_mode=@('manual');task_bonus_mode=@('snapshot')}
    }
    foreach ($table in $enumFields.Keys) { foreach ($row in $Tables[$table]) { foreach ($key in $enumFields[$table].Keys) {
        if ($row[$key] -notin $enumFields[$table][$key]) { throw "DongFu unknown enum: ${table}.${key}" }
    } } }
    foreach ($row in $Tables.dongfu_spirit_root_level) {
        if ($row.growth_reduction_bp -ge 10000) { throw 'DongFu growth reduction must be below 10000.' }
        if (@($row.target_positions | Where-Object {$_ -gt 5}).Count) { throw 'Spirit target positions must be 1..5.' }
        if ($row.combat_attributes.Count -and -not $row.target_positions.Count) { throw 'Spirit combat attributes require target positions.' }
    }
    foreach ($row in $Tables.dongfu_settings) {
        if ($row.id -ne 1 -or $row.schema_version -ne 1 -or $row.offline_efficiency_bp -gt 10000 -or $row.auto_plant -ne 0) { throw 'DongFu settings use unsupported version/automatic planting.' }
    }
    $active=@{}
    foreach ($definition in $schema.tables) {
        $active[$definition.name]=@{}
        foreach ($row in $Tables[$definition.name]) { if ($row.enabled -eq 1) { $rowId=if($definition.name -eq 'dongfu_material_shop'){$row.item_id}else{$row.id};$active[$definition.name][[string]$rowId]=$row } }
    }
    # Disabled examples define fields only. Active records must reference real enabled definitions.
    function Require-DongFuRef([string]$Table,[long]$Id) {
        if (-not $active[$Table].ContainsKey([string]$Id)) { throw "DongFu inactive/missing reference: ${Table}/${Id}" }
    }
    $itemIds=@{}
    foreach ($row in $(if($null -ne $ItemRows){@($ItemRows)}else{@(Get-Content (Join-Path $Root 'unityserver/config/json/item.json') -Raw -Encoding UTF8 | ConvertFrom-Json)})) { $itemIds[[string]$row.id]=$true }
    function Require-DongFuItem([long]$Id) { if (-not $itemIds.ContainsKey([string]$Id)) { throw "DongFu missing formal item: $Id" } }
    foreach ($definition in $schema.tables) { foreach ($row in $active[$definition.name].Values) {
        foreach ($field in @('cost_items','outputs')) { if ($row.Contains($field)) { foreach ($pair in $row[$field]) { Require-DongFuItem $pair[0] } } }
    } }
    foreach ($row in $active.dongfu_crop.Values) { Require-DongFuItem $row.seed_item_id; Require-DongFuRef 'dongfu_building' $row.building_id; if ($row.grow_seconds -lt 1 -or -not $row.outputs.Count) { throw 'DongFu active crop has no time/output.' } }
    function Check-SpiritCosts($row) {
        foreach($pair in $row.cost_items){if($pair[1] -gt [int]::MaxValue -or $pair[0] -gt 65535 -or ($pair[0] -ge 60000 -and $pair[0] -notin @(60000,60001,60003,60054))){throw 'Spirit costs support inventory, gold, yuanbao and spirit.'}}
    }
    $levels=@{}
    foreach($row in $active.dongfu_spirit_level.Values){
        foreach($field in @('id','level','spirit_per_second')){if($row[$field] -ge [int]::MaxValue){throw "Spirit field exceeds bounds: $field"}}
        if($levels.ContainsKey([string]$row.level)){throw 'Spirit level numbers must be unique.'}
        $levels[[string]$row.level]=$row;Check-SpiritCosts $row
    }
    if($levels.Count){
        $buildings=@($active.dongfu_building.Values | Where-Object {$_.function_type -eq 'spirit'})
        if($buildings.Count -ne 1 -or $buildings[0].open_level -lt 1){throw 'Spirit requires one enabled building and positive opening level.'}
        $ordered=@($levels.Values | Sort-Object { [long]$_['level'] })
        for($i=0;$i -lt $ordered.Count;$i++){
            $row=$ordered[$i];$next=if($i+1 -lt $ordered.Count){$ordered[$i+1]}else{$null}
            if($row.cost_items.Count -and (!$next -or $next.level -ne $row.level+1 -or $next.storage -lt $row.storage)){throw 'Spirit next grade must exist, be consecutive and retain capacity.'}
            if(!$row.cost_items.Count -and $next){throw 'Spirit maximum grade must be last.'}
        }
    }
    if($active.dongfu_spirit_root_level.Count -and !$levels.Count){throw 'Spirit roots require array levels.'}
    if($levels.Count){$maxArray=$ordered[-1]}
    $rootLevels=@{};$totals=@{};$maximumGrowth=@{};$maximumYield=@{}
    foreach($row in $active.dongfu_spirit_root_level.Values){
        if($row.root_type -lt 1 -or $row.root_type -gt 5 -or [string]::IsNullOrWhiteSpace($row.name)){throw 'Spirit root type/name invalid.'}
        foreach($field in @('id','level','growth_reduction_bp','yield_bonus_bp')){if($row[$field] -ge [int]::MaxValue){throw "Spirit root field exceeds bounds: $field"}}
        $key="$($row.root_type)/$($row.level)"
        if($rootLevels.ContainsKey($key)){throw 'Spirit root grades must be unique per element.'}
        $rootLevels[$key]=$row;Check-SpiritCosts $row
        if($null -ne $row.spirit_cost){Require-DongFuItem 60054}
        if(@($row.cost_items | Where-Object {$_[0] -eq 60054}).Count){throw 'Root spirit must be configured only in spirit_cost.'}
        foreach($pair in $row.combat_attributes){if($pair[0] -gt 33 -or $pair[1] -gt [int]::MaxValue){throw 'Spirit attributes must reference IDs 1..33.'}}
        $type=[string]$row.root_type
        $maximumGrowth[$type]=[Math]::Max([long]$maximumGrowth[$type],[long]$row.growth_reduction_bp)
        $maximumYield[$type]=[Math]::Max([long]$maximumYield[$type],[long]$row.yield_bonus_bp)
    }
    foreach($type in 1..5){
        $ordered=@($active.dongfu_spirit_root_level.Values | Where-Object {$_.root_type -eq $type} | Sort-Object { [long]$_['level'] })
        for($i=0;$i -lt $ordered.Count;$i++){
            $row=$ordered[$i];$next=if($i+1 -lt $ordered.Count){$ordered[$i+1]}else{$null}
            if($null -ne $row.spirit_cost -and (!$next -or $next.level -ne $row.level+1)){throw 'Root next grade must exist and be consecutive.'}
            if($null -ne $row.spirit_cost -and ($next.level -gt $maxArray.level -or $row.spirit_cost[1] -gt $maxArray.storage)){
                throw "Unreachable spirit root $type/$($row.level) requires level $($next.level) and $($row.spirit_cost[1]) spirit, maximum $($maxArray.level)/$($maxArray.storage)."
            }
            if($null -eq $row.spirit_cost -and $next){throw 'Root maximum grade must be last.'}
            foreach($slot in $row.target_positions){foreach($pair in $row.combat_attributes){
                $key="$type/$slot/$($pair[0])";$totals[$key]=[long]$totals[$key]+$pair[1]
                if($totals[$key] -gt [int]::MaxValue){throw 'Spirit accumulated attributes exceed bounds.'}
            }}
        }
    }
    if(($maximumGrowth.Values | Measure-Object -Sum).Sum -ge 10000 -or ($maximumYield.Values | Measure-Object -Sum).Sum -gt [int]::MaxValue){throw 'Combined spirit production bonus exceeds bounds.'}
    foreach ($crop in $active.dongfu_crop.Values) {
        if ($crop.middle_progress_bp -lt 1 -or $crop.middle_progress_bp -ge 10000 -or $crop.water_after_seconds -lt 0 -or $crop.bug_after_seconds -lt 0 -or $crop.abnormal_extension_bp -lt 0 -or $crop.abnormal_extension_bp -gt 100000 -or $crop.seed_price_gold -lt 0) { throw 'Garden growth/maintenance fields are invalid.' }
        foreach ($field in @('icon_key','initial_resource_key','middle_resource_key','mature_resource_key')) {
            $key=[string]$crop[$field]
            if ([string]::IsNullOrWhiteSpace($key) -or $key.Contains('..') -or -not (Test-Path -LiteralPath (Join-Path $Root ('unityclient/Assets/'+$key+'.png')))) { throw "Garden stage sprite missing: $field/$key" }
        }
    }
    $gardenPlots=@($active.dongfu_garden_plot.Values)
    if ($gardenPlots.Count -and $gardenPlots.Count -ne 36) { throw 'Garden requires exactly 36 enabled plot definitions.' }
    foreach ($plot in $gardenPlots) {
        if ($plot.id -lt 1 -or $plot.id -gt 36 -or $plot.unlock_realm_id -lt 1 -or $plot.unlock_realm_id -gt 550) { throw 'Garden plot/realm ID invalid.' }
    }
    foreach ($row in $active.dongfu_effect.Values) {
        Require-DongFuItem $row.item_id
        if($row.limit_count -lt 1){throw 'Alchemy use limit must be positive.'}
        if ($row.effect_kind -eq 'permanent_attribute' -and ($row.target_scope -notin @('lineup','positions','player') -or -not $row.attributes.Count -or $row.experience -ne 0)) { throw 'DongFu permanent effect scope invalid.' }
        if($row.target_scope -eq 'positions' -and (@($row.target_positions | Where-Object {$_ -lt 1 -or $_ -gt 5}).Count -or !$row.target_positions.Count)){throw 'Alchemy hero targets must be positions 1..5.'}
        if($row.target_scope -eq 'player' -and (($row.target_positions -join ',') -ne '0' -or @($row.attributes | Where-Object {$_[0] -notin @(34,35)}).Count)){throw 'Alchemy production effects target the player.'}
        if($row.target_scope -eq 'positions' -and @($row.attributes | Where-Object {$_[0] -lt 1 -or $_[0] -gt 33}).Count){throw 'Alchemy battle attributes must use supported combat IDs.'}
        if ($row.effect_kind -eq 'experience' -and ($row.target_scope -ne 'player_experience' -or $row.attributes.Count -or $row.experience -lt 1)) { throw 'DongFu experience effect is not a permanent combat attribute.' }
    }
    $alchemyOutputs=@{};$alchemyLearn=@{}
    foreach($row in $active.dongfu_alchemy_recipe.Values){
        Require-DongFuItem $row.learn_item_id;Require-DongFuItem $row.output_item_id
        if($row.use_jingjie_id -lt (($row.realm_id-1)*10+1) -or $row.use_jingjie_id -gt ($row.realm_id*10)){throw 'Alchemy usage stage must belong to its realm.'}
        if($row.realm_id -lt 1 -or $row.realm_id -gt 55 -or $row.use_jingjie_id -lt 1 -or $row.use_jingjie_id -gt 550 -or $row.series_id -lt 1 -or $row.duration_seconds -lt 1 -or $row.batch_limit -lt 1 -or $row.batch_limit -gt 999 -or $row.output_count -lt 1 -or !$row.cost_items.Count){throw 'Alchemy recipe realm/time/batch invalid.'}
        foreach($cost in $row.cost_items){
            Require-DongFuItem $cost[0]
            if($cost[1] -gt [int]::MaxValue -or [long]$cost[1]*[long]$row.batch_limit -gt [int]::MaxValue){throw 'Alchemy material quantity and its maximum batch total must fit Int32.'}
        }
        if([long]$row.output_count*[long]$row.batch_limit -gt 65535){throw 'Alchemy maximum output count must fit UInt16.'}
        if($alchemyOutputs.ContainsKey([string]$row.output_item_id) -or $alchemyLearn.ContainsKey([string]$row.learn_item_id)){throw 'Alchemy output/learning item duplicated.'}
        $alchemyOutputs[[string]$row.output_item_id]=$true;$alchemyLearn[[string]$row.learn_item_id]=$true
        if(!@($active.dongfu_effect.Values | Where-Object {$_.item_id -eq $row.output_item_id}).Count){throw 'Alchemy output effect missing.'}
    }
    foreach($row in $active.dongfu_material_shop.Values){Require-DongFuItem $row.item_id;if($row.price_gold -lt 1){throw 'Material shop gold price must be positive.'}}
    foreach($row in $active.dongfu_spirit_level.Values){if($row.craft_reduction_bp -ge 10000){throw 'Craft reduction must retain a positive duration.'}}
    foreach ($set in $active.dongfu_book_set.Values) {
        if (-not $set.book_ids.Count -or $set.book_ids.Count -gt 4) { throw 'DongFu library set must contain 1..4 books.' }
        if ($set.realm_id -lt 1 -or $set.realm_id -gt 55) { throw 'DongFu library set needs a formal realm ID.' }
        foreach ($id in $set.book_ids) { Require-DongFuRef 'dongfu_book' $id; if ($active.dongfu_book[[string]$id].set_id -ne $set.id) { throw 'DongFu book/set membership mismatch.' } }
    }
    $libraryItemIds=@{};$bookActivations=@{}
    foreach ($book in $active.dongfu_book.Values) {
        Require-DongFuItem $book.item_id; Require-DongFuRef 'dongfu_book_set' $book.set_id
        if ($book.item_id -ge 60000 -or $libraryItemIds.ContainsKey([string]$book.item_id)) { throw 'Library books need distinct inventory item IDs.' }
        $libraryItemIds[[string]$book.item_id]=$true
        if ($book.id -notin $active.dongfu_book_set[[string]$book.set_id].book_ids) { throw 'DongFu book is absent from its set.' }
    }
    foreach ($reward in $active.dongfu_book_reward.Values) {
        Require-DongFuRef 'dongfu_book_set' $reward.set_id
        $members=$active.dongfu_book_set[[string]$reward.set_id].book_ids
        if (-not $reward.attributes.Count) { throw 'DongFu enabled collection reward has no attributes.' }
        foreach ($id in $reward.required_book_ids) { if ($id -notin $members) { throw 'DongFu reward references another set.' } }
        switch ($reward.condition_kind) {
            'book' {
                if ($reward.required_book_ids.Count -ne 1 -or $reward.required_count -ne 0) { throw 'DongFu single-book condition invalid.' }
                $bookId=[string]$reward.required_book_ids[0]
                if($bookActivations.ContainsKey($bookId)){throw 'Library book must have exactly one consuming activation reward.'}
                $bookActivations[$bookId]=$true
            }
            'count' { if ($reward.required_count -lt 1 -or $reward.required_count -gt $members.Count -or $reward.required_book_ids.Count) { throw 'DongFu count condition invalid.' } }
            'combination' { if ($reward.required_book_ids.Count -lt 2 -or $reward.required_count -ne 0) { throw 'DongFu combination condition invalid.' } }
            'complete' { if ($reward.required_count -ne 0 -or $reward.required_book_ids.Count) { throw 'DongFu complete condition must use actual set members.' } }
        }
    }
    foreach($bookId in $active.dongfu_book.Keys){if(!$bookActivations.ContainsKey($bookId)){throw 'Library book has no single-book activation reward.'}}
    $librarySources=@{}
    foreach($source in $active.dongfu_library_source.Values){
        if($source.event_kind -notin @('world','world_sweep','liezhuan') -or $librarySources.ContainsKey($source.event_kind)){throw 'Library acquisition source is invalid/duplicated.'}
        if($source.chance_bp -gt 10000 -or $source.quantity -ne 1 -or $source.current_realm_bp+$source.older_realm_bp -ne 10000){throw 'Library acquisition probability/weights invalid.'}
        $librarySources[$source.event_kind]=$true
    }
}
