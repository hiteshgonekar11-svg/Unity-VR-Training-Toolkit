using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using Gonekar.Training;

namespace Gonekar.Sorting
{
    [RequireComponent(typeof(TrainingManager))]
    public class SortingStation : MonoBehaviour
    {
        TrainingManager manager;
        RectTransform panel;
        Font font;
        static readonly Color Ink = new Color32(16,30,52,255);
        static readonly Color Slate = new Color32(43,65,94,255);
        static readonly Color Teal = new Color32(0,116,107,255);

        void Awake()
        {
            manager = GetComponent<TrainingManager>();
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Camera cam = Camera.main;
            if (!cam)
            {
                cam = new GameObject("Preview Camera", typeof(Camera)).GetComponent<Camera>();
                cam.tag = "MainCamera";
                cam.transform.position = new Vector3(0,1.5f,0);
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color32(6,15,30,255);
                cam.fieldOfView = 52;
            }
            if (!FindFirstObjectByType<EventSystem>())
            {
                var events = new GameObject("UI Events", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
                events.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
                events.AddComponent<StandaloneInputModule>();
#endif
            }
            var canvas = new GameObject("Sorting Panel",typeof(RectTransform),typeof(Canvas),typeof(GraphicRaycaster)).GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = cam;
            var xrRaycaster = System.Type.GetType(
                "UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster, Unity.XR.Interaction.Toolkit");
            if (xrRaycaster != null) canvas.gameObject.AddComponent(xrRaycaster);
            panel = (RectTransform)canvas.transform;
            panel.SetParent(transform,false);
            panel.localScale = Vector3.one * .0016f;
            panel.sizeDelta = new Vector2(1000,600);
            panel.gameObject.AddComponent<Image>().color = Ink;
            manager.changed.AddListener(Draw);
        }

        RectTransform Box(string name, Transform parent,float x,float y,float w,float h)
        {
            var rect = (RectTransform)new GameObject(name,typeof(RectTransform)).transform;
            rect.SetParent(parent,false);
            rect.anchoredPosition = new Vector2(x,y);
            rect.sizeDelta = new Vector2(w,h);
            return rect;
        }

        void Label(RectTransform rect,string value,int size,string hindiKey = null)
        {
            if (manager.hindi && hindiKey != null)
            {
                var image = rect.gameObject.AddComponent<RawImage>();
                image.texture = Resources.Load<Texture2D>("GonekarSorting/"+hindiKey);
                image.raycastTarget = false;
                return;
            }
            var text = rect.gameObject.AddComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.text = value;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
        }

        void Action(float x,float y,string title,string key,UnityAction click,Color color,bool enabled = true)
        {
            var rect = Box(title,panel,x,y,258,80);
            var bg = rect.gameObject.AddComponent<Image>();
            bg.color = color;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = bg;
            button.interactable = enabled;
            button.onClick.AddListener(click);
            Label(Box("Label",rect,0,0,250,72),title,27,key);
        }

        void Shape(float x,string id)
        {
            var rect = Box(id,panel,x,0,132,132);
            var image = rect.gameObject.AddComponent<RawImage>();
            image.texture = Resources.Load<Texture2D>("GonekarSorting/"+id);
            var target = rect.gameObject.AddComponent<TrainingTarget>();
            target.manager = manager;
            target.targetId = id;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(target.Activate);
        }

        void Draw()
        {
            foreach (Transform child in panel)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
            var s = manager.State;
            Label(Box("Progress",panel,-210,235,520,60),$"SORTING   /   {s.Index+1}  of  {s.Count}",26);
            Action(326,233,manager.hindi ? "English" : "Hindi",null,manager.ToggleLanguage,Slate);
            Label(Box("Prompt",panel,0,140,940,86),s.Finished ? "Lesson complete" : manager.Prompt,
                36,s.Finished ? "done" : "step"+s.Index);
            if (s.Finished)
            {
                Label(Box("Score",panel,0,0,600,120),$"{s.Score} / {s.Total}",78);
                Action(0,-210,"Restart","restart",manager.Restart,Teal);
                return;
            }
            if (s.Current.Interaction) { Shape(-160,"square"); Shape(160,"circle"); }
            if (s.Current.Quiz)
            {
                for (int i=0;i<manager.Choices.Length;i++)
                {
                    int choice = i;
                    Action((i-1)*300,0,manager.Choices[i],"q"+s.Index+"_"+i,
                        ()=>manager.Answer(choice),Slate,!s.Ready);
                }
            }
            if (s.Retry || (s.Ready && (s.Current.Quiz || s.Current.Interaction)))
                Label(Box("Feedback",panel,0,-120,250,72),s.Retry?"Try again":"Correct",28,s.Retry?"retry":"ok");
            Action(-326,-225,"Previous","back",manager.Previous,Slate,s.Index>0);
            Label(Box("Score",panel,0,-225,260,60),$"{s.Score} / {s.Total}",30);
            bool last = s.Index == s.Count-1;
            Action(326,-225,last?"Finish":"Next",last?"finish":"next",manager.Next,Teal,s.Ready);
        }
    }
}

