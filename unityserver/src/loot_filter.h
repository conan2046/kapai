#pragma once

namespace MainLoot {
    // Per-role extension in save_data. An unset field means keep all new drops.
    constexpr unsigned short SalvageQuality = 8201;
    constexpr unsigned short Protection = 8202; // 0x80 marks an explicit selection, including "none".
    constexpr unsigned short Wishlist = 8203;   // Three 32-bit words, affix ids 1..68.
    constexpr unsigned short Discovered = 8206;
    constexpr unsigned short Initialized = 8209;
    constexpr unsigned AffixCount = 68;
    constexpr unsigned First = 1, ThirdTier = 2, Perfect = 4, Wanted = 8;
    inline unsigned char Flags(unsigned value) { return (value & 128) ? value & 15 : 7; }
    struct Focus {
        unsigned short a, b, weight;
        unsigned Weight(unsigned id) const { return weight && (id == a || id == b) ? weight : 1; }
    };

    // Keep the legacy byte values 2 (green) and 3 (green + blue) readable without rewriting saves.
    constexpr unsigned char AllQualities = 0x3f;
    inline unsigned char QualityBit(unsigned quality)
    {
        constexpr unsigned char bits[] = { 2, 1, 4, 8, 16, 32 };
        return quality >= 2 && quality <= 7 ? bits[quality - 2] : 0;
    }

    inline unsigned char ValidFilter(unsigned value)
    {
        return value <= AllQualities ? static_cast<unsigned char>(value) : 0;
    }
}
