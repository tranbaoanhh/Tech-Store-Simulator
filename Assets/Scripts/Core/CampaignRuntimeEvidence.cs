using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TechStoreSimulator;
using UnityEngine;

// Opt-in integration harness. All logic is excluded from non-development players.
public sealed class CampaignRuntimeEvidence : MonoBehaviour
{
#if UNITY_EDITOR || DEVELOPMENT_BUILD
    readonly List<string> errors=new List<string>();
    IEnumerator Start()
    {
        var args=Environment.GetCommandLineArgs();int index=Array.IndexOf(args,"-campaign-evidence");if(index<0)yield break;
        string folder=args[index+1];Directory.CreateDirectory(folder);Application.runInBackground=true;Application.logMessageReceived+=Log;
        yield return new WaitForSecondsRealtime(2);
        var manager=GameManager.Instance;var campaign=manager.GetComponent<BusinessCampaign>();var menu=manager.GetComponent<MainMenuUI>();var capture=FindFirstObjectByType<TechStoreRuntimeEvidence>();
        yield return capture.Capture(folder,"01-Menu");menu.NewGame();yield return null;yield return capture.Capture(folder,"02-Story-Contract");menu.BeginAcceptedCampaign();yield return new WaitForSecondsRealtime(.4f);yield return capture.Capture(folder,"03-Startup-Store");
        campaign.balance.deliverySeconds=.5f;campaign.balance.customerInterval=5;
        campaign.UI.Show("supplier");yield return null;yield return capture.Capture(folder,"04-Supplier");
        bool ordered=campaign.Order(new Dictionary<string,int>{{"mouse",2},{"keyboard",1}});campaign.UI.Close();yield return new WaitForSecondsRealtime(.7f);
        var player=FindFirstObjectByType<PlayerController>();player.enabled=false;
        yield return Walk(player,new Vector3(-19,0,-4));yield return Walk(player,new Vector3(-14.8f,0,-4));Camera.main.transform.LookAt(campaign.loadingPoint+Vector3.up*.3f);yield return capture.Capture(folder,"05-Receiving-Boxes");
        var box=campaign.Data.shipments.Find(s=>s.productId=="mouse");bool picked=campaign.PickBox(box.id)&&campaign.OpenHeld();
        player.transform.rotation=Quaternion.Euler(0,270,0);Camera.main.transform.localRotation=Quaternion.identity;
        yield return Walk(player,new Vector3(-19,0,-4));yield return Walk(player,new Vector3(-19,0,-1));yield return Walk(player,new Vector3(-17.6f,0,-.8f));
        Camera.main.transform.LookAt(new Vector3(-16.65f,1.25f,-.8f));yield return capture.Capture(folder,"06-Carrying-To-Shelf");bool stocked=campaign.StockHeld("mouse")&&campaign.StockHeld("mouse");campaign.RecycleHeld();yield return capture.Capture(folder,"07-Stocked-Shelf");
        campaign.ToggleStore();CheckoutTicket ticket=null;float time=0;
        while(time<85){ticket=campaign.Front;if(ticket!=null&&campaign.AtCounter(ticket))break;time+=Time.deltaTime;yield return null;}
        bool arrived=ticket!=null&&campaign.AtCounter(ticket);int before=manager.Money;if(campaign.Data.open)campaign.ToggleStore();
        if(arrived)
        {
            campaign.UI.Show("checkout");yield return null;yield return capture.Capture(folder,"08-Manual-Checkout");campaign.Scan();campaign.Receive();var product=manager.Products.GetProduct(ticket.productId);int change=ticket.tender-product.price;
            bool paid=ticket.card?campaign.PayCard(product.price):campaign.Pay(change);bool duplicate=ticket.card?campaign.PayCard(product.price):campaign.Pay(change);if(!paid||duplicate)errors.Add("Checkout did not commit exactly once");yield return null;yield return capture.Capture(folder,"09-Payment-Recorded");campaign.UI.Close();
        }
        else errors.Add("No physical customer reached checkout within 85 seconds");
        var save=new SaveGameService(Path.Combine(folder,"isolated-campaign-save.json"));bool saved=save.Save(manager.Capture(),out string message);bool loaded=save.Load(out var data,out message);int wallet=manager.Money;
        if(loaded){manager.Restore(data);yield return null;if(manager.Money!=wallet)errors.Add("Wallet changed during load");}
        File.WriteAllText(Path.Combine(folder,"runtime-result.txt"),$"Scene: {UnityEngine.SceneManagement.SceneManager.GetActiveScene().path}\nUnity: {Application.unityVersion}\nGraphics: {SystemInfo.graphicsDeviceType}\nResolution: {Screen.width}x{Screen.height}\nOrdered: {ordered}\nPicked/opened physical box: {picked}\nStocked two units: {stocked}\nNPC arrived physically: {arrived}\nServed: {campaign.Data.served}\nRevenue: {manager.Finance.Revenue}\nMoney before checkout: {before}\nMoney after checkout: {wallet}\nSave/load: {saved}/{loaded}\nShelf mouse stock: {manager.Products.GetStock("mouse")}\nErrors: {errors.Count}\nFPS not validated (hidden window).\n"+string.Join("\n",errors));
        Application.Quit(errors.Count==0&&ordered&&picked&&stocked&&saved&&loaded&&campaign.Data.served>0?0:1);
    }
    IEnumerator Walk(PlayerController player,Vector3 target)
    {
        var controller=player.GetComponent<CharacterController>();float elapsed=0;
        while(Vector2.Distance(new Vector2(player.transform.position.x,player.transform.position.z),new Vector2(target.x,target.z))>.15f && elapsed<8)
        {
            Vector3 direction=target-player.transform.position;direction.y=0;controller.Move((direction.normalized*3.5f+Vector3.down*4)*Time.fixedDeltaTime);elapsed+=Time.fixedDeltaTime;yield return new WaitForFixedUpdate();
        }
        if(elapsed>=8)errors.Add("Walking route blocked at "+player.transform.position+" target "+target);
    }
    void Log(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)errors.Add(message+"\n"+stack);}
    void OnDestroy(){Application.logMessageReceived-=Log;}
#endif
}
