using System;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class KeyboardRushGame : MonoBehaviour
{
    public event Action ExitRequested;
    private enum State { Menu, Playing, GameOver }
    private State state;
    private readonly string[] words = { "CPU", "MOUSE", "TECLADO", "MONITOR", "INTERNET", "COMPUTADOR", "PROCESSADOR", "MEMORIA", "WINDOWS" };
    private int score, correct;
    private float remaining = 60f;
    private string target = "", typed = "";
    private Keyboard keyboard;
    private AudioSource audioPlayer;
    private AudioClip start, type, confirm, gameOver;
    private GUIStyle style;
    private static Color C(int r,int g,int b,float a=1f) => new Color(r/255f,g/255f,b/255f,a);
    private void Awake()
    {
        audioPlayer = gameObject.AddComponent<AudioSource>();
        audioPlayer.playOnAwake = false;
        audioPlayer.spatialBlend = 0;
        audioPlayer.ignoreListenerPause = true;
        start = Load("snd_start"); type = Load("snd_type"); confirm = Load("snd_confirm"); gameOver = Load("snd_game_over");
    }
    private AudioClip Load(string name) => Resources.Load<AudioClip>("KeyboardRushAudio/" + name);
    private void Play(AudioClip clip) { if (clip != null) audioPlayer.PlayOneShot(clip); }
    private void OnEnable() { BindKeyboard(); }
    private void OnDisable() { if (keyboard != null) keyboard.onTextInput -= OnText; keyboard = null; if (audioPlayer != null) audioPlayer.Stop(); }
    private void BindKeyboard()
    {
        if (keyboard == Keyboard.current) return;
        if (keyboard != null) keyboard.onTextInput -= OnText;
        keyboard = Keyboard.current;
        if (keyboard != null) keyboard.onTextInput += OnText;
    }
    private void ResetRound()
    {
        score = correct = 0; remaining = 60f; typed = target = "";
    }
    private void StartRound()
    {
        audioPlayer.Stop(); ResetRound(); NextWord(); state = State.Playing; Play(start);
    }
    private void NextWord() { target = words[UnityEngine.Random.Range(0, words.Length)]; }
    private void OnText(char ch)
    {
        if (state != State.Playing || char.IsControl(ch)) return;
        if (typed.Length >= 1024) return;
        ch = char.ToUpperInvariant(ch); typed += ch;
        if (typed == target) { score += 100; correct++; typed = ""; NextWord(); Play(confirm); }
        else if (ch >= 'A' && ch <= 'Z') Play(type);
    }
    private void Update()
    {
        BindKeyboard();
        if (state == State.Playing)
        {
            remaining = Mathf.Max(0, remaining - Time.unscaledDeltaTime);
            if (remaining <= 0) { typed = ""; audioPlayer.Stop(); Play(gameOver); state = State.GameOver; return; }
        }
        if (keyboard == null) return;
        bool enter = keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame;
        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            if (state == State.Menu) { ExitRequested?.Invoke(); return; }
            audioPlayer.Stop(); ResetRound(); state = State.Menu; return;
        }
        if (state != State.Playing && enter) { StartRound(); return; }
        if (state == State.Playing && keyboard.backspaceKey.wasPressedThisFrame && typed.Length > 0) typed = typed.Substring(0, typed.Length-1);
    }
    private void Fill(float x,float y,float w,float h,Color color)
    { GUI.color = color; GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture); }
    private void Outline(float x,float y,float w,float h,Color color)
    { Fill(x,y,w,1,color); Fill(x,y+h-1,w,1,color); Fill(x,y,1,h,color); Fill(x+w-1,y,1,h,color); }
    private void Text(float x,float y,string value,float scale)
    {
        GUI.color = Color.white; style.fontSize = Mathf.RoundToInt(16*scale); style.normal.textColor = C(64,255,120);
        GUI.Label(new Rect(x-620,y-34,1240,68),value,style);
    }
    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint) return;
        if (style == null) style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Clip, richText = false };
        Matrix4x4 oldMatrix = GUI.matrix; Color oldColor = GUI.color; int oldDepth = GUI.depth;
        GUI.depth = -1000; GUI.matrix = Matrix4x4.identity;
        Fill(0,0,Screen.width,Screen.height,C(2,7,16));
        float s = Mathf.Min(Screen.width/1366f,Screen.height/768f);
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width-1366*s)/2,(Screen.height-768*s)/2,0),Quaternion.identity,new Vector3(s,s,1));
        const float x=683,y=384; Color green=C(64,255,120);
        Fill(25,18,1316,732,C(20,31,35)); Outline(25,18,1316,732,C(48,62,60));
        Fill(43,36,1280,696,C(6,14,24)); Outline(43,36,1280,696,C(35,51,48));
        Fill(55,48,1256,672,C(2,8,16)); Outline(55,48,1256,672,C(26,43,40));
        for(int sy=58;sy<710;sy+=6) Fill(57,sy,1252,1,C(35,60,54,.12f));
        Text(x,y-180,"KEYBOARD RUSH",2.5f); Fill(230,y-135,906,1,green);
        switch(state)
        {
            case State.Menu:
                Text(x,y-55,"DESAFIO DE DIGITACAO",1.4f); Outline(x-340,y-10,680,68,green);
                Text(x,y+24,"PRESSIONE ENTER PARA JOGAR",1.3f);
                Text(x,y+100,"DIGITE AS PALAVRAS EXIBIDAS ANTES DO TEMPO ACABAR",1);
                Text(x,y+145,"60 SEGUNDOS - 100 PONTOS POR ACERTO",1);
                Text(x,y+205,"ESC - VOLTAR A CENTRAL DE MINIGAMES",1); break;
            case State.Playing:
                Outline(x-300,y-130,280,64,green); Outline(x+20,y-130,280,64,green);
                Text(x-160,y-98,"TEMPO: "+Mathf.CeilToInt(remaining)+" S",1.4f); Text(x+160,y-98,"PONTOS: "+score,1.4f);
                Text(x,y-45,"PALAVRA-ALVO",1); Outline(x-285,y-24,570,66,green); Text(x,y+9,target,2.5f);
                Outline(x-320,y+62,640,68,green);
                string visible = typed.Length > 38 ? typed.Substring(typed.Length-38) : typed;
                Text(x,y+96,"> "+visible+(Time.realtimeSinceStartup%1f<.5f?"_":""),1.4f); break;
            case State.GameOver:
                Text(x,y-90,"FIM DE JOGO",1.8f); Outline(x-340,y-48,680,126,green);
                Text(x,y-15,"PONTUACAO FINAL: "+score,1.4f); Text(x,y+38,"PALAVRAS ACERTADAS: "+correct,1.4f);
                Outline(x-340,y+105,680,45,green); Text(x,y+128,"PRESSIONE ENTER PARA JOGAR NOVAMENTE",1);
                Outline(x-340,y+160,680,45,green); Text(x,y+183,"PRESSIONE ESC PARA VOLTAR AO MENU",1); break;
        }
        GUI.matrix=oldMatrix; GUI.color=oldColor; GUI.depth=oldDepth;
    }
}
