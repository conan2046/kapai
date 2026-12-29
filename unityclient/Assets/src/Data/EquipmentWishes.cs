using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectX.Data
{
    // 319/64 uses 3 words (only 4 bits in word 3). The first six frames in
    // the old selector are a preview, not a storage limit.
    public static class EquipmentWishes
    {
        public static uint Pack(int flags,uint[] words) => (words[2]&15u)|((uint)flags<<8);
        public static bool Has(uint[] words, int id) => words?.Length==3 && id is >=1 and <=68 &&
            (words[(id-1)/32] & (1u << ((id-1)%32))) != 0;

        public static int[] Selected(EquipmentCatalog catalog, uint[] words) =>
            catalog.SelectableAffixes(0).Where(id=>Has(words,id)).ToArray();

        public static bool TryAppend(EquipmentCatalog catalog, uint[] words, int id, int replace, out uint[] result)
        {
            result=null;
            if (words?.Length!=3 || !catalog.SelectableAffixes(0).Contains(id) ||
                (replace!=0 && (!Has(words,replace) || Has(words,id)))) return false;
            result=(uint[])words.Clone();
            if (replace!=0) result[(replace-1)/32]&=~(1u<<((replace-1)%32));
            result[(id-1)/32]|=1u<<((id-1)%32);
            return true;
        }
    }
}
