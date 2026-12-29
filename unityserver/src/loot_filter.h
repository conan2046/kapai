#pragma once

namespace MainLoot {
    // Per-role extension in save_data. An unset field means keep all new drops.
    constexpr unsigned short SalvageQuality = 8201;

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
