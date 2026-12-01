#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using TechStoreSimulator;

public sealed class MenuInteractionRuntimeTests : MonoBehaviour
{
    public static bool Finished;
    static void Check(bool ok,string label){if(!ok)throw new Exception(label);Debug.Log("MENU_INPUT_PASS: "+label);}
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern void keybd_event(byte key,byte scan,uint flags,System.UIntPtr extra);
    IEnumerator Press(byte key)
    {
        keybd_event(key,0,0,System.UIntPtr.Zero);
        yield return new WaitForSecondsRealtime(.15f);
        keybd_event(key,0,2,System.UIntPtr.Zero);
        yield return new WaitForSecondsRealtime(.15f);
    }
    Mouse mouse;
    IEnumerator Click(string title)
    {
        yield return null;Canvas.ForceUpdateCanvases();
        var button=FindObjectsByType<Button>(FindObjectsSortMode.None).Single(b=>b.name==title);
        var position=RectTransformUtility.WorldToScreenPoint(null,button.GetComponent<RectTransform>().TransformPoint(button.GetComponent<RectTransform>().rect.center));
        var hits=new System.Collections.Generic.List<RaycastResult>();EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=position},hits);
        Check(hits.Count>0 && hits[0].gameObject==button.gameObject,"Raycast reaches "+title);
        InputSystem.QueueStateEvent(mouse,new MouseState{position=position});yield return null;yield return null;
        InputSystem.QueueStateEvent(mouse,new MouseState{position=position}.WithButton(MouseButton.Left));yield return null;yield return null;
        InputSystem.QueueStateEvent(mouse,new MouseState{position=position});yield return null;yield return null;
    }
    IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(.5f);
        mouse=InputSystem.AddDevice<Mouse>();
        var manager=GameManager.Instance;var menu=manager.GetComponent<MainMenuUI>();var c=manager.GetComponent<BusinessCampaign>();var player=FindFirstObjectByType<PlayerController>();
        Check(MainMenuUI.IsOpen && Cursor.visible && Cursor.lockState==CursorLockMode.None,"Initial menu cursor");
        int before=manager.Money;menu.NewGame();yield return null;
        Check(c.UIOpen && EventSystem.current.currentInputModule!=null,"Intro has EventSystem and active input module");
        Vector3 pos=player.transform.position;Quaternion rotation=player.transform.rotation;
        yield return Press(0x57);Check(player.transform.position==pos,"Physical W is blocked by intro UI");
        yield return Click("Close");Check(!c.UIOpen && MainMenuUI.IsOpen && manager.Money==before && c.Data.debt==0,"Close returns to main menu without financial changes");
        Check(player.transform.position==pos && player.transform.rotation==rotation,"UI mouse input does not move or turn player");
        menu.NewGame();yield return Click("Start Game / Visit Bank");
        Check(c.Data.started && !MainMenuUI.IsOpen && !c.UIOpen && manager.Money==c.balance.savings && c.Data.debt==0 && c.Data.expenses==0,"Start only grants savings");
        Check(!Cursor.visible && Cursor.lockState==CursorLockMode.Locked,"Gameplay cursor restored: blocked="+StoreUIInput.Blocked+" lock="+Cursor.lockState+" visible="+Cursor.visible+" focused="+Application.isFocused);
        Check(!c.AcceptBankFunding(),"Remote loan rejected");
        menu.ReturnToMainMenu();menu.NewGame();yield return Click("Accept / Skip Tutorial");
        Check(c.Data.tutorial==4 && manager.Money==c.balance.savings && c.Data.debt==0 && c.Data.expenses==0,"Skip does not borrow or charge rent");
        c.UI.Show("overview");yield return null;yield return Press(0x1B);
        Check(!c.UIOpen && !MainMenuUI.IsOpen && Cursor.lockState==CursorLockMode.Locked,"Escape closes modal first");
        yield return Press(0x1B);Check(MainMenuUI.IsOpen && Cursor.visible,"Escape opens pause");yield return Press(0x1B);Check(!MainMenuUI.IsOpen && !Cursor.visible,"Escape resumes");
        var map=FindFirstObjectByType<TechStoreMiniMap>();map.SetExpanded(true);yield return null;Check(Cursor.visible && StoreUIInput.Blocked,"Map releases cursor");yield return Press(0x1B);Check(!map.Expanded && !StoreUIInput.Blocked,"Escape closes map");
        var bank=FindObjectsByType<BusinessStation>(FindObjectsSortMode.None).Single(b=>b.kind==BusinessStation.Kind.Bank);
        var body=player.GetComponent<CharacterController>();body.enabled=false;player.transform.position=bank.transform.position+new Vector3(0,0,-2);body.enabled=true;
        bank.Interact();yield return Click("Accept Loan and Lease");
        Check(c.Data.debt==c.balance.loan && c.Data.bankFundingAccepted && manager.Money==c.balance.savings+c.balance.loan-c.balance.monthlyRent,"Bank funds loan and lease only in person");
        int funded=manager.Money;yield return Click("Accept Loan and Lease");Check(manager.Money==funded,"Repeated bank click cannot duplicate loan");
        yield return Click("Close");Check(!c.UIOpen && !Cursor.visible,"Bank closes and restores gameplay");
        pos=player.transform.position;yield return Press(0x57);Check(Vector3.Distance(pos,player.transform.position)>.05f,"Physical W moves player after closing UI");
        InputSystem.RemoveDevice(mouse);Finished=true;Debug.Log("MENU_INPUT_TESTS_COMPLETE");
    }
}
#endif
