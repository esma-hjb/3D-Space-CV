using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CVSceneBuilderWindow : EditorWindow
{
    private CVData cvData;
    private GameObject characterPrefab;
    private RuntimeAnimatorController characterAnimator;
    private Color spaceSkyColor = new Color(0.06f, 0.08f, 0.18f); // Koyu Uzay Laciverti
    private Color moonGroundColor = new Color(0.75f, 0.78f, 0.85f); // Ay Yüzeyi Grisi
    private float stationRadius = 5.5f;

    [MenuItem("Tools/3D Uzay CV Kurucu")]
    public static void ShowWindow()
    {
        GetWindow<CVSceneBuilderWindow>("3D Uzay CV Kurucu");
    }

    private void OnGUI()
    {
        GUILayout.Label("WebGL 3D Uzay CV Kurulumu", EditorStyles.boldLabel);
        EditorGUILayout.Space(5);

        cvData = (CVData)EditorGUILayout.ObjectField("CV Veri Dosyası (ScriptableObject)", cvData, typeof(CVData), false);
        characterPrefab = (GameObject)EditorGUILayout.ObjectField("Astronot / Karakter Modelin", characterPrefab, typeof(GameObject), false);
        characterAnimator = (RuntimeAnimatorController)EditorGUILayout.ObjectField("Animator Controller (Opsiyonel)", characterAnimator, typeof(RuntimeAnimatorController), false);

        EditorGUILayout.Space(10);
        GUILayout.Label("Uzay Atmosferi Ayarları", EditorStyles.boldLabel);
        spaceSkyColor = EditorGUILayout.ColorField("Uzay Arkaplan Rengi", spaceSkyColor);
        moonGroundColor = EditorGUILayout.ColorField("Ay Yüzeyi / Platform Rengi", moonGroundColor);
        stationRadius = EditorGUILayout.Slider("İstasyonların Uzaklığı", stationRadius, 3f, 12f);

        EditorGUILayout.Space(15);

        if (GUILayout.Button("Uzay Sahnesini Tek Tıkla Kur!", GUILayout.Height(40)))
        {
            if (cvData == null)
            {
                EditorUtility.DisplayDialog("Eksik Veri!", "Lütfen önce bir CVData dosyası oluşturup buraya sürükleyin.", "Tamam");
                return;
            }
            BuildSpaceScene();
        }
    }

    private void BuildSpaceScene()
    {
        GameObject existingRoot = GameObject.Find("Space_CV_Root");
        if (existingRoot != null) Undo.DestroyObjectImmediate(existingRoot);

        GameObject root = new GameObject("Space_CV_Root");
        Undo.RegisterCreatedObjectUndo(root, "Uzay CV Sahnesi Oluştur");

        // 1. Kamera & Uzay Gökyüzü
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            cam = camObj.AddComponent<Camera>();
            camObj.tag = "MainCamera";
            camObj.AddComponent<AudioListener>();
        }
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = spaceSkyColor;
        cam.transform.position = new Vector3(0f, 8.5f, -12.5f);
        cam.transform.LookAt(new Vector3(0f, 0.5f, 0f));

        // 2. Ay Yüzeyi Platformu
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ground.name = "Moon_Platform";
        ground.transform.SetParent(root.transform);
        ground.transform.position = new Vector3(0f, -0.5f, 0f);
        ground.transform.localScale = new Vector3(20f, 0.5f, 20f);
        ApplyColor(ground, moonGroundColor);

        // 3. Karakter (Astronot)
        GameObject playerObj;
        if (characterPrefab != null)
        {
            playerObj = (GameObject)PrefabUtility.InstantiatePrefab(characterPrefab);
            playerObj.name = "Space_Player";
        }
        else
        {
            playerObj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            playerObj.name = "Space_Player_Placeholder";
            ApplyColor(playerObj, new Color(1f, 0.55f, 0.2f));
        }

        playerObj.transform.SetParent(root.transform);
        playerObj.transform.position = new Vector3(0f, 0f, 0f);
        playerObj.tag = "Player";

        if (playerObj.GetComponent<CharacterController>() == null)
        {
            CharacterController cc = playerObj.AddComponent<CharacterController>();
            cc.center = new Vector3(0f, 1f, 0f);
            cc.height = 2f;
        }
        if (playerObj.GetComponent<SpacePlayerController>() == null)
        {
            playerObj.AddComponent<SpacePlayerController>();
        }
        Animator anim = playerObj.GetComponent<Animator>();
        if (anim == null) anim = playerObj.AddComponent<Animator>();
        if (characterAnimator != null) anim.runtimeAnimatorController = characterAnimator;

        // 4. EventSystem & UI Canvas
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        GameObject canvasObj = new GameObject("CV_UI_Canvas");
        canvasObj.transform.SetParent(root.transform);
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        CVManager manager = canvasObj.AddComponent<CVManager>();
        manager.cvData = cvData;

        // Sağ tarafta şık Bilgi Paneli
        GameObject panelObj = new GameObject("Info_Panel");
        panelObj.transform.SetParent(canvasObj.transform, false);
        RectTransform panelRect = panelObj.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(1f, 0.5f);
        panelRect.anchorMax = new Vector2(1f, 0.5f);
        panelRect.pivot = new Vector2(1f, 0.5f);
        panelRect.anchoredPosition = new Vector2(-40f, 0f);
        panelRect.sizeDelta = new Vector2(460f, 620f);
        panelObj.AddComponent<Image>().color = new Color(0.1f, 0.14f, 0.24f, 0.94f);

        Font defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (defaultFont == null) defaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

        GameObject titleObj = new GameObject("Title_Text");
        titleObj.transform.SetParent(panelObj.transform, false);
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchoredPosition = new Vector2(0f, -45f);
        titleRect.anchorMin = new Vector2(0.08f, 1f);
        titleRect.anchorMax = new Vector2(0.85f, 1f);
        titleRect.sizeDelta = new Vector2(0f, 50f);
        Text titleText = titleObj.AddComponent<Text>();
        titleText.font = defaultFont;
        titleText.fontSize = 30;
        titleText.fontStyle = FontStyle.Bold;
        titleText.color = Color.white;
        titleText.text = "Başlık";

        GameObject photoObj = new GameObject("Photo_Image");
        photoObj.transform.SetParent(panelObj.transform, false);
        RectTransform photoRect = photoObj.AddComponent<RectTransform>();
        photoRect.anchorMin = new Vector2(0.1f, 0.52f);
        photoRect.anchorMax = new Vector2(0.9f, 0.85f);
        photoRect.offsetMin = Vector2.zero;
        photoRect.offsetMax = Vector2.zero;
        Image photoImg = photoObj.AddComponent<Image>();

        GameObject descObj = new GameObject("Description_Text");
        descObj.transform.SetParent(panelObj.transform, false);
        RectTransform descRect = descObj.AddComponent<RectTransform>();
        descRect.anchorMin = new Vector2(0.08f, 0.06f);
        descRect.anchorMax = new Vector2(0.92f, 0.48f);
        descRect.offsetMin = Vector2.zero;
        descRect.offsetMax = Vector2.zero;
        Text descText = descObj.AddComponent<Text>();
        descText.font = defaultFont;
        descText.fontSize = 20;
        descText.color = new Color(0.88f, 0.92f, 1f);
        descText.text = "Açıklama metni burada görünecek.";

        manager.infoPanel = panelObj;
        manager.titleText = titleText;
        manager.descriptionText = descText;
        manager.photoImage = photoImg;
        panelObj.SetActive(false);

        // 5. CV İstasyonlarını (Quaternius Modellerini) Çember Şeklinde Diz
        GameObject stationsParent = new GameObject("CV_Space_Stations");
        stationsParent.transform.SetParent(root.transform);

        int count = cvData.sections.Count;
        for (int i = 0; i < count; i++)
        {
            CVSection section = cvData.sections[i];
            float angle = ((float)i / Mathf.Max(1, count)) * Mathf.PI * 2f;
            Vector3 pos = new Vector3(
                Mathf.Sin(angle) * stationRadius,
                0.5f,
                Mathf.Cos(angle) * stationRadius
            );

            GameObject stationObj;
            if (section.custom3DModel != null)
            {
                stationObj = (GameObject)PrefabUtility.InstantiatePrefab(section.custom3DModel);
            }
            else
            {
                stationObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
                ApplyColor(stationObj, section.fallbackColor);
            }

            stationObj.name = $"Station_{section.buttonTitle}";
            stationObj.transform.SetParent(stationsParent.transform);
            stationObj.transform.position = pos;

            // Etkileşim Trigger Alanı
            SphereCollider trigger = stationObj.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 2.2f;

            SpaceCVPoint pointScript = stationObj.AddComponent<SpaceCVPoint>();
            pointScript.sectionIndex = i;
            pointScript.manager = manager;

            // Üzerinde yüzen 3D yazı
            GameObject labelObj = new GameObject("Label");
            labelObj.transform.SetParent(stationObj.transform);
            labelObj.transform.localPosition = new Vector3(0f, 2.8f, 0f);
            TextMesh tm = labelObj.AddComponent<TextMesh>();
            tm.text = section.buttonTitle;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.fontSize = 40;
            tm.characterSize = 0.08f;
            tm.color = Color.white;
        }

        Debug.Log("Uzay Temalı 3D CV sahnesi başarıyla kuruldu! Play'e basıp WASD ile istasyonlara gidebilirsin.");
    }

    private void ApplyColor(GameObject obj, Color color)
    {
        Renderer rend = obj.GetComponent<Renderer>();
        if (rend != null)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            Material mat = new Material(shader);
            mat.color = color;
            rend.sharedMaterial = mat;
        }
    }
}