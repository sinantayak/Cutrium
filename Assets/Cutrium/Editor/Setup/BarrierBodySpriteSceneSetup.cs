using System;
using Cutrium.Presentation.Theme;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Cutrium.Editor.Setup
{
    /// Wires the artist-authored barrier_body.png into the live theme's
    /// single BarrierBodySprite (replacing the earlier generated
    /// placeholder sprite) and refreshes the running scene's
    /// ThemePresenter so the change is visible without touching barrier
    /// gameplay, prefabs, or scene geometry. The barrier renders as one
    /// stretched body sprite only -- no separate end-cap art.
    internal static class BarrierBodySpriteSceneSetup
    {
        private const string ScenePath =
            "Assets/Cutrium/Scenes/VerticalSlice.unity";
        private const string CleanupThemePath =
            "Assets/Cutrium/Content/Themes/CleanupPrototype.asset";
        private const string BodyPath =
            "Assets/Cutrium/Content/Gui/barrier_body.png";

        [MenuItem("Cutrium/Setup/Apply Barrier Body Sprite")]
        public static void Apply()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                throw new InvalidOperationException(
                    "Exit Play Mode before applying the barrier body sprite.");
            }

            Sprite bodySprite = FrontEndSceneSetup.EnsureUiSprite(BodyPath);

            ThemeDefinition theme = AssetDatabase
                .LoadAssetAtPath<ThemeDefinition>(CleanupThemePath);
            if (theme == null)
            {
                throw new InvalidOperationException(
                    $"Theme asset '{CleanupThemePath}' is missing. Run the " +
                    "Milestone 5 theme pipeline setup first.");
            }

            theme.ConfigureBarrierBodySpriteForSetup(bodySprite);
            EditorUtility.SetDirty(theme);
            AssetDatabase.SaveAssets();

            Scene scene = EditorSceneManager.OpenScene(
                ScenePath,
                OpenSceneMode.Single);
            GameObject root = FindRoot(scene, "VerticalSliceRoot");
            ThemePresenter presenter = root
                .GetComponentInChildren<ThemePresenter>(true);
            if (presenter == null)
            {
                throw new InvalidOperationException(
                    "VerticalSliceRoot has no ThemePresenter to refresh.");
            }

            // ApplyNow() re-runs the exact same theme-resolution path used
            // every time Play Mode starts, so the barrier presenter's body
            // picks up the new sprite without any separate, ad-hoc
            // visual-refresh logic here.
            presenter.ApplyNow();
            EditorUtility.SetDirty(presenter);

            Validate(presenter, bodySprite);

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                throw new InvalidOperationException(
                    "Unity could not save the barrier body sprite scene "
                    + "refresh.");
            }

            AssetDatabase.SaveAssets();
            Debug.Log(
                "Barrier body sprite applied: growing and completed "
                + "barriers now stretch the authored barrier_body art in "
                + "place of the generated placeholder sprite.");
        }

        private static void Validate(
            ThemePresenter presenter,
            Sprite bodySprite)
        {
            if (presenter.Current.Barrier.BodySprite != bodySprite)
            {
                throw new InvalidOperationException(
                    "ThemePresenter did not pick up the new barrier body "
                    + "sprite.");
            }

            if (presenter.Current.Capture.CompletedBarrierSprite
                != bodySprite)
            {
                throw new InvalidOperationException(
                    "CaptureBoardPresenter did not pick up the new "
                    + "barrier body sprite.");
            }
        }

        private static GameObject FindRoot(Scene scene, string name)
        {
            foreach (GameObject candidate in scene.GetRootGameObjects())
            {
                if (candidate.name == name)
                {
                    return candidate;
                }
            }

            throw new InvalidOperationException(
                $"Scene root '{name}' was not found.");
        }
    }
}
