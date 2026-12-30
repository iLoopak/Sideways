using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using B=UnityEngine.InputSystem.LowLevel.GamepadButton;

// Driving bindings only. Menu controls, steering axes and the fallback
// arrow keys always remain available, including while editing a binding.
public partial class Drive
{
    enum Act { Map, Enter, Retry, Return, Slide, Sky, Traffic, Practice, Ghost, Left, Right, Gas, Brake }
    static readonly string[] actions={"World map","Enter event","Retry / repair","Free drive","Handbrake","Change sky","Traffic / Chain trigger","Continuous","Personal ghost","Steer left","Steer right","Accelerate","Brake / reverse"};
    static readonly Key[] defaults={Key.M,Key.E,Key.R,Key.F,Key.Space,Key.C,Key.T,Key.G,Key.H,Key.A,Key.D,Key.W,Key.S};
    static readonly B[] buttons={B.Select,B.DpadUp,B.North,B.East,B.South,B.DpadRight,B.West,B.LeftShoulder,B.RightShoulder};
    static readonly string[] caps={"View","D-up","Y","B","A","D-right","X","LB","RB","Left stick","Left stick","RT","LT"};
    readonly Key[] driveKeys=(Key[])defaults.Clone();
    readonly B[] controls=(B[])buttons.Clone();
    const string KeyProfile="svit.openroads.keys.1",PadProfile="svit.openroads.pad.1";
    bool editing,editPad;
    static bool Allowed(Key k)=>(k>=Key.A&&k<=Key.Z)||k==Key.Space;
    // Physical keys are stable in storage. The printed letter follows
    // the active keyboard layout, including the Czech Y / Z swap.
    readonly string[] keyText=new string[defaults.Length];
    Keyboard hintKeyboard;
    string keyboardLayout;
    void RefreshKeyText(Keyboard kb){
        hintKeyboard=kb;keyboardLayout=kb?.keyboardLayout;
        for(int i=0;i<driveKeys.Length;i++){
            Key k=driveKeys[i];
            string text=kb?[k].displayName;
            keyText[i]=k==Key.Space?"Space":text?.Length==1?text.ToUpperInvariant():k.ToString();
        }
    }
    void LoadControls(){
        bool valid=true;
        for(int i=0;i<driveKeys.Length;i++){
            driveKeys[i]=(Key)PlayerPrefs.GetInt(KeyProfile+i,(int)defaults[i]);
            valid&=Allowed(driveKeys[i])&&System.Array.IndexOf(driveKeys,driveKeys[i],0,i)<0;
        }
        if(!valid)defaults.CopyTo(driveKeys,0);
        valid=true;
        for(int i=0;i<controls.Length;i++){
            controls[i]=(B)PlayerPrefs.GetInt(PadProfile+i,(int)buttons[i]);
            valid&=System.Array.IndexOf(buttons,controls[i])>=0&&System.Array.IndexOf(controls,controls[i],0,i)<0;
        }
        if(!valid)buttons.CopyTo(controls,0);
        RefreshKeyText(Keyboard.current);
    }
    void SaveControls(){
        RefreshKeyText(Keyboard.current);
        for(int i=0;i<driveKeys.Length;i++)PlayerPrefs.SetInt(KeyProfile+i,(int)driveKeys[i]);
        for(int i=0;i<controls.Length;i++)PlayerPrefs.SetInt(PadProfile+i,(int)controls[i]);
        PlayerPrefs.Save();
    }
    string PadLabel(int i)=>Face(i>=controls.Length?caps[i]:caps[System.Array.IndexOf(buttons,controls[i])]);
    string KeyLabel(int i)=>keyText[i];
    string Face(string key){
        if(!pad||Gamepad.current is not UnityEngine.InputSystem.DualShock.DualShockGamepad)return key;
        return key switch{
            "A"=>"Cross","B"=>"Circle","X"=>"Square","Y"=>"Triangle","View"=>"Share",
            "Menu"=>"Options","LB"=>"L1","RB"=>"R1","RT"=>"R2","LT"=>"L2","LS"=>"L3","RS"=>"R3",_=>key};
    }
    string Binding(Act a)=>pad?PadLabel((int)a):KeyLabel((int)a);
    bool Press(Act a,Keyboard k,Gamepad g)=>k?[driveKeys[(int)a]].wasPressedThisFrame==true || g?[controls[(int)a]].wasPressedThisFrame==true;
    void EditControl(){
        if(focus==actions.Length){defaults.CopyTo(driveKeys,0);buttons.CopyTo(controls,0);SaveControls();}
        else if(!editPad||focus<controls.Length)editing=true;
    }
    void BindInput(Keyboard k,Gamepad g,Mouse mouse){
        if(k?.escapeKey.wasPressedThisFrame==true||g?.startButton.wasPressedThisFrame==true||mouse?.leftButton.wasPressedThisFrame==true){editing=false;return;}
        if(editPad){
            if(g==null)return;
            foreach(B b in buttons)if(g[b].wasPressedThisFrame){
                int old=System.Array.IndexOf(controls,b);
                controls[old]=controls[focus];controls[focus]=b;
                editing=false;SaveControls();return;
            }
        }else if(k!=null){
            foreach(var key in k.allKeys)if(key.wasPressedThisFrame&&Allowed(key.keyCode)){
                int old=System.Array.IndexOf(driveKeys,key.keyCode);
                if(old>=0)driveKeys[old]=driveKeys[focus];
                driveKeys[focus]=key.keyCode;editing=false;SaveControls();return;
            }
        }
    }
}
