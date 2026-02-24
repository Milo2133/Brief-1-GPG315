using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEditor;
using UnityEditor.VersionControl;


public class EmiliioUretaEditor : EditorWindow
{
 public bool showWindow = false;
 public bool projectionSetting = false;
 
 Light directLight;
 Color myColour = Color.white;
 Vector3 Shapesize = new Vector3(1, 1, 1);
 Vector3 shapePosition = new Vector3(0, 0, 0);

 Camera mycam;
 Transform target;
 public Vector3 selectedObject;
 
 private int lightOptions = 0;
 private int typesOfShape = 0;  
 string[] options = new String[] { "Sphere", "Capsuel", "Cube", "Cylinder" };
 string[] lightTypes = new String[]{"Directional", "Spot","Point" ,"Area"};

 [MenuItem("Emilio Ureta/Window")]
 
 public static void ShowWindow()
 {
  GetWindow<EmiliioUretaEditor>("Emilio's Editor Window");
 }


 public static void DuplicateWindows()
 {
  CreateWindow<EmiliioUretaEditor>("Emilio's Editor Window");
 }

 [MenuItem("Emilio Ureta/Undo")]

 public static void UndoWindow()
 {
  Undo.DestroyObjectImmediate(Selection.activeGameObject);
 }
 
 
 
 public void OnGUI()
 {
  if (GUILayout.Button("Duplicate Window"))
  {
   DuplicateWindows();
  }

  if (mycam = EditorGUILayout.ObjectField("My Camera", mycam, typeof(Camera), true) as Camera)
  {
   mycam.fieldOfView = EditorGUILayout.FloatField("Field of View", mycam.fieldOfView);
   { 
    projectionSetting = GUILayout.Toggle(projectionSetting, "Change Projection Setting");
    {
     if (projectionSetting)
     {
      mycam.orthographic = true;
     }

     if (!projectionSetting)
     {
      mycam.orthographic = false;
     }
    }
   }
  }

  if (directLight = EditorGUILayout.ObjectField("Direct Light", directLight, typeof(Light), true) as Light)
  {
   EditorGUILayout.LabelField("Light Colour",EditorStyles.boldLabel);
   directLight.color = EditorGUILayout.ColorField("Colour" , directLight.color);
   
   lightOptions = EditorGUILayout.Popup("Light Options", lightOptions, lightTypes);
   {
    if(lightOptions == 0)
    {
     directLight.type = LightType.Directional;
    }
    if(lightOptions == 1)
     {
      directLight.type = LightType.Spot;
     }
    if(lightOptions == 2)
     {
      directLight.type = LightType.Point;
     }
    if(lightOptions == 3)
      directLight.type = LightType.Area;
    
    directLight.transform.position = EditorGUILayout.Vector3Field("Light Position",directLight.transform.position);
   }
  }
  
  showWindow = GUILayout.Toggle(showWindow, "Show Window");

  if (showWindow)
  {
   GUILayout.Label("Shapes", EditorStyles.boldLabel);
   typesOfShape = EditorGUILayout.Popup("Options Shapes", typesOfShape, options);
   {
    Shapesize = EditorGUILayout.Vector3Field("Size", Shapesize);
    shapePosition = EditorGUILayout.Vector3Field("Position", shapePosition);

    if (typesOfShape == 0)
     if (GUILayout.Button("Spawn Sphere"))
     {
      var g = GameObject.CreatePrimitive(PrimitiveType.Sphere);
      g.transform.localScale = new Vector3(Shapesize.x, Shapesize.y, Shapesize.z);
      g.transform.position = new Vector3(shapePosition.x, shapePosition.y, shapePosition.z);
     }
   if (typesOfShape == 1)
     if (GUILayout.Button("Spawn Capsule"))
     {
      var g = GameObject.CreatePrimitive(PrimitiveType.Capsule);
      g.transform.localScale = new Vector3(Shapesize.x, Shapesize.y, Shapesize.z);
      g.transform.position = new Vector3(shapePosition.x, shapePosition.y, shapePosition.z);
     }

    if (typesOfShape == 2)
     if (GUILayout.Button("Spawn Cube"))
     {
      var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
      g.transform.localScale = new Vector3(Shapesize.x, Shapesize.y, Shapesize.z);
      g.transform.position = new Vector3(shapePosition.x, shapePosition.y, shapePosition.z);
     }

    if (typesOfShape == 3)
     if (GUILayout.Button("Spawn Cylinder"))
     {
      var g = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
      g.transform.localScale = new Vector3(Shapesize.x, Shapesize.y, Shapesize.z);
      g.transform.position = new Vector3(shapePosition.x, shapePosition.y, shapePosition.z);
     }

    if (GUILayout.Button("Reset Size"))
    {
     Shapesize = new Vector3(1f, 1f, 1f);
    }

    if (GUILayout.Button("Reset Position"))
    {
     shapePosition = new Vector3(0f, 0f, 0f);
    }
   }
  }
 }
}