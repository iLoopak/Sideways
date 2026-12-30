using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;

public partial class Drive
{
    void Paragraph(float x,float y,float width,string text,Color color){
        label.font=ui;label.fontSize=19;label.alignment=TextAnchor.UpperLeft;
        label.normal.textColor=color;label.wordWrap=true;
        GUI.Label(new Rect(x,y,width,78),text,label);label.wordWrap=false;
    }
    void KeyButton(float x,float y,float w,string key,string text,int op,bool primary=false,bool enabled=true,int value=0){
        key=Face(key);
        var m=Mouse.current;
        bool hover=enabled&&!pad&&m!=null&&new Rect(x,y,w,46).Contains(PointerPosition(m));
        bool pushed=hover&&m.leftButton.isPressed;
        Color bg=!enabled?legend:pushed?amber:hover?paper:primary?mint:legend;
        Color fg=!enabled?soft:primary||hover?ink:paper;
        RectFill(x,y,w,46,bg);
        float cap=Max(39,14+key.Length*9);
        RectFill(x+8,y+7,cap,32,enabled?fg:panel);
        Type(x+8,y+10,key,19,enabled?bg:soft,cap,ui,TextAnchor.MiddleCenter);
        Type(x+cap+19,y+8,text,21,fg,w-cap-25,ui);
        if(enabled)Field(x,y,w,46,value,op);
    }
    void MiniButton(float x,float y,float w,string text,int op){
        RectFill(x,y,w,41,panel);
        Type(x,y,text,27,paper,w,ui,TextAnchor.MiddleCenter);
        Field(x,y,w,41,0,op);
    }
    void Footer(){
        float y=H-62;
        RectFill(-2000,H-72,5300,73,ink);
        string a=pad?"A":"Enter",b=pad?"B":"Esc";
        bool home=page==Page.Home,result=page==Page.Result;
        bool locked=page==Page.Cars&&Vehicle.All[slot]==Vehicle.RS&&!trial.Open(3)||page==Page.Routes&&!trial.Open(Choice.id);
        string act=page switch{
            Page.Home=>focus==0?"Free drive":focus==5?"Career":focus==6?"Quick play":"Select",
            Page.Grid=>focus==0?(Ridge.Rival(Choice.id)?"Start race":"Start"):focus==1?"Garage":"Change",
            Page.Cars=>working?"Apply":"Select car",
            Page.Pause=>focus==0?"Resume":"Select",Page.Confirm=>focus==0?"Cancel":"Confirm",
            Page.Opening=>"Take slot",Page.Records=>"Next car",Page.Settings=>focus==4?"Controls":"Change",
            Page.Guide=>focus==actions.Length?"Defaults":"Rebind",
            Page.Result=>focus==2?"Garage":focus==3?(trial.shift.Active?"Main menu":"Free drive"):
                trial.shift.Active?((focus==0)==FirstShift.Qualified(trial)?"Career":"Retry"):focus==0?"Retry":NextEntry()<0?"Quick play":"Next route",
            Page.Shift=>focus==ShiftCount-1?"Garage":"Start",
            Page.Routes=>"View grid",_=>"Select"};
        if(page==Page.Guide&&editing){
            KeyButton(51,y,220,pad?"Menu":"Esc","Cancel",1);
            Type(302,y+8,editPad?"Press a driving button. Assigned buttons swap.":"Press a letter or Space. Assigned keys swap.",21,amber,903,ui);
            return;
        }
        KeyButton(51,y,208,pad&&result&&trial.shift.Active?"Menu":b,home?"Quit":result?(trial.shift.Active?"Career":"Free drive"):"Back",1);
        string nav=page switch{Page.Records=>"Change car",Page.Cars=>working?"Part / design":"Browse cars",Page.Guide=>"Row / device",Page.Settings=>"Select / adjust",_=>"Move"};
        if(page!=Page.Opening&&page!=Page.Confirm){
            KeyButton(273,y,256,pad?"D-pad":"Arrows",nav,4,false,true,1);
        }
        if(home){
            KeyButton(543,y,198,"Right",focus==5?"Free drive":"Career",35);
            KeyButton(755,y,205,pad?"X":"Q","Quick play",36);
        }else if(page==Page.Cars){
            if(working)KeyButton(543,y,202,pad?"Y":"V","View",11);
            else{
                KeyButton(543,y,188,"Up","Lineup",5);
                KeyButton(745,y,215,pad?"X":"W","Workshop",8,false,!locked);
            }
        }else if(result){
            KeyButton(543,y,191,pad?"Y":"R","Retry",32);
            if(trial.shift.Active)KeyButton(748,y,212,pad?"B":"F","Free drive",33);
        }else if(page==Page.Pause&&trial.mode==4)KeyButton(543,y,245,Binding(Act.Map),"World map",30);
        else if(page==Page.Grid&&(Choice.id==4||Ridge.Rival(Choice.id)))KeyButton(543,y,285,"Left / right",Choice.id==4?"Sky":"Field",37);
        else if(page==Page.Guide)KeyButton(543,y,296,"Left / right","Device",38);
        else if(page==Page.Routes){
            KeyButton(543,y,187,pad?"LB":"PgUp","Previous",39,false,true,-1);
            KeyButton(745,y,190,pad?"RB":"PgDn","Next",39,false,true,1);
        }
        bool fixedAxis=page==Page.Guide&&editPad&&focus>=controls.Length&&focus<actions.Length;
        bool blocked=locked||fixedAxis||page==Page.Cars&&working&&category<categories.Length&&!owned;
        KeyButton(974,y,254,a,blocked?(fixedAxis?"Fixed axis":"Locked"):act,7,true,!blocked);
    }
    void BindingBoard(){
        float step=(H-197)/(actions.Length+1);
        Type(55,98,"DRIVE",18,mint,245,mono);
        Type(341,98,"KEYBOARD",18,mint,210,mono);
        Type(548,98,"GAMEPAD",18,mint,190,mono);
        for(int i=0;i<=actions.Length;i++){
            float y=130+i*step;
            bool on=i==focus;
            RectFill(51,y,674,step-2,on?paper:panel);
            Type(67,y+(step-26)*.5f,i<actions.Length?actions[i]:"Restore default controls",19,on?ink:paper,258,ui);
            if(i==actions.Length){Field(51,y,674,step,i);break;}
            for(int j=0;j<2;j++){
                float x=332+j*199;
                bool selectedCell=on&&editPad==(j==1);
                if(selectedCell)RectFill(x,y,190,step-2,editing?amber:mint);
                Type(x+10,y+(step-26)*.5f,editing&&selectedCell?"Listening…":j==1?PadLabel(i):KeyLabel(i),19,on?ink:paper,170,ui);
                Field(j==0?51:x,y,j==0?480:194,step,i,40+j);
            }
        }
        Type(778,138,"ON THE ROAD",37,paper,411,display);
        Rail(779,203,347);
        Paragraph(780,231,421,"Select a key or button to change it. Keys already in use swap places.",paper);
        Paragraph(780,314,421,"Arrow keys and analog axes stay available. Esc or Menu pauses the game.",soft);
        Paragraph(780,392,421,"Use 1–4 for timed events, 5–8 for lines, 9 for school and 0 for Riverside Traffic.",soft);
        Paragraph(780,480,421,"At a start, stop and confirm. Use Quick play from home to start any open route.",mint);
        Footer();
    }
}
