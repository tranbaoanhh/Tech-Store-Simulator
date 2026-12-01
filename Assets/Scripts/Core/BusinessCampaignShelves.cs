using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TechStoreSimulator
{
    [Serializable] public sealed class ShelfStockAllocation
    {
        public string id,productId; public int quantity,capacity=8;
    }
    public sealed partial class BusinessCampaign
    {
        public string DefaultShelfKey(string productId)=>"startup:"+productId;
        public int ShelfQuantity(string key)=>Data.shelves?.FirstOrDefault(s=>s.id==key)?.quantity??0;
        public string ShelfProduct(string key)=>Data.shelves?.FirstOrDefault(s=>s.id==key)?.productId;
        public string HeldProduct=>Data.shipments.Find(s=>s.id==HeldBoxId)?.productId;
        public string ShelfError(string productId,string key,int capacity)
        {
            var box=Data.shipments.Find(s=>s.id==HeldBoxId);
            if(box==null)return "Pick Up Box";
            if(!box.opened)return "Press "+GameplayBindings.Label(KeyCode.F)+" to Open Box";
            if(box.quantity<1)return "Box Empty";
            string assigned=ShelfProduct(key);
            if(box.productId!=productId || (!string.IsNullOrEmpty(assigned)&&assigned!=productId))return "Wrong Shelf Type";
            if(ShelfQuantity(key)>=capacity)return "Shelf Full";
            return null;
        }
        public string ShelfPrompt(string productId,string key,int capacity)=>ShelfError(productId,key,capacity)??"["+GameplayBindings.Label(KeyCode.E)+"] Stock Shelf";
        public bool StockAt(string productId,string key,int capacity)
        {
            ReconcileShelves();
            string error=ShelfError(productId,key,capacity);
            if(error!=null){Tell(error);return false;}
            var box=Data.shipments.Find(s=>s.id==HeldBoxId);
            var allocation=Data.shelves.FirstOrDefault(s=>s.id==key);
            if(allocation==null){allocation=new ShelfStockAllocation{id=key,productId=productId,capacity=capacity};Data.shelves.Add(allocation);}
            allocation.capacity=Math.Max(allocation.capacity,capacity);
            box.quantity--;allocation.quantity++;
            if(!Manager.Products.AddStock(productId,1)){box.quantity++;allocation.quantity--;return false;}
            Data.tutorial=Math.Max(Data.tutorial,3);RefreshDisplays();
            Tell(box.quantity==0?"Box Empty":"Stocked one product. In Box: "+box.quantity+" | On This Shelf: "+allocation.quantity);
            return true;
        }
        // Allocations are a breakdown of ProductService.stock, never an extra inventory.
        // Existing checkout removes aggregate stock; consume that reduction here.
        public void ReconcileShelves()
        {
            bool changed=false;
            if(Data.shelves==null)Data.shelves=new List<ShelfStockAllocation>();
            if(!Data.started)return;
            foreach(var product in Manager.Products.Products)
            {
                var sections=Data.shelves.Where(s=>s.productId==product.id).ToList();
                int excess=sections.Sum(s=>s.quantity)-product.stock;
                foreach(var section in sections){int take=Math.Min(Math.Max(0,excess),section.quantity);section.quantity-=take;excess-=take;if(take>0)changed=true;}
                if(excess<0)
                {
                    string key=DefaultShelfKey(product.id);
                    var legacy=sections.Find(s=>s.id==key);
                    if(legacy==null){legacy=new ShelfStockAllocation{id=key,productId=product.id,capacity=Math.Max(balance?balance.shelfCapacity:8,product.stock)};Data.shelves.Add(legacy);}
                    legacy.quantity-=excess;
                    changed=true;
                }
            }
            if(changed)RefreshDisplays();
        }
        public bool ReturnFromShelf(string productId,string key)
        {
            ReconcileShelves();var box=Data.shipments.Find(s=>s.id==HeldBoxId);var section=Data.shelves.Find(s=>s.id==key&&s.productId==productId);
            if(box==null||!box.opened||box.productId!=productId||box.quantity>=50||section==null||section.quantity<1)return false;
            section.quantity--;box.quantity++;
            if(!Manager.Products.TryRemoveStock(productId,1)){section.quantity++;box.quantity--;return false;}
            RefreshDisplays();Tell("Returned one product to the box.");return true;
        }
        public static void ValidateShelfAllocations(BusinessState state,IEnumerable<Product> products)
        {
            if(state.shelves==null)return; // Legacy version 2/3 saves are allocated on restore.
            var ids=new HashSet<string>();var catalog=products.ToDictionary(p=>p.id);
            foreach(var s in state.shelves)
            {
                if(s==null || string.IsNullOrWhiteSpace(s.id) || !ids.Add(s.id) || !catalog.ContainsKey(s.productId??"") || s.quantity<0 || s.capacity<1 || s.quantity>s.capacity)
                    throw new System.IO.InvalidDataException("Invalid shelf allocation.");
                if(s.id.StartsWith("furniture:") && !state.furniture.Any(r=>r.id==s.id.Substring(10)&&(s.quantity==0||r.status==FurnitureStatus.Placed)))throw new System.IO.InvalidDataException("Shelf ownership is missing.");
            }
            foreach(var group in state.shelves.GroupBy(s=>s.productId))
                if(group.Sum(s=>(long)s.quantity)>catalog[group.Key].stock)throw new System.IO.InvalidDataException("Shelf allocations exceed saleable stock.");
        }
    }
}
