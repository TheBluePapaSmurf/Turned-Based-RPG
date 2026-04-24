using UnityEditor;
using UnityEngine;
using Soulcast.Dungeon.Data;

namespace Soulcast.Dungeon.Editor
{
    public class DungeonGeneratorWindow : EditorWindow
    {
        private DungeonGenerator generator;
        private int selectedFloorIndex = 0;
        private int selectedPaintTool = 0;
        private int selectedRoomTemplateIndex = 0;
        private float zoomFactor = 1.5f;
        private bool showGhostStairs = true;
        private bool isDragging = false;
        private bool isPanning = false;
        private Vector2 panOffset = Vector2.zero;
        private Vector2 lastMousePosition;
        private Vector2 toolbarScrollPosition;

        private readonly string[] paintToolNames = new string[]
        {
            "Floor",
            "Entrance",
            "Exit",
            "Boss Room",
            "Treasure",
            "Corridor",
            "Stairs",
            "Erase",
            "Stamp Template"
        };

        private const float BASE_CELL_SIZE = 24f;
        private const float GRID_PADDING = 4f;
        private const float MIN_ZOOM = 0.3f;
        private const float MAX_ZOOM = 8f;
        private const float ZOOM_SPEED = 0.08f;
        private const float TOOLBAR_WIDTH = 220f;

        /// <summary>
        /// Returns the current cell draw size based on continuous zoom factor.
        /// </summary>
        private float CellDrawSize => BASE_CELL_SIZE * zoomFactor;

        [MenuItem("Soulcast/Dungeon Generator")]
        public static void ShowWindow()
        {
            DungeonGeneratorWindow window = GetWindow<DungeonGeneratorWindow>("Dungeon Generator");
            window.minSize = new Vector2(700f, 500f);
            window.Show();
        }

        /// <summary>
        /// Opens the window with a specific DungeonGenerator pre-assigned.
        /// </summary>
        public static void OpenWithGenerator(DungeonGenerator targetGenerator)
        {
            DungeonGeneratorWindow window = GetWindow<DungeonGeneratorWindow>("Dungeon Generator");
            window.minSize = new Vector2(700f, 500f);
            window.generator = targetGenerator;
            window.Show();
            window.Focus();
        }

        private void OnEnable()
        {
            // Try to find a generator in the scene if none is assigned
            if (generator == null)
            {
                generator = FindFirstObjectByType<DungeonGenerator>();
            }

            wantsMouseMove = true;
        }

        private void OnGUI()
        {
            DrawTopBar();

            if (generator == null || generator.dungeonConfig == null)
            {
                EditorGUILayout.HelpBox("Assign a DungeonGenerator with a valid DungeonConfig to begin painting.", MessageType.Warning);
                return;
            }

            DungeonConfig config = generator.dungeonConfig;
            config.InitializeFloors();

            EditorGUILayout.BeginHorizontal();
            DrawToolbarPanel(config);
            DrawGridPanel(config);
            EditorGUILayout.EndHorizontal();

            DrawStatusBar(config);
        }

        // ---------------------------------------------------------------
        //  TOP BAR
        // ---------------------------------------------------------------

        /// <summary>
        /// Draws the top bar with generator reference, grid settings, and action buttons.
        /// </summary>
        private void DrawTopBar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

            EditorGUI.BeginChangeCheck();
            generator = (DungeonGenerator)EditorGUILayout.ObjectField(
                generator, typeof(DungeonGenerator), true, GUILayout.Width(250));
            if (EditorGUI.EndChangeCheck())
            {
                Repaint();
            }

            GUILayout.Space(10);

            if (generator != null && generator.dungeonConfig != null)
            {
                DungeonConfig config = generator.dungeonConfig;

                EditorGUI.BeginChangeCheck();

                GUILayout.Label("W:", EditorStyles.miniLabel, GUILayout.Width(16));
                int newWidth = EditorGUILayout.IntField(config.gridWidth, GUILayout.Width(40));

                GUILayout.Label("H:", EditorStyles.miniLabel, GUILayout.Width(14));
                int newHeight = EditorGUILayout.IntField(config.gridHeight, GUILayout.Width(40));

                GUILayout.Label("Cell:", EditorStyles.miniLabel, GUILayout.Width(26));
                float newCellSize = EditorGUILayout.FloatField(config.cellSize, GUILayout.Width(40));

                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(config, "Resize Dungeon Grid");
                    config.gridWidth = Mathf.Clamp(newWidth, 3, 200);
                    config.gridHeight = Mathf.Clamp(newHeight, 3, 200);
                    config.cellSize = Mathf.Max(0.1f, newCellSize);
                    config.InitializeFloors();
                    EditorUtility.SetDirty(config);
                }
            }

            GUILayout.FlexibleSpace();

            if (generator != null)
            {
                GUI.backgroundColor = new Color(0.3f, 0.85f, 0.3f);
                if (GUILayout.Button("Generate", EditorStyles.toolbarButton, GUILayout.Width(70)))
                {
                    Undo.RegisterFullObjectHierarchyUndo(generator.gameObject, "Generate Dungeon");
                    generator.GenerateDungeon();
                }

                GUI.backgroundColor = new Color(0.9f, 0.35f, 0.35f);
                if (GUILayout.Button("Clear Scene", EditorStyles.toolbarButton, GUILayout.Width(70)))
                {
                    Undo.RegisterFullObjectHierarchyUndo(generator.gameObject, "Clear Dungeon");
                    generator.ClearDungeon();
                }

                GUI.backgroundColor = Color.white;
            }

            EditorGUILayout.EndHorizontal();
        }

        // ---------------------------------------------------------------
        //  LEFT TOOLBAR PANEL
        // ---------------------------------------------------------------

        /// <summary>
        /// Draws the left sidebar with floor selection, paint tools, and legend.
        /// </summary>
        private void DrawToolbarPanel(DungeonConfig config)
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(TOOLBAR_WIDTH));
            toolbarScrollPosition = EditorGUILayout.BeginScrollView(toolbarScrollPosition, GUILayout.Width(TOOLBAR_WIDTH));

            DrawFloorSelector(config);
            EditorGUILayout.Space(8);
            DrawPaintTools();
            EditorGUILayout.Space(8);
            DrawRoomTemplateSelector(config);
            EditorGUILayout.Space(8);
            DrawViewControls();
            EditorGUILayout.Space(8);
            DrawGridActions(config);
            EditorGUILayout.Space(8);
            DrawColorLegend();

            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// Draws the floor selector with add/remove buttons.
        /// </summary>
        private void DrawFloorSelector(DungeonConfig config)
        {
            if (config.floors == null || config.floors.Length == 0)
                return;

            EditorGUILayout.LabelField("Floors", EditorStyles.boldLabel);

            selectedFloorIndex = Mathf.Clamp(selectedFloorIndex, 0, config.floors.Length - 1);

            for (int i = 0; i < config.floors.Length; i++)
            {
                string label = config.floors[i].floorName ?? $"Floor {i + 1}";
                bool isSelected = (selectedFloorIndex == i);

                int stairCount = CountCellTypeOnFloor(config, i, CellType.Stairs);
                if (stairCount > 0)
                {
                    label += $" ({stairCount} stairs)";
                }

                GUIStyle buttonStyle = isSelected ? GetSelectedFloorStyle() : EditorStyles.miniButton;
                if (GUILayout.Button(label, buttonStyle, GUILayout.Height(22)))
                {
                    selectedFloorIndex = i;
                }
            }

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("+ Add", GUILayout.Height(18)))
            {
                Undo.RecordObject(config, "Add Floor");
                config.numberOfFloors++;
                config.InitializeFloors();
                selectedFloorIndex = config.floors.Length - 1;
                EditorUtility.SetDirty(config);
            }

            EditorGUI.BeginDisabledGroup(config.numberOfFloors <= 1);
            if (GUILayout.Button("- Remove", GUILayout.Height(18)))
            {
                Undo.RecordObject(config, "Remove Floor");
                config.numberOfFloors--;
                config.InitializeFloors();
                selectedFloorIndex = Mathf.Clamp(selectedFloorIndex, 0, config.floors.Length - 1);
                EditorUtility.SetDirty(config);
            }
            EditorGUI.EndDisabledGroup();
            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// Creates a highlight style for the currently selected floor button.
        /// </summary>
        private GUIStyle GetSelectedFloorStyle()
        {
            GUIStyle style = new GUIStyle(EditorStyles.miniButton)
            {
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };

            Texture2D bgTexture = new Texture2D(1, 1);
            bgTexture.SetPixel(0, 0, new Color(0.25f, 0.5f, 0.8f, 1f));
            bgTexture.Apply();
            style.normal.background = bgTexture;
            style.hover.background = bgTexture;
            style.active.background = bgTexture;

            return style;
        }

        /// <summary>
        /// Draws the paint tool buttons as a selection grid.
        /// </summary>
        private void DrawPaintTools()
        {
            EditorGUILayout.LabelField("Paint Tools", EditorStyles.boldLabel);
            selectedPaintTool = GUILayout.SelectionGrid(selectedPaintTool, paintToolNames, 2);
        }

        /// <summary>
        /// Draws the room template selector when stamp mode is active.
        /// </summary>
        private void DrawRoomTemplateSelector(DungeonConfig config)
        {
            if (selectedPaintTool != 8)
                return;

            EditorGUILayout.LabelField("Room Template", EditorStyles.boldLabel);

            int totalTemplates = 0;
            if (config.requiredRooms != null) totalTemplates += config.requiredRooms.Length;
            if (config.optionalRooms != null) totalTemplates += config.optionalRooms.Length;

            if (totalTemplates == 0)
            {
                EditorGUILayout.HelpBox("No room templates assigned.", MessageType.Info);
                return;
            }

            string[] templateNames = new string[totalTemplates];
            int nameIndex = 0;

            if (config.requiredRooms != null)
            {
                for (int i = 0; i < config.requiredRooms.Length; i++)
                {
                    DungeonRoomTemplate template = config.requiredRooms[i];
                    templateNames[nameIndex++] = template != null ? $"[R] {template.name}" : $"[R] Empty {i}";
                }
            }
            if (config.optionalRooms != null)
            {
                for (int i = 0; i < config.optionalRooms.Length; i++)
                {
                    DungeonRoomTemplate template = config.optionalRooms[i];
                    templateNames[nameIndex++] = template != null ? $"[O] {template.name}" : $"[O] Empty {i}";
                }
            }

            selectedRoomTemplateIndex = Mathf.Clamp(selectedRoomTemplateIndex, 0, totalTemplates - 1);
            selectedRoomTemplateIndex = EditorGUILayout.Popup(selectedRoomTemplateIndex, templateNames);
        }

        /// <summary>
        /// Draws view controls: zoom display, ghost stairs toggle, and reset view button.
        /// </summary>
        private void DrawViewControls()
        {
            EditorGUILayout.LabelField("View", EditorStyles.boldLabel);

            EditorGUILayout.LabelField($"Zoom: {zoomFactor:F1}x", EditorStyles.miniLabel);
            EditorGUILayout.HelpBox("Scroll wheel to zoom\nMiddle-mouse drag to pan", MessageType.None);

            showGhostStairs = EditorGUILayout.ToggleLeft("Show ghost stairs", showGhostStairs);

            if (GUILayout.Button("Reset View", GUILayout.Height(18)))
            {
                zoomFactor = 1.5f;
                panOffset = Vector2.zero;
                Repaint();
            }
        }

        /// <summary>
        /// Draws the Clear Grid button and related grid actions.
        /// </summary>
        private void DrawGridActions(DungeonConfig config)
        {
            EditorGUILayout.LabelField("Grid Actions", EditorStyles.boldLabel);

            GUI.backgroundColor = new Color(1f, 0.6f, 0.2f);
            if (GUILayout.Button("Clear Grid (Current Floor)", GUILayout.Height(24)))
            {
                ClearCurrentFloorGrid(config);
            }
            GUI.backgroundColor = Color.white;

            GUI.backgroundColor = new Color(1f, 0.3f, 0.3f);
            if (GUILayout.Button("Clear Grid (All Floors)", GUILayout.Height(24)))
            {
                ClearAllFloorsGrid(config);
            }
            GUI.backgroundColor = Color.white;
        }

        /// <summary>
        /// Clears all cells on the currently selected floor.
        /// </summary>
        private void ClearCurrentFloorGrid(DungeonConfig config)
        {
            if (config.floors == null || selectedFloorIndex >= config.floors.Length)
                return;

            Undo.RecordObject(config, "Clear Floor Grid");

            DungeonFloorData floorData = config.floors[selectedFloorIndex];
            for (int i = 0; i < floorData.cells.Length; i++)
            {
                floorData.cells[i].cellType = CellType.Empty;
                floorData.cells[i].hasDecoration = false;
                floorData.cells[i].rotation = 0;
                floorData.cells[i].elevationLevel = 0;
            }

            EditorUtility.SetDirty(config);
            Repaint();
        }

        /// <summary>
        /// Clears all cells on all floors.
        /// </summary>
        private void ClearAllFloorsGrid(DungeonConfig config)
        {
            if (config.floors == null)
                return;

            Undo.RecordObject(config, "Clear All Floors Grid");

            for (int floorIndex = 0; floorIndex < config.floors.Length; floorIndex++)
            {
                DungeonFloorData floorData = config.floors[floorIndex];
                for (int i = 0; i < floorData.cells.Length; i++)
                {
                    floorData.cells[i].cellType = CellType.Empty;
                    floorData.cells[i].hasDecoration = false;
                    floorData.cells[i].rotation = 0;
                    floorData.cells[i].elevationLevel = 0;
                }
            }

            EditorUtility.SetDirty(config);
            Repaint();
        }

        /// <summary>
        /// Draws the color legend for cell types.
        /// </summary>
        private void DrawColorLegend()
        {
            EditorGUILayout.LabelField("Legend", EditorStyles.boldLabel);

            DrawLegendItem("Empty", GetCellColor(CellType.Empty));
            DrawLegendItem("Floor", GetCellColor(CellType.Floor));
            DrawLegendItem("Entrance", GetCellColor(CellType.Entrance));
            DrawLegendItem("Exit", GetCellColor(CellType.Exit));
            DrawLegendItem("Boss Room", GetCellColor(CellType.BossRoom));
            DrawLegendItem("Treasure", GetCellColor(CellType.TreasureRoom));
            DrawLegendItem("Corridor", GetCellColor(CellType.Corridor));
            DrawLegendItem("Stairs", GetCellColor(CellType.Stairs));

            if (showGhostStairs)
            {
                DrawLegendItem("Ghost Stairs", new Color(0.7f, 0.4f, 0.9f, 0.25f));
            }
        }

        /// <summary>
        /// Draws a single legend row with a color swatch and label.
        /// </summary>
        private void DrawLegendItem(string label, Color color)
        {
            EditorGUILayout.BeginHorizontal();
            Rect colorRect = GUILayoutUtility.GetRect(14, 14, GUILayout.Width(14));
            EditorGUI.DrawRect(colorRect, color);
            GUILayout.Label(label, EditorStyles.miniLabel);
            EditorGUILayout.EndHorizontal();
        }

        // ---------------------------------------------------------------
        //  GRID PANEL (right side, zoom + pan, no scrollbars)
        // ---------------------------------------------------------------

        /// <summary>
        /// Draws the grid panel as a clipped viewport with zoom and pan support.
        /// </summary>
        private void DrawGridPanel(DungeonConfig config)
        {
            // Reserve the full remaining area for the grid viewport
            Rect viewportRect = GUILayoutUtility.GetRect(0, 0, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

            // Clip all drawing to the viewport
            GUI.BeginClip(viewportRect);

            float cellSize = CellDrawSize;
            float gridDrawWidth = config.gridWidth * cellSize + GRID_PADDING * 2;
            float gridDrawHeight = config.gridHeight * cellSize + GRID_PADDING * 2;

            // Calculate grid origin (centered in viewport when it fits, otherwise follows pan)
            float gridOriginX = panOffset.x + (viewportRect.width - gridDrawWidth) * 0.5f;
            float gridOriginY = panOffset.y + (viewportRect.height - gridDrawHeight) * 0.5f;
            Rect gridRect = new Rect(gridOriginX, gridOriginY, gridDrawWidth, gridDrawHeight);

            // Dark background for entire viewport
            EditorGUI.DrawRect(new Rect(0, 0, viewportRect.width, viewportRect.height), new Color(0.1f, 0.1f, 0.1f, 1f));

            // Grid background
            EditorGUI.DrawRect(gridRect, new Color(0.15f, 0.15f, 0.15f, 1f));

            // Draw cells
            DungeonFloorData floorData = config.floors[selectedFloorIndex];
            for (int y = 0; y < config.gridHeight; y++)
            {
                for (int x = 0; x < config.gridWidth; x++)
                {
                    Rect cellRect = GetCellRect(gridRect, config, x, y, cellSize);

                    // Skip cells outside visible area for performance
                    if (cellRect.xMax < 0 || cellRect.x > viewportRect.width ||
                        cellRect.yMax < 0 || cellRect.y > viewportRect.height)
                        continue;

                    int cellIndex = y * config.gridWidth + x;
                    DungeonGridCell cell = floorData.cells[cellIndex];

                    EditorGUI.DrawRect(cellRect, GetCellColor(cell.cellType));

                    if (showGhostStairs && cell.cellType == CellType.Empty)
                    {
                        DrawGhostStairIndicator(config, cellRect, x, y);
                    }
                }
            }

            // Grid lines when zoomed in enough
            if (cellSize >= 16f)
            {
                DrawGridLines(gridRect, config, cellSize, viewportRect);
            }

            GUI.EndClip();

            // Handle input (use viewport-local coordinates)
            HandleViewportInput(viewportRect, gridRect, config, floorData, cellSize);
        }

        // ---------------------------------------------------------------
        //  STATUS BAR
        // ---------------------------------------------------------------

        /// <summary>
        /// Draws a status bar at the bottom of the window.
        /// </summary>
        private void DrawStatusBar(DungeonConfig config)
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

            int totalCells = config.gridWidth * config.gridHeight;
            int occupiedCells = CountOccupiedCellsOnFloor(config, selectedFloorIndex);
            string floorName = config.floors[selectedFloorIndex].floorName ?? $"Floor {selectedFloorIndex + 1}";

            GUILayout.Label(
                $"{floorName}  |  Grid: {config.gridWidth} x {config.gridHeight} ({totalCells} cells)  |  Painted: {occupiedCells}  |  Zoom: {zoomFactor:F1}x",
                EditorStyles.miniLabel
            );

            GUILayout.FlexibleSpace();

            GUILayout.Label("LMB: Paint  |  RMB: Erase  |  Scroll: Zoom  |  MMB: Pan", EditorStyles.miniLabel);

            EditorGUILayout.EndHorizontal();
        }

        // ---------------------------------------------------------------
        //  GRID HELPERS
        // ---------------------------------------------------------------

        /// <summary>
        /// Returns the screen rect for a cell at grid coordinates.
        /// </summary>
        private Rect GetCellRect(Rect gridRect, DungeonConfig config, int x, int y, float cellSize)
        {
            return new Rect(
                gridRect.x + GRID_PADDING + x * cellSize,
                gridRect.y + GRID_PADDING + (config.gridHeight - 1 - y) * cellSize,
                cellSize - 1,
                cellSize - 1
            );
        }

        /// <summary>
        /// Draws a ghost stair indicator from other floors.
        /// </summary>
        private void DrawGhostStairIndicator(DungeonConfig config, Rect cellRect, int x, int y)
        {
            for (int floorIndex = 0; floorIndex < config.floors.Length; floorIndex++)
            {
                if (floorIndex == selectedFloorIndex)
                    continue;

                DungeonGridCell otherCell = config.GetCell(floorIndex, x, y);
                if (otherCell != null && otherCell.cellType == CellType.Stairs)
                {
                    Color ghostColor = new Color(0.7f, 0.4f, 0.9f, 0.25f);
                    EditorGUI.DrawRect(cellRect, ghostColor);

                    if (CellDrawSize >= 32f)
                    {
                        GUIStyle ghostLabelStyle = new GUIStyle(EditorStyles.miniLabel)
                        {
                            alignment = TextAnchor.MiddleCenter,
                            fontSize = Mathf.Max(8, (int)(CellDrawSize * 0.3f)),
                            normal = { textColor = new Color(0.9f, 0.7f, 1f, 0.7f) }
                        };
                        GUI.Label(cellRect, $"F{floorIndex + 1}", ghostLabelStyle);
                    }

                    break;
                }
            }
        }

        /// <summary>
        /// Draws grid lines, clipped to the visible viewport for performance.
        /// </summary>
        private void DrawGridLines(Rect gridRect, DungeonConfig config, float cellSize, Rect viewportRect)
        {
            Color lineColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);

            for (int x = 0; x <= config.gridWidth; x++)
            {
                float lineX = gridRect.x + GRID_PADDING + x * cellSize - 0.5f;
                if (lineX < -1 || lineX > viewportRect.width + 1) continue;

                EditorGUI.DrawRect(new Rect(lineX, gridRect.y + GRID_PADDING, 1, config.gridHeight * cellSize), lineColor);
            }

            for (int y = 0; y <= config.gridHeight; y++)
            {
                float lineY = gridRect.y + GRID_PADDING + y * cellSize - 0.5f;
                if (lineY < -1 || lineY > viewportRect.height + 1) continue;

                EditorGUI.DrawRect(new Rect(gridRect.x + GRID_PADDING, lineY, config.gridWidth * cellSize, 1), lineColor);
            }
        }

        // ---------------------------------------------------------------
        //  INPUT HANDLING (zoom, pan, paint)
        // ---------------------------------------------------------------

        /// <summary>
        /// Handles all mouse input in the grid viewport: zoom, pan, and paint.
        /// </summary>
        private void HandleViewportInput(Rect viewportRect, Rect gridRect, DungeonConfig config, DungeonFloorData floorData, float cellSize)
        {
            Event currentEvent = Event.current;

            // Convert mouse position to viewport-local coordinates
            Vector2 localMouse = currentEvent.mousePosition - viewportRect.position;
            bool isInsideViewport = viewportRect.Contains(currentEvent.mousePosition);

            // -- Scroll wheel zoom (zoom toward mouse cursor) --
            if (currentEvent.type == EventType.ScrollWheel && isInsideViewport)
            {
                float oldZoom = zoomFactor;
                float zoomDelta = -currentEvent.delta.y * ZOOM_SPEED;
                zoomFactor = Mathf.Clamp(zoomFactor + zoomDelta * zoomFactor, MIN_ZOOM, MAX_ZOOM);

                // Adjust pan so the point under the cursor stays in place
                float zoomRatio = zoomFactor / oldZoom;
                Vector2 viewportCenter = new Vector2(viewportRect.width * 0.5f, viewportRect.height * 0.5f);
                Vector2 mouseRelativeToCenter = localMouse - viewportCenter;
                panOffset = (panOffset + mouseRelativeToCenter) * zoomRatio - mouseRelativeToCenter;

                currentEvent.Use();
                Repaint();
                return;
            }

            // -- Middle mouse button panning --
            if (currentEvent.type == EventType.MouseDown && currentEvent.button == 2 && isInsideViewport)
            {
                isPanning = true;
                lastMousePosition = currentEvent.mousePosition;
                currentEvent.Use();
                return;
            }

            if (currentEvent.type == EventType.MouseDrag && isPanning && currentEvent.button == 2)
            {
                Vector2 delta = currentEvent.mousePosition - lastMousePosition;
                panOffset += delta;
                lastMousePosition = currentEvent.mousePosition;
                currentEvent.Use();
                Repaint();
                return;
            }

            if (currentEvent.type == EventType.MouseUp && currentEvent.button == 2)
            {
                isPanning = false;
                currentEvent.Use();
                return;
            }

            // -- Left/Right mouse button painting --
            // gridRect is in viewport-local space, so compare with localMouse
            bool isLeftButton = currentEvent.button == 0;
            bool isRightButton = currentEvent.button == 1;

            if (currentEvent.type == EventType.MouseDown && isInsideViewport && (isLeftButton || isRightButton))
            {
                isDragging = true;
                HandleCellPaint(gridRect, config, floorData, localMouse, isRightButton, cellSize);
                currentEvent.Use();
            }
            else if (currentEvent.type == EventType.MouseDrag && isDragging && isInsideViewport && (isLeftButton || isRightButton))
            {
                HandleCellPaint(gridRect, config, floorData, localMouse, isRightButton, cellSize);
                currentEvent.Use();
            }
            else if (currentEvent.type == EventType.MouseUp && (isLeftButton || isRightButton))
            {
                isDragging = false;
            }
        }

        /// <summary>
        /// Paints or erases a cell at the mouse position.
        /// </summary>
        private void HandleCellPaint(Rect gridRect, DungeonConfig config, DungeonFloorData floorData, Vector2 mousePosition, bool isErasing, float cellSize)
        {
            float relativeX = mousePosition.x - gridRect.x - GRID_PADDING;
            float relativeY = mousePosition.y - gridRect.y - GRID_PADDING;

            int gridX = Mathf.FloorToInt(relativeX / cellSize);
            int gridY = config.gridHeight - 1 - Mathf.FloorToInt(relativeY / cellSize);

            if (gridX < 0 || gridX >= config.gridWidth || gridY < 0 || gridY >= config.gridHeight)
                return;

            // Stamp mode
            if (!isErasing && selectedPaintTool == 8)
            {
                StampRoomTemplate(config, floorData, gridX, gridY);
                return;
            }

            int cellIndex = gridY * config.gridWidth + gridX;

            Undo.RecordObject(config, "Paint Dungeon Cell");

            if (isErasing || selectedPaintTool == 7)
            {
                floorData.cells[cellIndex].cellType = CellType.Empty;
            }
            else
            {
                CellType paintType = GetCellTypeFromTool(selectedPaintTool);
                floorData.cells[cellIndex].cellType = paintType;

                // Auto-add floor when painting stairs
                if (paintType == CellType.Stairs)
                {
                    int nextFloorIndex = selectedFloorIndex + 1;
                    if (nextFloorIndex >= config.numberOfFloors)
                    {
                        config.numberOfFloors = nextFloorIndex + 1;
                        config.InitializeFloors();
                        Debug.Log($"[DungeonGenerator] Auto-added Floor {nextFloorIndex + 1} for stairs connection.");
                    }
                }
            }

            EditorUtility.SetDirty(config);
            Repaint();
        }

        /// <summary>
        /// Stamps a room template onto the grid.
        /// </summary>
        private void StampRoomTemplate(DungeonConfig config, DungeonFloorData floorData, int startX, int startY)
        {
            DungeonRoomTemplate template = GetSelectedRoomTemplate(config);
            if (template == null)
                return;

            Undo.RecordObject(config, "Stamp Room Template");

            CellType stampType = template.GetCellType();

            for (int templateY = 0; templateY < template.height; templateY++)
            {
                for (int templateX = 0; templateX < template.width; templateX++)
                {
                    if (!template.GetCell(templateX, templateY))
                        continue;

                    int worldX = startX + templateX;
                    int worldY = startY + templateY;

                    if (worldX < 0 || worldX >= config.gridWidth || worldY < 0 || worldY >= config.gridHeight)
                        continue;

                    int cellIndex = worldY * config.gridWidth + worldX;
                    floorData.cells[cellIndex].cellType = stampType;
                }
            }

            EditorUtility.SetDirty(config);
            Repaint();
        }

        /// <summary>
        /// Returns the selected room template from the dropdown index.
        /// </summary>
        private DungeonRoomTemplate GetSelectedRoomTemplate(DungeonConfig config)
        {
            int currentIndex = 0;

            if (config.requiredRooms != null)
            {
                if (selectedRoomTemplateIndex < currentIndex + config.requiredRooms.Length)
                    return config.requiredRooms[selectedRoomTemplateIndex - currentIndex];
                currentIndex += config.requiredRooms.Length;
            }

            if (config.optionalRooms != null)
            {
                int optionalIndex = selectedRoomTemplateIndex - currentIndex;
                if (optionalIndex >= 0 && optionalIndex < config.optionalRooms.Length)
                    return config.optionalRooms[optionalIndex];
            }

            return null;
        }

        // ---------------------------------------------------------------
        //  UTILITIES
        // ---------------------------------------------------------------

        /// <summary>
        /// Returns the display color for a given cell type.
        /// </summary>
        private Color GetCellColor(CellType cellType)
        {
            return cellType switch
            {
                CellType.Empty => new Color(0.2f, 0.2f, 0.2f, 1f),
                CellType.Floor => new Color(0.3f, 0.7f, 0.3f, 1f),
                CellType.Entrance => new Color(0.3f, 0.5f, 0.9f, 1f),
                CellType.Exit => new Color(0.2f, 0.8f, 0.9f, 1f),
                CellType.BossRoom => new Color(0.9f, 0.2f, 0.2f, 1f),
                CellType.TreasureRoom => new Color(0.9f, 0.8f, 0.1f, 1f),
                CellType.Corridor => new Color(0.6f, 0.6f, 0.4f, 1f),
                CellType.Stairs => new Color(0.7f, 0.4f, 0.9f, 1f),
                _ => Color.magenta
            };
        }

        /// <summary>
        /// Maps paint tool index to CellType.
        /// </summary>
        private CellType GetCellTypeFromTool(int toolIndex)
        {
            return toolIndex switch
            {
                0 => CellType.Floor,
                1 => CellType.Entrance,
                2 => CellType.Exit,
                3 => CellType.BossRoom,
                4 => CellType.TreasureRoom,
                5 => CellType.Corridor,
                6 => CellType.Stairs,
                _ => CellType.Floor
            };
        }

        /// <summary>
        /// Counts occupied (non-empty) cells on a specific floor.
        /// </summary>
        private int CountOccupiedCellsOnFloor(DungeonConfig config, int floorIndex)
        {
            if (config.floors == null || floorIndex >= config.floors.Length)
                return 0;

            DungeonFloorData floor = config.floors[floorIndex];
            int count = 0;
            for (int i = 0; i < floor.cells.Length; i++)
            {
                if (floor.cells[i] != null && floor.cells[i].IsOccupied())
                    count++;
            }
            return count;
        }

        /// <summary>
        /// Counts cells of a specific type on a floor.
        /// </summary>
        private int CountCellTypeOnFloor(DungeonConfig config, int floorIndex, CellType type)
        {
            if (config.floors == null || floorIndex >= config.floors.Length)
                return 0;

            DungeonFloorData floor = config.floors[floorIndex];
            int count = 0;
            for (int i = 0; i < floor.cells.Length; i++)
            {
                if (floor.cells[i] != null && floor.cells[i].cellType == type)
                    count++;
            }
            return count;
        }
    }
}
