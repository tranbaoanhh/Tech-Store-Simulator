using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using TechStoreSimulator;
public sealed class FurnitureRuntimeEvidence:MonoBehaviour
{
#if UNITY_EDITOR || DEVELOPMENT_BUILD
    readonly List<string> errors=new List<string>();
    bool Check(bool value,string label){if(!value)errors.Add(label);return value;}
    IEnumerator Start()
    {
        var args=Environment.GetCommandLineArgs();int index=Array.IndexOf(args,"-furniture-evidence");if(index<0||index+1>=args.Length)yield break;
        string folder=args[index+1];Directory.CreateDirectory(folder);Application.runInBackground=true;Application.logMessageReceived+=Log;yield return new WaitForSecondsRealtime(2);
        var manager=GameManager.Instance;var campaign=manager.GetComponent<BusinessCampaign>();var shop=manager.GetComponent<FurnitureShop>();var capture=FindFirstObjectByType<TechStoreRuntimeEvidence>();manager.GetComponent<MainMenuUI>().BeginAcceptedCampaign();campaign.balance.furnitureDeliverySeconds=.5f;
        campaign.UI.Show("furniture");yield return null;yield return capture.Capture(folder,"01-Furniture-Shop");int before=manager.Money;Check(shop.Buy("table"),"purchase");Check(manager.Money==before-450000-campaign.balance.furnitureShipping,"real wallet debit");Check(!shop.Buy("premium"),"level lock");campaign.UI.Close();yield return new WaitForSecondsRealtime(.7f);
        var r=shop.Records[0];var player=FindFirstObjectByType<PlayerController>();player.enabled=false;
        yield return Walk(player,new Vector3(-19,0,-4));yield return Walk(player,new Vector3(-14.8f,0,-4));Camera.main.transform.LookAt(r.position+Vector3.up*.2f);yield return capture.Capture(folder,"02-Delivered-Package");Check(shop.Pick(r.id),"pickup in receiving area");
        yield return Walk(player,new Vector3(-19,0,-4));yield return Walk(player,new Vector3(-19,0,-.8f));Camera.main.transform.LookAt(new Vector3(-19,1.4f,1.5f));yield return capture.Capture(folder,"03-Carried-Package");Check(shop.UnpackHeld(),"unpack indoors");
        Vector3 p=default;bool found=false;for(float z=1.85f;z>-.8f&&!found;z-=.25f)for(float x=-21.2f;x<-16.8f;x+=.25f){var q=new Vector3(x,0,z);if(shop.CanPlace(r.id,q,0,out _)){p=q;found=true;break;}}
        Check(found,"usable placement space");if(found){Check(shop.BeginBuild(r.id),"begin build");Camera.main.transform.LookAt(p);yield return new WaitForSecondsRealtime(.2f);yield return capture.Capture(folder,"04-Build-Preview");Check(shop.Place(r.id,p,0),"place owned object");Camera.main.transform.LookAt(p+Vector3.up*.6f);yield return null;yield return capture.Capture(folder,"05-Placed-Furniture");}
        campaign.UI.Show("owned");yield return null;yield return capture.Capture(folder,"06-Owned-Furniture");var save=new SaveGameService(Path.Combine(folder,"furniture-proof.json"));Check(save.Save(manager.Capture(),out _),"save");Check(save.Load(out var restored,out _),"load");if(restored!=null)manager.Restore(restored);yield return null;Check(shop.Records.Count==1&&shop.Records[0].status==FurnitureStatus.Placed,"restored ownership");Check(shop.Store(r.id),"reclaim storage");int money=manager.Money;Check(shop.Sell(r.id),"resale");Check(manager.Money==money+270000,"60 percent original price");Check(!shop.Sell(r.id),"duplicate refund rejected");
        File.WriteAllText(Path.Combine(folder,"result.txt"),$"Unity={Application.unityVersion}\nAPI={SystemInfo.graphicsDeviceType}\nResolution={Screen.width}x{Screen.height}\nMainScene={UnityEngine.SceneManagement.SceneManager.GetActiveScene().path}\nErrors={errors.Count}\n"+string.Join("\n",errors)+"\nAutomated public gameplay callbacks and CharacterController walking; no hardware input/FPS claim.\n");Application.logMessageReceived-=Log;Application.Quit(errors.Count==0?0:1);
    }
    IEnumerator Walk(PlayerController p,Vector3 target){var body=p.GetComponent<CharacterController>();float elapsed=0;while(elapsed<20){var v=target-p.transform.position;v.y=0;if(v.magnitude<.16f)yield break;body.Move((v.normalized*3+Vector3.down*2)*Time.fixedDeltaTime);elapsed+=Time.fixedDeltaTime;yield return new WaitForFixedUpdate();}errors.Add("walk timeout "+target);}
    void Log(string message,string stack,LogType type){if(type==LogType.Exception||type==LogType.Error||type==LogType.Assert)errors.Add(message);}
#endif
}
