using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ThunderRoad;

namespace HemaAI
{
    // Body-anchored training panel, not head-locked: parented to the player's own
    // root transform (which turns more slowly than head look direction during combat,
    // since torso/hip orientation lags behind quick head glances) rather than the
    // camera. A panel parented directly to the camera can never be "revealed by
    // turning your head" - it moves rigidly with the head, so its position in your
    // view never changes no matter which way you look. Anchoring to the body instead
    // means: while fighting (head roughly aligned with body-forward, looking at an
    // opponent), the panel sits up and to the left, outside the head's current view;
    // glancing up-left with just the head (without turning the body) rotates the
    // head's view frustum away from body-forward and toward the panel, bringing it
    // into view. The panel is billboarded toward the camera every frame (see
    // UpdateBillboard) so it's always legible once it does come into view, regardless
    // of which direction the body is currently facing.
    public class HemaTrainingHud
    {
        private readonly string _modFolderPath;
        private readonly Dictionary<string, Sprite> _spriteCache = new Dictionary<string, Sprite>();

        // Local offset from the player's root transform. Device feedback history:
        //   (-0.35, 1.5, 0.25) -> sat at left-shoulder height, too far to the side.
        //   (-0.15, 1.75, 0.25) -> sat around chin height, hard to read.
        //   (-0.3, 2.0, 0.4)   -> height/side OK, but way too close to read comfortably.
        //   (-0.3, 2.0, 0.75)  -> still too close, and still partly in normal forward view
        //                         instead of requiring a deliberate glance up-left.
        // Pushed hard left, hard up, and further out this round so it sits well outside
        // normal forward gaze and needs an active glance to bring into view.
        private static readonly Vector3 BodyAnchorOffset = new Vector3(-0.6f, 2.4f, 1.0f);

        private GameObject _root;
        private TextMeshProUGUI _styleText;
        private TextMeshProUGUI _counterText;
        private TextMeshProUGUI _moveNameText;
        private TextMeshProUGUI _descriptionText;
        private Image _thumbnailImage;

        private string _currentStyle;
        private HemaMoveTier _currentTier;
        private List<HemaMoveData> _moves;
        private int _moveIndex;
        private float _weaponCheckInterval;
        private readonly HemaWeaponTracker _weaponTracker = new HemaWeaponTracker();

        public HemaTrainingHud(string modFolderPath)
        {
            _modFolderPath = modFolderPath;
        }

        public bool Visible
        {
            get => _root != null && _root.activeSelf;
            set { if (_root != null) _root.SetActive(value); }
        }

        // Exposed so a future pose-detection pass can compare the player's
        // actual swing (PlayerStateTracker.AttackZone) against this target.
        public HemaMoveData? CurrentMove => (_moves != null && _moves.Count > 0) ? _moves[_moveIndex] : (HemaMoveData?)null;

        private bool _firstUpdateLogged;

        public void Update(Creature player, string activeWaveStyle)
        {
            if (!_firstUpdateLogged)
            {
                _firstUpdateLogged = true;
                Debug.Log($"[HemaAI][HUD][CHECKPOINT] Update() first call, player={(player != null ? "present" : "NULL")}");
            }

            if (player == null) return;
            if (_root == null)
            {
                Debug.Log("[HemaAI][HUD][CHECKPOINT] _root is null, calling Build()");
                Build(player);
                Debug.Log($"[HemaAI][HUD][CHECKPOINT] After Build(), _root={( _root != null ? "created" : "STILL NULL")}");
            }
            if (_root == null) return;

            UpdateBillboard(player);

            _weaponCheckInterval -= Time.deltaTime;
            if (_weaponCheckInterval > 0f) return;
            _weaponCheckInterval = 0.5f;

            _weaponTracker.Update();

            // Prefer the style tied to the active HEMA wave (the container that spawned
            // the enemy you're actually sparring) over whatever's in your hand, so drills
            // stay matched to the wave you picked from the wave book rather than flipping
            // every time you grab an unrelated prop. Falls back to held-item detection
            // until a HEMA wave has spawned at least one enemy this session.
            string style = !string.IsNullOrEmpty(activeWaveStyle) ? activeWaveStyle : _weaponTracker.GetHeldStyle();
            HemaMoveTier tier = HemaMoveCurriculum.TierForRating(HemaAIMod.hemaRating);
            if (style == _currentStyle && tier == _currentTier) return;

            Debug.Log($"[HemaAI][HUD][CHECKPOINT] Style/tier changed: '{_currentStyle}'/{_currentTier} -> '{style}'/{tier}");
            _currentStyle = style;
            _currentTier = tier;
            _moves = HemaMoveCurriculum.GetMoves(style, tier);
            Debug.Log($"[HemaAI][HUD][CHECKPOINT] Loaded {_moves?.Count ?? 0} moves for style='{style}' tier={tier}");
            _moveIndex = 0;
            Refresh();
        }

        public void Destroy()
        {
            if (_root != null) Object.Destroy(_root);
            _root = null;
        }

        // Keeps the panel legible once it comes into view, regardless of which way the
        // body is currently facing. Recomputes WORLD position every frame from the
        // player's current position/rotation instead of relying on Unity's parent-child
        // transform (localPosition under a parent), because BUG FOUND ON DEVICE
        // (2026-07-15): the panel showed up only ~2 inches from the face despite a
        // BodyAnchorOffset.z of 1.0 (meant to be 1 full meter away) - the avatar root
        // this was parented to apparently has a non-1 lossyScale (common for VR height
        // scaling), which silently scaled down localPosition along with everything else
        // parented to it. Applying rotation only (not scale) to the offset here guarantees
        // real-world-meters distance regardless of the player's avatar scale. Only
        // rotation was corrected here before; now position is too.
        private void UpdateBillboard(Creature player)
        {
            Transform headTransform = (Player.local != null && Player.local.head != null && Player.local.head.cam != null)
                ? Player.local.head.cam.transform
                : (Camera.main != null ? Camera.main.transform : null);
            if (headTransform == null) return;

            _root.transform.position = player.transform.position + player.transform.rotation * BodyAnchorOffset;

            Vector3 toHead = headTransform.position - _root.transform.position;
            if (toHead.sqrMagnitude < 0.0001f) return;
            _root.transform.rotation = Quaternion.LookRotation(-toHead, Vector3.up);
        }

        private void Next()
        {
            Debug.Log($"[HemaAI][HUD][Button] Next pressed (moves={_moves?.Count ?? 0})");
            if (_moves == null || _moves.Count == 0) return;
            _moveIndex = (_moveIndex + 1) % _moves.Count;
            UpdateMoveDisplay();
        }

        private void Prev()
        {
            Debug.Log($"[HemaAI][HUD][Button] Prev pressed (moves={_moves?.Count ?? 0})");
            if (_moves == null || _moves.Count == 0) return;
            _moveIndex = (_moveIndex - 1 + _moves.Count) % _moves.Count;
            UpdateMoveDisplay();
        }

        private void Refresh()
        {
            _styleText.text = string.IsNullOrEmpty(_currentStyle)
                ? "NO WEAPON"
                : $"{_currentStyle.Replace('_', ' ').ToUpperInvariant()} - {_currentTier.ToString().ToUpperInvariant()}";
            UpdateMoveDisplay();
        }

        private void UpdateMoveDisplay()
        {
            if (_moves == null || _moves.Count == 0)
            {
                _counterText.text = string.Empty;
                _moveNameText.text = "Draw a weapon to begin";
                _descriptionText.text = string.Empty;
                SetThumbnail(null);
                return;
            }

            HemaMoveData move = _moves[_moveIndex];
            _counterText.text = $"Move {_moveIndex + 1}/{_moves.Count}";
            _moveNameText.text = string.IsNullOrEmpty(move.originalTerm)
                ? move.name
                : $"{move.name} ({move.originalTerm})";
            _descriptionText.text = move.description;
            SetThumbnail(LoadSprite(move.imageFile));
        }

        private void SetThumbnail(Sprite sprite)
        {
            if (_thumbnailImage == null) return;
            _thumbnailImage.sprite = sprite;
            _thumbnailImage.gameObject.SetActive(sprite != null);
            Debug.Log($"[HemaAI][HUD][CHECKPOINT] SetThumbnail: sprite={(sprite != null)}, activeSelf={_thumbnailImage.gameObject.activeSelf}, activeInHierarchy={_thumbnailImage.gameObject.activeInHierarchy}, color={_thumbnailImage.color}, enabled={_thumbnailImage.enabled}");
        }

        // Loads a manuscript thumbnail from <mod folder>/Images/<relativePath>.
        // Read straight off disk (no Resources/Addressables) since the mod ships
        // as a plain folder pushed to the device alongside the JSON catalogs.
        private Sprite LoadSprite(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath) || string.IsNullOrEmpty(_modFolderPath)) return null;
            if (_spriteCache.TryGetValue(relativePath, out Sprite cached)) return cached;

            string fullPath = Path.Combine(_modFolderPath, "Images", relativePath);
            Sprite sprite = null;
            bool exists = File.Exists(fullPath);
            Debug.Log($"[HemaAI][HUD][CHECKPOINT] LoadSprite '{relativePath}' -> {fullPath} (exists={exists})");
            if (exists)
            {
                byte[] fileBytes = File.ReadAllBytes(fullPath);
                Debug.Log($"[HemaAI][HUD][CHECKPOINT] Read {fileBytes.Length} bytes from '{relativePath}'");
                var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                bool decoded = texture.LoadImage(fileBytes);
                Debug.Log($"[HemaAI][HUD][CHECKPOINT] LoadImage decoded={decoded}, texture size={texture.width}x{texture.height} for '{relativePath}'");
                if (decoded && texture.width > 0 && texture.height > 0)
                    sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
                Debug.Log($"[HemaAI][HUD][CHECKPOINT] LoadImage result for '{relativePath}': {(sprite != null ? $"OK sprite.rect={sprite.rect}" : "FAILED to decode or zero-size texture")}");
            }

            _spriteCache[relativePath] = sprite;
            return sprite;
        }

        // UI construction (runtime-built, no prefab/asset bundle needed)

        private void Build(Creature player)
        {
            // Body-anchored, not head-locked - see the class comment for why. Parented
            // to the player Creature's own root transform, which we already have a
            // verified-working reference to (it's the same Creature passed into every
            // Update() call throughout the mod).
            Debug.Log($"[HemaAI][HUD][CHECKPOINT] Build() ENTER, bodyRoot={(player != null ? player.name : "NULL")}, modFolderPath={_modFolderPath ?? "NULL"}");
            if (player == null)
            {
                Debug.Log("[HemaAI][HUD][CHECKPOINT] Build() aborted - no player transform available yet, will retry next Update()");
                return;
            }

            // Deliberately NOT parented to player.transform. BUG FOUND ON DEVICE
            // (2026-07-15): parenting under the avatar root and using localPosition made
            // the panel appear only ~2 inches from the face despite a 1-meter offset - the
            // avatar root has a non-1 lossyScale (VR height scaling) that silently scaled
            // localPosition down along with it. Left as a standalone top-level object;
            // UpdateBillboard() sets its world position/rotation every frame directly from
            // the player's current position/rotation instead, which keeps the offset in
            // real-world meters regardless of avatar scale. localScale here IS world scale
            // since there's no parent to inherit from.
            _root = new GameObject("HemaTrainingHud");
            _root.transform.position = player.transform.position + player.transform.rotation * BodyAnchorOffset;
            _root.transform.rotation = Quaternion.identity; // corrected immediately below by UpdateBillboard()
            _root.transform.localScale = Vector3.one * 0.0025f;

            Canvas canvas = _root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            _root.AddComponent<CanvasScaler>();
            _root.AddComponent<GraphicRaycaster>();

            // Found via device log: EventSystem.current.currentInputModule is a real,
            // custom ThunderRoad.PointerInputModule (not a generic Unity input module) -
            // decoded from the compiled ThunderRoad.dll: it drives clicks via a
            // PhysicsRaycaster + a dedicated uiCamera field, NOT the head-mounted render
            // camera we were previously guessing and assigning to Canvas.worldCamera
            // manually. SetupCanvasWithUICamera(Canvas) is the real, public, intended way
            // to wire a canvas into this system - using it instead of guessing.
            ThunderRoad.PointerInputModule.SetupCanvasWithUICamera(canvas);
            Debug.Log($"[HemaAI][HUD][CHECKPOINT] SetupCanvasWithUICamera called, canvas.worldCamera now={(canvas.worldCamera != null ? canvas.worldCamera.name : "NULL")}");

            // Diagnostic for the button-click investigation: if EventSystem.current is null,
            // Unity's standard UI event pipeline (which Button/GraphicRaycaster both depend
            // on) cannot fire ANY click, anywhere, regardless of what component we use - that
            // would mean the game's laser pointer uses an entirely different, non-EventSystem
            // mechanism, and no amount of collider/component changes on our end would help.
            var eventSystem = UnityEngine.EventSystems.EventSystem.current;
            var allEventSystems = Object.FindObjectsOfType<UnityEngine.EventSystems.EventSystem>();
            Debug.Log($"[HemaAI][HUD][CHECKPOINT] EventSystem.current={(eventSystem != null ? eventSystem.name : "NULL")}, total EventSystems in scene={allEventSystems.Length}, currentInputModule={(eventSystem != null && eventSystem.currentInputModule != null ? eventSystem.currentInputModule.GetType().Name : "NULL")}");

            // Diagnostic: user reports the pointer never registers on this panel at all (not
            // just clicks failing) -- if our buttons' "UI" layer isn't actually in the real
            // PhysicsRaycaster's eventMask, the raycast would never hit our colliders regardless
            // of what component is attached to them. Logging every PhysicsRaycaster in the scene
            // and its mask directly, rather than continuing to assume the layer guess was right.
            var raycasters = Object.FindObjectsOfType<UnityEngine.EventSystems.PhysicsRaycaster>();
            int uiLayer = LayerMask.NameToLayer("UI");
            foreach (var rc in raycasters)
            {
                bool includesUI = (rc.eventMask.value & (1 << uiLayer)) != 0;
                Debug.Log($"[HemaAI][HUD][CHECKPOINT] PhysicsRaycaster on '{rc.gameObject.name}': eventMask={rc.eventMask.value} (binary {System.Convert.ToString(rc.eventMask.value, 2)}), includesUILayer({uiLayer})={includesUI}, camera={(rc.GetComponent<Camera>() != null ? rc.GetComponent<Camera>().name : "NULL")}");
            }
            Debug.Log($"[HemaAI][HUD][CHECKPOINT] Total PhysicsRaycasters found in scene: {raycasters.Length}");

            RectTransform rect = _root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(260f, 400f);

            AddBackground(rect);

            _styleText = AddLabel(rect, "StyleLabel", new Vector2(0f, 185f), 14f, FontStyles.Bold, new Vector2(240f, 20f));
            _counterText = AddLabel(rect, "CounterLabel", new Vector2(0f, 163f), 11f, FontStyles.Normal, new Vector2(240f, 16f));
            _thumbnailImage = AddImage(rect, "Thumbnail", new Vector2(0f, 70f), new Vector2(190f, 150f));
            // Make the move image itself pointable - point at the picture to advance to the
            // next move, not just the separate Prev/Next buttons below it. Same Image +
            // UICustomisableButton pairing on one GameObject that Nexus Mod Manager's own
            // clickable mod-thumbnail cards use (analysis of that mod, reimplemented natively).
            AddImageClickTarget(_thumbnailImage.gameObject, Next);
            _moveNameText = AddLabel(rect, "MoveName", new Vector2(0f, -30f), 16f, FontStyles.Bold, new Vector2(240f, 28f));
            _descriptionText = AddLabel(rect, "Description", new Vector2(0f, -85f), 10f, FontStyles.Normal, new Vector2(240f, 90f));

            AddButton(rect, "PrevButton", new Vector2(-65f, -180f), "<", Prev);
            AddButton(rect, "NextButton", new Vector2(65f, -180f), ">", Next);

            Refresh();
            Debug.Log("[HemaAI][HUD][CHECKPOINT] Build() COMPLETE - panel constructed");
        }

        private static void AddBackground(Transform parent)
        {
            var go = new GameObject("Background", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.55f);
        }

        private static Image AddImage(Transform parent, string name, Vector2 anchoredPos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            Image img = go.GetComponent<Image>();
            img.preserveAspect = true;
            img.color = Color.white;
            go.SetActive(false); // hidden until a move with an image is shown
            return img;
        }

        // Adds pointer-click support directly to an existing Image GameObject (e.g. the move
        // thumbnail), matching Nexus Mod Manager's own clickable-thumbnail pattern: an Image
        // and a UICustomisableButton sitting side by side on the same GameObject, with a
        // BoxCollider sized to the image's own RectTransform for the physics-raycast pointer.
        private static void AddImageClickTarget(GameObject imageGo, UnityEngine.Events.UnityAction onClick)
        {
            RectTransform rt = imageGo.GetComponent<RectTransform>();
            Image img = imageGo.GetComponent<Image>();

            var customButton = imageGo.AddComponent<ThunderRoad.UICustomisableButton>();
            customButton.buttonGraphics = new Graphic[] { img };
            // See AddButton() for why this needs an explicit new UnityEvent() -- confirmed on
            // device this was throwing a NullReferenceException here and silently aborting the
            // rest of Build(), which is why the whole panel stopped rendering past the thumbnail.
            customButton.onPointerClick = new UnityEngine.Events.UnityEvent();
            customButton.onPointerClick.AddListener(onClick);

            customButton.onPointerEnter = new UnityEngine.Events.UnityEvent();
            customButton.onPointerEnter.AddListener(() => Debug.Log("[HemaAI][HUD][Pointer] ENTER 'Thumbnail'"));
            customButton.onPointerExit = new UnityEngine.Events.UnityEvent();
            customButton.onPointerExit.AddListener(() => Debug.Log("[HemaAI][HUD][Pointer] EXIT 'Thumbnail'"));

            BoxCollider collider = imageGo.AddComponent<BoxCollider>();
            collider.size = new Vector3(rt.sizeDelta.x, rt.sizeDelta.y, 20f);
            collider.center = Vector3.zero;
            collider.isTrigger = true;
            imageGo.layer = LayerMask.NameToLayer("UI");
        }

        private static TextMeshProUGUI AddLabel(Transform parent, string name, Vector2 anchoredPos, float fontSize, FontStyles style, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.alignment = TextAlignmentOptions.Center;
            text.color = Color.white;
            text.textWrappingMode = TextWrappingModes.Normal;
            // Practice cues vary in length across styles - shrink to fit rather than clip.
            text.enableAutoSizing = true;
            text.fontSizeMin = fontSize * 0.6f;
            text.fontSizeMax = fontSize;
            return text;
        }

        private static void AddButton(Transform parent, string name, Vector2 anchoredPos, string label, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            Vector2 buttonSize = new Vector2(70f, 34f);
            rt.sizeDelta = buttonSize;

            Image img = go.GetComponent<Image>();
            img.color = new Color(1f, 1f, 1f, 0.15f);

            // Found via analysis of Nexus Mod Manager's UI (Nexus mod, personal-use analysis,
            // not copied): ThunderRoad.UICustomisableButton is the real, first-party component
            // the game's own clickable-image UI (mod thumbnail cards) uses - proper hover/press
            // handling plus built-in haptics and click sound, instead of a generic Unity Button
            // with no VR feedback. The BoxCollider below is still required regardless of button
            // component (confirmed via device testing) since the pointer raycasts physics
            // colliders first, not Unity's GraphicRaycaster.
            var customButton = go.AddComponent<ThunderRoad.UICustomisableButton>();
            customButton.buttonGraphics = new Graphic[] { img };
            // UnityEvent fields on a component only get auto-constructed by Unity's own
            // serialization pass (loading a scene/prefab) -- a component added fresh via
            // AddComponent() on a purely code-created GameObject never goes through that,
            // so onPointerClick is genuinely null here. Confirmed on device: this threw a
            // NullReferenceException that silently aborted the rest of Build(), which is why
            // the whole panel (including Prev/Next) stopped rendering after this point.
            customButton.onPointerClick = new UnityEngine.Events.UnityEvent();
            customButton.onPointerClick.AddListener(onClick);

            // Diagnostic: the earlier "confirmed via user testing" claim below has since been
            // contradicted (user reports the pointer never registers on this panel at all, not
            // just clicks) -- logging hover separately from click tells us whether the pointer's
            // raycast ever reaches this collider in the first place, before assuming anything
            // about the click-handling code specifically.
            customButton.onPointerEnter = new UnityEngine.Events.UnityEvent();
            customButton.onPointerEnter.AddListener(() => Debug.Log($"[HemaAI][HUD][Pointer] ENTER '{name}'"));
            customButton.onPointerExit = new UnityEngine.Events.UnityEvent();
            customButton.onPointerExit.AddListener(() => Debug.Log($"[HemaAI][HUD][Pointer] EXIT '{name}'"));

            // Confirmed via user testing (2026-07-15): GraphicRaycaster alone never receives
            // clicks - this game's VR laser pointer does a *physics* raycast against
            // Colliders first (the classic Unity world-space-canvas VR cursor pattern), then
            // uses GraphicRaycaster only for precise hit-testing within whatever it already
            // physically hit. Without a collider here, the pointer can never detect this
            // button exists at all. Sized to match the button's RectTransform, on the
            // project's built-in "UI" layer (confirmed present in TagManager.asset) since
            // that's almost certainly what the pointer's raycast layer mask targets.
            BoxCollider collider = go.AddComponent<BoxCollider>();
            collider.size = new Vector3(buttonSize.x, buttonSize.y, 20f);
            collider.center = Vector3.zero;
            collider.isTrigger = true;
            go.layer = LayerMask.NameToLayer("UI");
            Debug.Log($"[HemaAI][HUD][CHECKPOINT] Button '{name}' collider added - size={collider.size}, layer={go.layer} ('{LayerMask.LayerToName(go.layer)}'), worldBounds={collider.bounds}");

            var labelGo = new GameObject("Label", typeof(RectTransform));
            labelGo.transform.SetParent(go.transform, false);
            RectTransform labelRt = labelGo.GetComponent<RectTransform>();
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = Vector2.zero;
            labelRt.offsetMax = Vector2.zero;

            TextMeshProUGUI text = labelGo.AddComponent<TextMeshProUGUI>();
            text.text = label;
            text.fontSize = 18f;
            text.alignment = TextAlignmentOptions.Center;
            text.color = Color.white;
        }
    }
}
