using System;
using ProjectX.Data;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    public sealed class GardenCropRowView : MonoBehaviour
    {
        [SerializeField] private Button plant;
        [SerializeField] private Image icon;
        [SerializeField] private Text cropName;
        [SerializeField] private Text duration;
        [SerializeField] private Text stock;
        [SerializeField] private Text price;
        private int quantity;
        private int seedPrice;
        private long baseDurationMs;
        private Action select;
        private Action purchase;
        public void Bind(GardenCropDefinition crop,Sprite sprite,Action select,Action purchase)
        {
            icon.sprite=sprite;cropName.text=crop.Name;
            baseDurationMs=(long)crop.GrowSeconds*1000;
            seedPrice=crop.SeedPriceGold;
            price.text=seedPrice>0?"单价："+seedPrice:"不可购种";
            if(seedPrice>0 && crop.Outputs?.Length==1 && crop.Outputs[0]?.Length==2
                && crop.Outputs[0][0]==CurrencyIds.Gold)
                price.text=$"种{seedPrice} 收{crop.Outputs[0][1]}金";
            this.select=select;this.purchase=purchase;
            plant.onClick.AddListener(()=>{if(quantity>0)this.select();else if(seedPrice>0)this.purchase();});
            SetStock(0);
        }
        public void SetStock(int count,long durationMs=0)
        {
            quantity=count;stock.text="种子："+count;
            long seconds=((durationMs>0?durationMs:baseDurationMs)+999)/1000;
            duration.text="时长："+TimeSpan.FromSeconds(seconds).ToString(@"hh\:mm\:ss");
        }
        public void SetPending(bool pending){plant.interactable=!pending&&(quantity>0||seedPrice>0);}
    }
}
