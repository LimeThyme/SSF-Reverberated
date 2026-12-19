// 1.4.2: replace the loose-DLL loader and reflective Harmony calls with the
// library supplied by daggerfall.harmony. Billboard identity postfixes below
// retain 1.4.1 behavior; changing who loads Harmony must not change sound keys.
using UnityEngine;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Linq;
using System;
using DaggerfallWorkshop;
using DaggerfallWorkshop.Game.Utility.ModSupport;
using HarmonyLib;

namespace SpriteSoundFramework
{
    public static class SpriteSound_NPCFRPatch
    {
        private const string HarmonyPatchId = "com.spritesound.npcfr_fix";
        private static Harmony harmonyInstance;
        private static readonly Dictionary<MethodInfo, MethodInfo> installedTargets = new Dictionary<MethodInfo, MethodInfo>();

        // Check what the runtime already bound. Two copies can print the same
        // name and version yet own different types. A list position or file path
        // cannot tell us whether our patches use the provider's copy.
        internal static bool CheckBinding(Type ssf, Type providerBase, Assembly[] loaded)
        {
            const string tag = "[SpriteSound][Harmony] ";
            Assembly library = ssf.Assembly;
            Assembly provider = providerBase == null ? null : providerBase.Assembly;
            bool sameType = ReferenceEquals(ssf, providerBase);
            bool sameAssembly = ReferenceEquals(library, provider);
            var name = library.GetName();

            // Numbers are local to this startup. Reserve #1 for the SSF binding,
            // then number distinct objects even if their full names are identical.
            var copies = new List<Assembly> { library };
            if (provider != null && !sameAssembly) copies.Add(provider);
            foreach (Assembly item in loaded)
                if (item.GetName().Name == "0Harmony" &&
                    !copies.Any(other => ReferenceEquals(item, other)))
                    copies.Add(item);

            string providerId = provider == null ? "missing" : sameAssembly ? "#1" : "#2";
            string details = "ssf=#1 providerBase=" + providerId +
                " sameType=" + sameType + " sameAssembly=" + sameAssembly +
                " assemblies=" + string.Join(" | ", copies.Select((a, i) =>
                    "#" + (i + 1) + " " + a.FullName).ToArray());

            string error = null;
            if (provider == null)
                error = "HarmonyRef or its base type is missing. Check the Daggerfall.Harmony package.";
            else if (name.Name != "0Harmony" || name.Version != new Version(2, 4, 2, 0))
                error = "SSF requires 0Harmony 2.4.2.0. Check the provider version and conflicting copies.";
            else if (!sameType || !sameAssembly)
                error = "Different Harmony bindings. Load one provider first and isolate competing mods.";

            if (error != null)
            {
                SpriteSoundLog.Error(tag + "binding=rejected " + error + " " + details);
                return false;
            }

            SpriteSoundLog.Info(tag + "library=" + library.FullName);
            string decision = tag + "binding=accepted extras=" + (copies.Count - 1) + " " + details;
            // Called once before patching. A warning is useful even with file
            // logging off. Success still depends on the two hook checks below.
            if (copies.Count > 1)
                SpriteSoundLog.Warning(decision + " Shared binding verified. Continuing to hook checks.");
            else
                SpriteSoundLog.Info(decision);
            return true;
        }

        // NoInlining keeps Harmony binding out of the dependency-free bootstrap's
        // early checks. No file lookup, Assembly.LoadFrom, or loose-DLL fallback is
        // allowed here: that would silently restore the old conflicting setup.
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool Init(Mod dependency)
        {
            if (harmonyInstance != null) return VerifyInstalled();
            try
            {
                Type providerRef = dependency.GetCompiledType("Daggerfall.Harmony.HarmonyRef");
                if (!CheckBinding(typeof(Harmony), providerRef == null ? null : providerRef.BaseType,
                    AppDomain.CurrentDomain.GetAssemblies()))
                    return false;
                harmonyInstance = new Harmony(HarmonyPatchId);

                // Vanilla cleanup is essential: it prevents a pooled billboard
                // retaining a replacement sprite's key after becoming vanilla.
                MethodInfo vanilla = typeof(DaggerfallBillboard).GetMethod("SetMaterial",
                    new Type[] { typeof(int), typeof(int), typeof(int) });
                if (vanilla == null)
                    throw new MissingMethodException("DaggerfallBillboard.SetMaterial(int,int,int)");
                PatchTarget(vanilla, nameof(Postfix_SetMaterial_Vanilla));

                // NPCFR remains optional. Absence is expected in a vanilla setup;
                // an installed but incompatible signature is a separate warning.
                Type replacement = FindType("FlatReplacer.ReplacementBillboard");
                if (replacement == null)
                    SpriteSoundLog.Info("[SpriteSound][Harmony] NPCFR=absent (optional)");
                else
                {
                    MethodInfo target = replacement.GetMethod("SetMaterial", new Type[] {
                        typeof(string), typeof(Vector2), typeof(Texture2D[]),
                        typeof(int), typeof(int), typeof(bool) });
                    if (target == null)
                        SpriteSoundLog.Warning("[SpriteSound][Harmony] NPCFR=unsupported-signature; replacement identity hook unavailable. Check Flat Replacer version.");
                    else
                        PatchTarget(target, nameof(Postfix_SetMaterial_NPCFR));
                }
                if (VerifyInstalled()) return true;
                SpriteSoundLog.Error("[SpriteSound][Harmony] Expected SSF postfix missing. Check competing patches.");
                Shutdown();
                return false;
            }
            catch (Exception ex)
            {
                SpriteSoundLog.Error("[SpriteSound][Harmony] Installation failed. Check the target signature and mod versions. " + ex);
                Shutdown();
                return false;
            }
        }

        private static void PatchTarget(MethodInfo target, string postfixName)
        {
            MethodInfo postfix = typeof(SpriteSound_NPCFRPatch).GetMethod(postfixName);
            harmonyInstance.Patch(target, postfix: new HarmonyMethod(postfix));
            installedTargets.Add(target, postfix);
            SpriteSoundLog.Info("[SpriteSound][Harmony] patched=" + target.DeclaringType.FullName + "." + target.Name);
        }

        // Check ownership AND the expected postfix, not merely whether someone
        // patched this method. Called once after installation and again one frame
        // later. This is not a promise that another mod cannot remove it afterward.
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool VerifyInstalled()
        {
            if (harmonyInstance == null || installedTargets.Count == 0) return false;
            foreach (var target in installedTargets)
            {
                var info = Harmony.GetPatchInfo(target.Key);
                if (info == null || !info.Postfixes.Any(p => p.owner == HarmonyPatchId &&
                    p.PatchMethod == target.Value))
                    return false;
            }
            return true;
        }

        // Never call a global UnpatchAll. Rollback/shutdown removes only our owner
        // ID, leaving every other mod's hooks intact. Also supports fresh Editor runs.
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void Shutdown()
        {
            try
            {
                if (harmonyInstance != null) harmonyInstance.UnpatchAll(HarmonyPatchId);
            }
            finally
            {
                installedTargets.Clear();
                harmonyInstance = null;
            }
        }

        // Search loaded assemblies for a named runtime type.
        // The optional mod may live in a different assembly. A missing type simply prevents
        // that target from being patched during this initialization pass.
        static Type FindType(string fullName)
        {
            Type t = Type.GetType(fullName);
            if (t != null)
                return t;
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                t = asm.GetType(fullName);
                if (t != null)
                    return t;
            }

            return null;
        }

        // Save the replacement texture prefix as a persistent sound identity.
        // Reuse the existing identity component if present; update it for the new material.
        public static void Postfix_SetMaterial_NPCFR(MonoBehaviour __instance, string namePrefix)
        {
            if (__instance == null || string.IsNullOrEmpty(namePrefix))
                return;
            var identity = __instance.gameObject.GetComponent<SpriteSoundIdentity>();
            if (identity == null)
                identity = __instance.gameObject.AddComponent<SpriteSoundIdentity>();
            identity.SoundKey = namePrefix;
        }

        // Schedule removal of a stale custom identity when vanilla material is assigned.
        // Unity Destroy is deferred until later in the frame; this is not an immediate
        // component removal. The tested cleanup behavior is preserved.
        public static void Postfix_SetMaterial_Vanilla(MonoBehaviour __instance)
        {
            if (__instance == null)
                return;
            var identity = __instance.gameObject.GetComponent<SpriteSoundIdentity>();
            if (identity != null)
            {
                UnityEngine.Object.Destroy(identity);
            }
        }
    }
}

