using D2R.Editor.Sandbox;
using D2R.Game.Cameras;
using D2R.Game.Movement;
using NUnit.Framework;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace D2R.Editor.Tests.Sandbox
{
    /// <summary>
    /// Builds the sandbox into a temporary folder, reopens the saved scene from disk and checks
    /// that everything is wired. Reopening matters: it proves references survive serialization.
    /// </summary>
    public sealed class SandboxSceneBuilderTests
    {
        private const string TempFolder = "Assets/_TestTemp";
        private const string ScenePath = TempFolder + "/Sandbox.unity";

        [OneTimeSetUp]
        public void BuildAndReopen()
        {
            SandboxSceneBuilder.Build(ScenePath);
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        [OneTimeTearDown]
        public void CleanUp()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AssetDatabase.DeleteAsset(TempFolder);
        }

        [Test]
        public void Build_SavesSceneAndNavMeshAssets()
        {
            Assert.That(AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath), Is.Not.Null);
            Assert.That(AssetDatabase.LoadAssetAtPath<UnityEngine.AI.NavMeshData>(SandboxSceneBuilder.NavMeshPathFor(ScenePath)), Is.Not.Null);
        }

        [Test]
        public void Build_NavMeshSurfaceReferencesSavedNavMesh()
        {
            var surface = Object.FindAnyObjectByType<NavMeshSurface>();

            Assert.That(surface, Is.Not.Null);
            Assert.That(AssetDatabase.GetAssetPath(surface.navMeshData), Is.EqualTo(SandboxSceneBuilder.NavMeshPathFor(ScenePath)));
        }

        [Test]
        public void Build_ClickToMoveUsesActionsFromControlsAsset()
        {
            var clickToMove = Object.FindAnyObjectByType<ClickToMoveInput>();
            var serialized = new SerializedObject(clickToMove);

            AssertActionReference(serialized, "_moveAction", "Move");
            AssertActionReference(serialized, "_pointAction", "Point");
        }

        [Test]
        public void Build_ClickToMoveReferencesCameraAndMover()
        {
            var clickToMove = Object.FindAnyObjectByType<ClickToMoveInput>();
            var serialized = new SerializedObject(clickToMove);

            Assert.That(serialized.FindProperty("_camera").objectReferenceValue, Is.SameAs(Camera.main));
            Assert.That(serialized.FindProperty("_mover").objectReferenceValue, Is.SameAs(clickToMove.GetComponent<NavMeshMover>()));
        }

        [Test]
        public void Build_CameraFollowsPlayer()
        {
            var follow = Object.FindAnyObjectByType<IsometricCameraFollow>();
            var player = Object.FindAnyObjectByType<NavMeshMover>();

            Assert.That(new SerializedObject(follow).FindProperty("_target").objectReferenceValue, Is.SameAs(player.transform));
        }

        [Test]
        public void Build_SceneHasDirectionalLight()
        {
            var light = Object.FindAnyObjectByType<Light>();

            Assert.That(light, Is.Not.Null);
            Assert.That(light.type, Is.EqualTo(LightType.Directional));
        }

        [Test]
        public void Build_OpenScene_IsTheSavedScene()
        {
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(ScenePath));
        }

        [Test]
        public void DefaultScenePath_IsInsideGitIgnoredGeneratedFolder()
        {
            // The editor's working directory is the Unity project root, where .gitignore lives.
            string gitignore = System.IO.File.ReadAllText(".gitignore");

            Assert.That(SandboxSceneBuilder.DefaultScenePath, Does.StartWith(SandboxSceneBuilder.GeneratedFolder + "/"));
            Assert.That(gitignore, Does.Contain("/[Aa]ssets/_Project/Generated/"), "Generated output must not be committed.");
        }

        private static void AssertActionReference(SerializedObject serialized, string field, string expectedAction)
        {
            var reference = serialized.FindProperty($"{field}.m_Reference").objectReferenceValue as InputActionReference;

            Assert.That(reference, Is.Not.Null, $"{field} should reference an action in the controls asset.");
            Assert.That(AssetDatabase.GetAssetPath(reference), Is.EqualTo(SandboxSceneBuilder.ControlsPath));
            Assert.That(reference.action.name, Is.EqualTo(expectedAction));
        }
    }
}
