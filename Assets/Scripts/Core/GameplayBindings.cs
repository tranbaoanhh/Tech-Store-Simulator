using System;
using System.Collections.Generic;
using UnityEngine;

namespace TechStoreSimulator
{
    // Shared by gameplay, prompts, Controls and Settings. Legacy input is used by this project.
    public static class GameplayBindings
    {
        public static readonly KeyCode[] Defaults = {KeyCode.W,KeyCode.S,KeyCode.A,KeyCode.D,KeyCode.LeftShift,KeyCode.Space,KeyCode.C,KeyCode.E,KeyCode.F,KeyCode.G,KeyCode.B,KeyCode.R,KeyCode.M,KeyCode.Tab};
        public static readonly string[] Names = {"Move Forward","Move Backward","Move Left","Move Right","Sprint","Jump","Crouch / Stand","Interact / Pick Up Box / Stock Shelf","Open Box / Unpack Furniture","Drop Box / Place Held Item","Owned Furniture / Build","Rotate Item","Full Map","Store Objectives / Management"};
        public static KeyCode Get(KeyCode key) { if(key==KeyCode.Q)key=KeyCode.G; int i=Array.IndexOf(Defaults,key);return i<0?key:(KeyCode)PlayerPrefs.GetInt("Binding."+key,(int)key); }
        public static bool Down(KeyCode key)=>Input.GetKeyDown(Get(key));
        public static bool Held(KeyCode key)=>Input.GetKey(Get(key));
        public static string Label(KeyCode key)=>Get(key).ToString();
        public static bool Rebind(KeyCode action,KeyCode key)
        {
            if(key==KeyCode.Escape || key==KeyCode.None || key>=KeyCode.Mouse0)return false;
            foreach(var other in Defaults)if(other!=action && Get(other)==key)return false;
            PlayerPrefs.SetInt("Binding."+action,(int)key);PlayerPrefs.Save();return true;
        }
        public static void Reset(){foreach(var key in Defaults)PlayerPrefs.DeleteKey("Binding."+key);PlayerPrefs.Save();}
    }
}
