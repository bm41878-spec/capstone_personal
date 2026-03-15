#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

namespace DimensionRift.Utils
{
    /// <summary>
    /// 에디터 유틸리티 - 프로젝트 초기 설정 자동화
    /// Unity 메뉴바 → DimensionRift에서 접근 가능
    /// </summary>
    public class ProjectSetupEditor
    {
        [MenuItem("DimensionRift/Setup Layers and Tags")]
        public static void SetupLayersAndTags()
        {
            // 태그 추가
            AddTag("Enemy");
            AddTag("Boss");
            AddTag("Ground");
            AddTag("Platform");
            AddTag("Item");
            AddTag("DamageZone");

            Debug.Log("[DimensionRift] 태그 설정 완료! 레이어는 수동으로 설정해주세요:");
            Debug.Log("Layer 6: Player");
            Debug.Log("Layer 7: Enemy");
            Debug.Log("Layer 8: Ground");
            Debug.Log("Layer 9: Platform");
            Debug.Log("Layer 10: Projectile");
            Debug.Log("Layer 11: EnemyProjectile");
            Debug.Log("Layer 12: Item");
        }

        [MenuItem("DimensionRift/Create Scene Hierarchy/Main Menu")]
        public static void CreateMainMenuHierarchy()
        {
            // Canvas
            GameObject canvas = CreateCanvas("MainMenuCanvas");

            // 메인 메뉴 패널
            GameObject mainPanel = CreatePanel(canvas.transform, "MainMenuPanel");
            CreateText(mainPanel.transform, "TitleText", "차원의 균열", 60, TextAnchor.MiddleCenter,
                new Vector2(0, 100));
            CreateButton(mainPanel.transform, "StartButton", "게임 시작", new Vector2(0, 0));
            CreateButton(mainPanel.transform, "SettingsButton", "설정", new Vector2(0, -70));
            CreateButton(mainPanel.transform, "QuitButton", "게임 종료", new Vector2(0, -140));

            // 설정 패널
            GameObject settingsPanel = CreatePanel(canvas.transform, "SettingsPanel");
            settingsPanel.SetActive(false);
            CreateText(settingsPanel.transform, "SettingsTitle", "설정", 40, TextAnchor.MiddleCenter,
                new Vector2(0, 150));
            CreateSlider(settingsPanel.transform, "MasterVolumeSlider", "마스터 볼륨", new Vector2(0, 50));
            CreateSlider(settingsPanel.transform, "BGMVolumeSlider", "BGM 볼륨", new Vector2(0, -20));
            CreateSlider(settingsPanel.transform, "SFXVolumeSlider", "SFX 볼륨", new Vector2(0, -90));
            CreateButton(settingsPanel.transform, "SettingsBackButton", "뒤로", new Vector2(0, -180));

            // MainMenuUI 컴포넌트 추가
            canvas.AddComponent<UI.MainMenuUI>();

            Debug.Log("[DimensionRift] 메인 메뉴 씬 계층 생성 완료!");
        }

        [MenuItem("DimensionRift/Create Scene Hierarchy/Game HUD")]
        public static void CreateGameHUDHierarchy()
        {
            GameObject canvas = CreateCanvas("GameHUDCanvas");

            // 체력바 (왼쪽 위)
            GameObject healthGroup = CreatePanel(canvas.transform, "HealthGroup");
            RectTransform healthRT = healthGroup.GetComponent<RectTransform>();
            healthRT.anchorMin = new Vector2(0, 1);
            healthRT.anchorMax = new Vector2(0, 1);
            healthRT.pivot = new Vector2(0, 1);
            healthRT.anchoredPosition = new Vector2(20, -20);
            healthRT.sizeDelta = new Vector2(300, 40);

            // 골드 (오른쪽 위)
            CreateText(canvas.transform, "GoldText", "0 G", 24, TextAnchor.UpperRight,
                new Vector2(-20, -20), new Vector2(1, 1), new Vector2(1, 1));

            // 쿨타임 (왼쪽 아래)
            CreateText(canvas.transform, "DashCooldownText", "대쉬 준비", 18, TextAnchor.LowerLeft,
                new Vector2(20, 60), new Vector2(0, 0), new Vector2(0, 0));
            CreateText(canvas.transform, "SkillCooldownText", "스킬 준비", 18, TextAnchor.LowerLeft,
                new Vector2(20, 30), new Vector2(0, 0), new Vector2(0, 0));

            canvas.AddComponent<UI.GameHUD>();

            Debug.Log("[DimensionRift] 게임 HUD 씬 계층 생성 완료!");
        }

        [MenuItem("DimensionRift/Create Player Prefab")]
        public static void CreatePlayerPrefab()
        {
            // 플레이어 오브젝트
            GameObject player = new GameObject("Player");
            player.tag = "Player";
            player.layer = 6; // Player

            // Rigidbody2D
            Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
            rb.freezeRotation = true;
            rb.gravityScale = 3f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            // Collider
            CapsuleCollider2D col = player.AddComponent<CapsuleCollider2D>();
            col.size = new Vector2(0.8f, 1.6f);
            col.offset = new Vector2(0, 0);

            // 스프라이트 (자식)
            GameObject spriteObj = new GameObject("Sprite");
            spriteObj.transform.SetParent(player.transform);
            spriteObj.transform.localPosition = Vector3.zero;
            SpriteRenderer sr = spriteObj.AddComponent<SpriteRenderer>();
            sr.color = Color.blue; // 임시 색상

            // Ground Check (자식)
            GameObject groundCheck = new GameObject("GroundCheck");
            groundCheck.transform.SetParent(player.transform);
            groundCheck.transform.localPosition = new Vector3(0, -0.85f, 0);

            // Weapon Holder (자식)
            GameObject weaponHolder = new GameObject("WeaponHolder");
            weaponHolder.transform.SetParent(player.transform);
            weaponHolder.transform.localPosition = new Vector3(0.5f, 0, 0);

            // 스크립트
            player.AddComponent<Player.PlayerController>();
            player.AddComponent<Player.PlayerCombat>();

            Debug.Log("[DimensionRift] 플레이어 프리팹 구조 생성 완료! Prefab으로 저장하세요.");
            Selection.activeGameObject = player;
        }

        #region Helper Methods

        private static GameObject CreateCanvas(string name)
        {
            GameObject canvasObj = new GameObject(name);
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
            canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();

            // EventSystem
            if (GameObject.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                GameObject eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            return canvasObj;
        }

        private static GameObject CreatePanel(Transform parent, string name)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            RectTransform rt = panel.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;

            UnityEngine.UI.Image img = panel.AddComponent<UnityEngine.UI.Image>();
            img.color = new Color(0, 0, 0, 0.5f);

            return panel;
        }

        private static void CreateText(Transform parent, string name, string text, int fontSize,
            TextAnchor alignment, Vector2 position, Vector2? anchorMin = null, Vector2? anchorMax = null)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent, false);
            RectTransform rt = textObj.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin ?? new Vector2(0.5f, 0.5f);
            rt.anchorMax = anchorMax ?? new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = position;
            rt.sizeDelta = new Vector2(300, 50);

            UnityEngine.UI.Text t = textObj.AddComponent<UnityEngine.UI.Text>();
            t.text = text;
            t.fontSize = fontSize;
            t.alignment = alignment;
            t.color = Color.white;
        }

        private static void CreateButton(Transform parent, string name, string label, Vector2 position)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent, false);
            RectTransform rt = btnObj.AddComponent<RectTransform>();
            rt.anchoredPosition = position;
            rt.sizeDelta = new Vector2(200, 50);

            UnityEngine.UI.Image img = btnObj.AddComponent<UnityEngine.UI.Image>();
            img.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

            btnObj.AddComponent<UnityEngine.UI.Button>();

            // 라벨
            GameObject labelObj = new GameObject("Label");
            labelObj.transform.SetParent(btnObj.transform, false);
            RectTransform labelRT = labelObj.AddComponent<RectTransform>();
            labelRT.anchorMin = Vector2.zero;
            labelRT.anchorMax = Vector2.one;
            labelRT.sizeDelta = Vector2.zero;

            UnityEngine.UI.Text t = labelObj.AddComponent<UnityEngine.UI.Text>();
            t.text = label;
            t.fontSize = 24;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
        }

        private static void CreateSlider(Transform parent, string name, string label, Vector2 position)
        {
            CreateText(parent, name + "Label", label, 18, TextAnchor.MiddleLeft,
                position + new Vector2(-100, 0));

            GameObject sliderObj = new GameObject(name);
            sliderObj.transform.SetParent(parent, false);
            RectTransform rt = sliderObj.AddComponent<RectTransform>();
            rt.anchoredPosition = position + new Vector2(50, 0);
            rt.sizeDelta = new Vector2(200, 20);

            UnityEngine.UI.Slider slider = sliderObj.AddComponent<UnityEngine.UI.Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;

            // Background
            GameObject bg = new GameObject("Background");
            bg.transform.SetParent(sliderObj.transform, false);
            RectTransform bgRT = bg.AddComponent<RectTransform>();
            bgRT.anchorMin = Vector2.zero;
            bgRT.anchorMax = Vector2.one;
            bgRT.sizeDelta = Vector2.zero;
            UnityEngine.UI.Image bgImg = bg.AddComponent<UnityEngine.UI.Image>();
            bgImg.color = Color.gray;

            // Fill Area
            GameObject fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(sliderObj.transform, false);
            RectTransform fillRT = fillArea.AddComponent<RectTransform>();
            fillRT.anchorMin = Vector2.zero;
            fillRT.anchorMax = Vector2.one;
            fillRT.sizeDelta = Vector2.zero;

            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform, false);
            UnityEngine.UI.Image fillImg = fill.AddComponent<UnityEngine.UI.Image>();
            fillImg.color = Color.white;
            RectTransform fRT = fill.AddComponent<RectTransform>();
            fRT.anchorMin = Vector2.zero;
            fRT.anchorMax = Vector2.one;
            fRT.sizeDelta = Vector2.zero;

            slider.fillRect = fRT;
        }

        private static void AddTag(string tag)
        {
            SerializedObject tagManager = new SerializedObject(
                AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty tags = tagManager.FindProperty("tags");

            for (int i = 0; i < tags.arraySize; i++)
            {
                if (tags.GetArrayElementAtIndex(i).stringValue == tag)
                    return;
            }

            tags.InsertArrayElementAtIndex(tags.arraySize);
            tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
            tagManager.ApplyModifiedProperties();
        }

        #endregion
    }
}
#endif
