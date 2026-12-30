#pragma once
#include "self_typedef.h"
#include <algorithm>
#include <map>
#include <vector>

const uint8 MAX_FIGHT_MAMBER = 18;

// Observational only. No skill evaluation, target selection, RNG or save mutations.
// Position 0 means an environmental effect. Combat turns are zero-based internally.
struct FightReport
{
    enum LifeKind { Down=1, Revived=2, SelfRevived=3 };
    // Facts about attacks, not extrapolations from the damage sum. Wire v3.
    enum Evidence : uint16 {
        BeforeShield=1, DuringShield=2, AfterBreak=4, ShieldAttempt=8,
        HitShield=16, BrokeShield=32, PrimaryShield=64, CounterHit=128,
        ExtraHit=256, Cleansed=512, Purged=1024, AppliedBurn=2048,
        HitLow=4096, Landed=8192, DidAttack=16384, PrimaryKill=32768
    };
    struct Unit {
        uint16 evidence=0;
        uint64 absorbed=0, healed=0;
        uint16 kills=0, tactics=0, firstDown=0, revivals=0, firstTactic=0;
    };
    struct Life {
        uint16 round;
        uint8 kind, subject, source;
    };
    // Captured when the player enters, before rewards can change the bag.
    // Equipment slot + position joins to Line (including inactive duplicates).
    struct Worn {
        uint8 slot;
        uint32 instance, equipment;
    };
    struct Entry {
        uint16 hero=0;
        uint8 position=0, partySlot=0, strategy=0;
        std::vector<Worn> gear;
    };
    struct Line {
        uint8 owner=0, slot=0, tier=0;
        uint16 affix=0;
        uint32 equipment=0;
        bool active=false;
        uint32 count=0;
        uint64 amount=0, secondary=0;
        uint16 peak=0, last=0, lastRound=0;
    };
    struct Cue {
        uint16 round;
        // One-based record in this round's /22. Zero denotes a standalone event.
        uint8 line, actor, target, roundAction;
        uint32 amount;
    };
    struct Grant {
        int line=-1;
        int64 raw=0, total=0;
    };
    struct HpChange { int64 damage=0, healing=0, absorbed=0; };
    struct Discount { int line=-1; int64 bonus=0, saved=0; };

    bool enabled=false;
    bool ordering=false;
    uint32 chapter=0,stage=0;
    uint8 stageIndex=0,kind=0;
    uint8 mapType=0;
    // Counters observe committed HP and shield events. No extra targeting or RNG.
    uint16 enemyGroupCasts=0, firstRestoration=0, missingBeforeHeal=0;
    uint64 enemyGroupRestored=0;
    uint16 shieldsRaised=0, shieldsBroken=0, shieldsExpired=0, shieldsDispelled=0;
    uint16 formation=0, formationLevel=0;
    std::vector<Entry> party;
    Unit units[MAX_FIGHT_MAMBER+1];
    std::vector<Life> lives;
    std::vector<Line> lines;
    std::map<std::pair<uint8,uint16>,int> selected;
    std::vector<Cue> cues;

    void Equip(uint8 owner,uint8 slot,uint32 equipment,uint16 affix,uint8 tier) {
        if(!enabled || !affix || !tier || lines.size()>=255)return;
        Line line;line.owner=owner;line.slot=slot;line.equipment=equipment;line.affix=affix;line.tier=tier;
        lines.push_back(line);
    }
    // The passive skill list uses the highest equipped tier. Keep weaker and
    // duplicate sources for the report, but only one may receive credit.
    void Select(int index,int effectiveTier) {
        auto& line=lines[index];
        line.active=effectiveTier==line.tier && selected.emplace(std::make_pair(line.owner,line.affix),index).second;
    }
    int Find(uint8 pos,int affix) const {
        const auto found=selected.find({pos,static_cast<uint16>(affix)});
        return found==selected.end()?-1:found->second;
    }
    void RecordLife(int turn,LifeKind kind,uint8 subject,uint8 source,bool enemy=false) {
        if(!enabled)return;
        auto& unit=units[subject];
        const auto round=static_cast<uint16>(turn+1);
        if(kind==Down) {
            if(!unit.firstDown)unit.firstDown=round;
            if(enemy && source)++units[source].kills;
        } else ++unit.revivals;
        lives.push_back({round,static_cast<uint8>(kind),subject,source});
    }
    void Credit(int index,int turn,uint8 actor,uint8 target,int64 value=0,int64 extra=0,bool first=true) {
        if(index<0)return;
        auto& line=lines[index];
        line.amount+=std::max<int64>(0,value);
        line.secondary+=std::max<int64>(0,extra);
        if(!first)return;
        ++line.count;
        line.lastRound=static_cast<uint16>(turn+1);
        // Only transient head-up cues have a budget. Totals and life events are independent.
        if(cues.size()<512)cues.push_back({line.lastRound,static_cast<uint8>(index),actor,target,0,
            static_cast<uint32>(std::min<int64>(0xffffffffLL,std::max<int64>(0,value)))});
    }
    void Stack(int index,int turn,uint8 actor,uint8 target,int layers,bool gained) {
        if(index<0)return;
        auto& line=lines[index];
        line.last=static_cast<uint16>(std::max(0,std::min(65535,layers)));
        line.peak=std::max(line.peak,line.last);
        if(gained)Credit(index,turn,actor,target);
    }
};
