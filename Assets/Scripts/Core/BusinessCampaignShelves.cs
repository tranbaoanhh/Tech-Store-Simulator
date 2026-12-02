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
        static bool ShelfKeyMatches(string allocationKey,string shelfKey)=>allocationKey==shelfKey||allocationKey.StartsWith(shelfKey+":",StringComparison.Ordinal);
        public int ShelfQuantity(string key)=>Data.shelves?.Where(s=>ShelfKeyMatches(s.id,key)).Sum(s=>s.quantity)??0;
        public string ShelfProduct(string key)=>Data.shelves?.FirstOrDefault(s=>ShelfKeyMatches(s.id,key)&&s.quantity>0)?.productId;
        public IEnumerable<ShelfStockAllocation> ShelfAllocations(string key)=>Data.shelves?.Where(s=>ShelfKeyMatches(s.id,key)&&s.quantity>0)??Enumerable.Empty<ShelfStockAllocation>();
        string AllocationKey(string shelfKey,string productId)=>shelfKey.StartsWith("furniture:",StringComparison.Ordinal)?shelfKey+":"+productId:shelfKey;
        ShelfStockAllocation FindAllocation(string shelfKey,string productId)=>Data.shelves?.FirstOrDefault(s=>s.id==shelfKey&&s.productId==productId)??Data.shelves?.FirstOrDefault(s=>s.id==AllocationKey(shelfKey,productId)&&s.productId==productId);
        public string HeldProduct=>Data.shipments.Find(s=>s.id==HeldBoxId)?.productId;
        public string ShelfError(string productId,string key,int capacity)
        {
            var box=Data.shipments.Find(s=>s.id==HeldBoxId);
            if(box==null)return "Pick Up Box";
            if(!box.opened)return "Press "+GameplayBindings.Label(KeyCode.F)+" to Open Box";
            if(box.quantity<1)return "Box Empty";
            if(box.productId!=productId)return "Wrong Product";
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
            var allocation=FindAllocation(key,productId);
            if(allocation==null){allocation=new ShelfStockAllocation{id=AllocationKey(key,productId),productId=productId,capacity=capacity};Data.shelves.Add(allocation);}
            allocation.capacity=Math.Max(allocation.capacity,capacity);
            box.quantity--;allocation.quantity++;
            if(!Manager.Products.AddStock(productId,1)){box.quantity++;allocation.quantity--;return false;}
            RefreshBoxContents(box);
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
        public bool CanReturnFromShelf(string productId,string key)
        {
            var box=Data.shipments.Find(s=>s.id==HeldBoxId);var section=FindAllocation(key,productId);
            return box!=null&&box.opened&&box.productId==productId&&box.quantity<50&&section!=null&&section.quantity>0;
        }
        public bool ReturnFromShelf(string productId,string key)
        {
            ReconcileShelves();var box=Data.shipments.Find(s=>s.id==HeldBoxId);var section=FindAllocation(key,productId);
            if(box==null){Tell("Nhặt và mở thùng giao hàng cùng loại để lấy sản phẩm khỏi kệ.");return false;}
            if(!box.opened){Tell("Mở thùng giao hàng trước khi lấy sản phẩm khỏi kệ.");return false;}
            if(box.productId!=productId){Tell("Cần cầm thùng mở của đúng sản phẩm để lấy hàng khỏi kệ.");return false;}
            if(box.quantity>=50){Tell("Thùng hàng đã đầy.");return false;}
            if(section==null||section.quantity<1){Tell("Không còn sản phẩm này trên kệ.");return false;}
            section.quantity--;box.quantity++;
            if(!Manager.Products.TryRemoveStock(productId,1)){section.quantity++;box.quantity--;return false;}
            RefreshBoxContents(box);
            RefreshDisplays();Tell("Đã lấy một sản phẩm khỏi kệ và trả vào thùng.");return true;
        }
        public static void ValidateShelfAllocations(BusinessState state,IEnumerable<Product> products)
        {
            if(state.shelves==null)return; // Legacy version 2/3 saves are allocated on restore.
            var ids=new HashSet<string>();var catalog=products.ToDictionary(p=>p.id);
            foreach(var s in state.shelves)
            {
                if(s==null || string.IsNullOrWhiteSpace(s.id) || !ids.Add(s.id) || !catalog.ContainsKey(s.productId??"") || s.quantity<0 || s.capacity<1 || s.quantity>s.capacity)
                    throw new System.IO.InvalidDataException("Invalid shelf allocation.");
                if(s.id.StartsWith("furniture:",StringComparison.Ordinal)){string ownership=s.id.Substring(10);int separator=ownership.IndexOf(':');string furnitureId=separator<0?ownership:ownership.Substring(0,separator);if(!state.furniture.Any(r=>r.id==furnitureId&&(s.quantity==0||r.status==FurnitureStatus.Placed)))throw new System.IO.InvalidDataException("Shelf ownership is missing.");}
            }
            foreach(var group in state.shelves.GroupBy(s=>s.productId))
                if(group.Sum(s=>(long)s.quantity)>catalog[group.Key].stock)throw new System.IO.InvalidDataException("Shelf allocations exceed saleable stock.");
        }
    }
}
