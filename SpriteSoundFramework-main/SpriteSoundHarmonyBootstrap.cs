// 1.4.2: Daggerfall.Harmony owns loading Harmony. This class owns only SSF startup.
// The supported provider creates an active SubModule in Init and clears patches
// synchronously in SubModule.Start. IsReady is not set by that provider, so waiting
// on its IsReady would never finish. Instead, require its active component BEFORE
// yielding one frame. Unity runs Start before that component's first Update; the
// next coroutine continuation is after the active component's Start opportunity.
// This contract must be reviewed if the provider changes to asynchronous cleanup.
using System;
using System.Collections;
using DaggerfallWorkshop.Game.Utility.ModSupport;
using UnityEngine;

namespace SpriteSoundFramework
{
    public sealed class SpriteSoundHarmonyBootstrap : MonoBehaviour
    {
        public const string DependencyName = "daggerfall.harmony";
        private static SpriteSoundHarmonyBootstrap instance;
        private Mod owner;
        private bool ownsSession;
        private bool enteredPatchHelper;
        public static bool IsRunning { get { return instance != null; } }

        public void Configure(Mod mod)
        {
            owner = mod;
            instance = this;
            ownsSession = true;
        }

        // Keep this class free of Harmony types. Missing dependencies should reach
        // an ordinary error message, not fail while the entry point is being JITed.
        public IEnumerator Start()
        {
            Mod dependency;
            MonoBehaviour provider;
            string error;
            if (!TryProvider(out dependency, out provider, out error))
            {
                Fail(error);
                yield break;
            }

            SpriteSoundLog.Info("[SpriteSound][Harmony] dependency=" + dependency.FileName +
                " modVersion=" + dependency.ModInfo.ModVersion + " stage=waiting-for-Start");
            yield return null;
            if (!StillActive(dependency, provider, out error))
            {
                Fail(error);
                yield break;
            }

            // The separately compiled patch helper is entered only after the
            // dependency checks. Catch assembly-resolution and patch failures here.
            enteredPatchHelper = true;
            bool installed = false;
            try { installed = SpriteSound_NPCFRPatch.Init(dependency); }
            catch (Exception ex) { SpriteSoundLog.Error("[SpriteSound][Harmony] " + ex); }
            if (!installed)
            {
                Fail("Cannot install hooks. Check the preceding error and verify Daggerfall.Harmony.");
                yield break;
            }

            // A second frame catches startup code which clears our hooks after
            // installation. Do not automatically fight another mod by repatching.
            yield return null;
            if (!StillActive(dependency, provider, out error))
            {
                Fail(error);
                yield break;
            }
            bool retained = false;
            try { retained = SpriteSound_NPCFRPatch.VerifyInstalled(); }
            catch (Exception ex) { SpriteSoundLog.Error("[SpriteSound][Harmony] " + ex); }
            if (!retained)
            {
                Fail("SSF hooks did not survive startup. Check for other mods clearing patches.");
                yield break;
            }

            gameObject.AddComponent<SpriteSoundHook>();
            owner.IsReady = true;
            SpriteSoundLog.Info("[SpriteSound][Harmony] stage=ready hooks-retained=true; discovery started.");
        }

        // A component can disappear or be replaced during either frame wait.
        // Check the same mod and component at both boundaries before proceeding.
        private bool StillActive(Mod expected, MonoBehaviour component, out string error)
        {
            Mod current;
            MonoBehaviour active;
            if (!TryProvider(out current, out active, out error)) return false;
            if (ReferenceEquals(current, expected) && active == component) return true;
            error = "Provider changed during startup. Enable one Daggerfall.Harmony and restart.";
            return false;
        }

        private bool TryProvider(out Mod dependency, out MonoBehaviour active, out string error)
        {
            dependency = null;
            active = null;
            try
            {
                if (!TryGetDependency(out dependency, out error)) return false;
                Type type = dependency.GetCompiledType("Daggerfall.Harmony.SubModule");
                if (type == null || !typeof(MonoBehaviour).IsAssignableFrom(type))
                {
                    error = "Missing supported SubModule. Verify the Daggerfall.Harmony package.";
                    return false;
                }
                foreach (var component in UnityEngine.Object.FindObjectsOfType(type))
                {
                    var candidate = component as MonoBehaviour;
                    if (candidate == null || !candidate.isActiveAndEnabled) continue;
                    if (active != null)
                    {
                        error = "Multiple active Harmony providers. Enable just one and restart.";
                        return false;
                    }
                    active = candidate;
                }
                if (active != null) return true;
                error = "Harmony component inactive. Enable the provider before SSF and restart.";
            }
            catch (Exception ex)
            {
                error = "Cannot inspect provider. Verify dependency files. " + ex.Message;
            }
            return false;
        }

        private bool TryGetDependency(out Mod dependency, out string error)
        {
            dependency = null;
            error = null;
            if (owner == null || ModManager.Instance == null)
            {
                error = "DFU mod startup context unavailable. Restart DFU and verify the mod list.";
                return false;
            }
            // GetMod(string) searches the display title. DFU dependencies instead
            // use FileName (without .dfmod); mirror that exact matching rule.
            foreach (var mod in ModManager.Instance.GetAllMods())
            {
                if (mod == null || !mod.Enabled || mod.FileName != DependencyName) continue;
                if (dependency != null)
                {
                    error = "Multiple enabled daggerfall.harmony mods. Keep one provider enabled.";
                    return false;
                }
                dependency = mod;
            }
            if (dependency == null || !dependency.Enabled)
            {
                error = "Install and enable daggerfall.harmony.dfmod before Reverberated.";
                return false;
            }
            if (dependency.LoadPriority >= owner.LoadPriority)
            {
                error = "Place daggerfall.harmony above Reverberated in the load order.";
                return false;
            }
            Version version;
            if (!Version.TryParse(dependency.ModInfo.ModVersion, out version) ||
                version < new Version(2, 4, 2, 2))
            {
                error = "Use Daggerfall.Harmony 2.4.2.2 or later; its loaded library is checked separately.";
                return false;
            }
            return true;
        }

        private void Fail(string reason)
        {
            if (owner != null) owner.IsReady = false;
            // Errors remain visible in Unity's normal log with SSF logging off.
            SpriteSoundLog.Error("[SpriteSound][Harmony] startup failed: " + reason);
            if (enteredPatchHelper) ReleaseHooks();
        }

        // Avoid asking the runtime to resolve any Harmony code on an early
        // dependency failure. Only a startup that reached Init can own hooks.
        private void ReleaseHooks()
        {
            enteredPatchHelper = false;
            try { SpriteSound_NPCFRPatch.Shutdown(); }
            catch (Exception ex) { SpriteSoundLog.Error("[SpriteSound][Harmony] cleanup failed. Restart DFU. " + ex); }
        }

        private void OnDestroy()
        {
            if (!ownsSession) return;
            if (enteredPatchHelper) ReleaseHooks();
            if (owner != null) owner.IsReady = false;
            if (instance == this) instance = null;
            SpriteSoundLog.EndSession();
        }
    }
}
