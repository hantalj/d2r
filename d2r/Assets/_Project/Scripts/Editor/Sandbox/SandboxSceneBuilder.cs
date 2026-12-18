using System;
using System.IO;
using System.Linq;
using D2R.Game.Sandbox;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace D2R.Editor.Sandbox
{
    /// <summary>
    /// Editor menu that builds the Sandbox scene from <see cref="SandboxWorld"/> and saves it,
    /// together with its baked NavMesh, so it can be opened and played.
    /// </summary>
    /// <remarks>
    /// Output goes to <see cref="GeneratedFolder"/>, which is git-ignored: the scene is fully
    /// reproducible from code, and each rebuild assigns new object IDs, so committing it would
    /// only add noisy diffs. Run the menu after cloning or after changing <see cref="SandboxWorld"/>.
    /// </remarks>
    public static class SandboxSceneBuilder
    {
        /// <summary>Git-ignored folder for assets generated from code.</summary>
        public const string GeneratedFolder = "Assets/_Project/Generated";

        public const string DefaultScenePath = GeneratedFolder + "/Sandbox.unity";
        public const string ControlsPath = "Assets/_Project/Input/GameplayControls.inputactions";

        private const string MoveActionPath = "Gameplay/Move";
        private const string PointActionPath = "Gameplay/Point";

        [MenuItem("D2R/Build Sandbox Scene")]
        private static void BuildFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            Build(DefaultScenePath);
            Debug.Log($"Sandbox scene built at {DefaultScenePath}. Press Play and left-click to move.");
        }

        /// <summary>
        /// Creates a new scene with the sandbox world and saves it to <paramref name="scenePath"/>.
        /// The NavMesh is saved next to it as <c>&lt;SceneName&gt;/NavMesh.asset</c>.
        /// Existing files at those paths are overwritten.
        /// </summary>
        public static Scene Build(string scenePath)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateSun();
            SandboxWorld world = SandboxWorld.Create(
                new InputActionProperty(LoadActionReference(MoveActionPath)),
                new InputActionProperty(LoadActionReference(PointActionPath)));

            SaveNavMesh(world.Root.GetComponent<NavMeshSurface>(), NavMeshPathFor(scenePath));

            if (!EditorSceneManager.SaveScene(scene, scenePath))
            {
                throw new InvalidOperationException($"Failed to save scene to {scenePath}.");
            }

            return scene;
        }

        /// <summary>Path where <see cref="Build"/> stores the NavMesh for <paramref name="scenePath"/>.</summary>
        public static string NavMeshPathFor(string scenePath)
        {
            string folder = Path.GetDirectoryName(scenePath).Replace('\\', '/');
            string sceneName = Path.GetFileNameWithoutExtension(scenePath);
            return $"{folder}/{sceneName}/NavMesh.asset";
        }

        private static void CreateSun()
        {
            var sun = new GameObject("Sun");
            var light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        // The .inputactions importer creates one InputActionReference sub-asset per action.
        // Referencing those (instead of copying the actions) keeps the scene linked to the asset,
        // so rebinding keys in the asset later updates the scene automatically.
        private static InputActionReference LoadActionReference(string actionPath)
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(ControlsPath);
            if (asset == null)
            {
                throw new InvalidOperationException($"Input actions asset not found at {ControlsPath}.");
            }

            InputAction action = asset.FindAction(actionPath, throwIfNotFound: true);
            InputActionReference reference = AssetDatabase.LoadAllAssetsAtPath(ControlsPath)
                .OfType<InputActionReference>()
                .FirstOrDefault(r => r.action != null && r.action.id == action.id);

            if (reference == null)
            {
                throw new InvalidOperationException($"No InputActionReference for '{actionPath}' in {ControlsPath}.");
            }

            return reference;
        }

        // NavMesh data baked in the editor lives only in memory until saved as an asset;
        // without this the scene would load with an empty NavMesh.
        private static void SaveNavMesh(NavMeshSurface surface, string navMeshPath)
        {
            EnsureFolderExists(Path.GetDirectoryName(navMeshPath));
            AssetDatabase.DeleteAsset(navMeshPath);
            AssetDatabase.CreateAsset(surface.navMeshData, navMeshPath);
        }

        // Folders must be created through the AssetDatabase; one made with System.IO
        // is invisible to it until the next refresh.
        private static void EnsureFolderExists(string folder)
        {
            folder = folder.Replace('\\', '/');
            if (AssetDatabase.IsValidFolder(folder))
            {
                return;
            }

            string parent = Path.GetDirectoryName(folder).Replace('\\', '/');
            EnsureFolderExists(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
        }
    }
}
