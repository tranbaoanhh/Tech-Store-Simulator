using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TechStoreSimulator
{
    public sealed partial class BusinessCampaign
    {
        public List<Vector3> AvailableDeliverySlots()
        {
            var result=new List<Vector3>();
            for(int i=0;i<16;i++)
            {
                var p=loadingPoint+new Vector3((i%4-1.5f)*.7f,.255f,(i/4-1.5f)*.7f);
                if(Data.shipments.All(s=>!s.arrived||Vector3.Distance(s.position,p)>.6f)&&
                   Data.shipments.All(s=>s.arrived||Vector3.Distance(s.position,p)>.6f)&&
                   Data.furniture.All(r=>(r.status!=FurnitureStatus.Shipping&&r.status!=FurnitureStatus.Delivered)||Vector3.Distance(r.position,p)>.6f))result.Add(p);
            }
            return result;
        }
    }
}
