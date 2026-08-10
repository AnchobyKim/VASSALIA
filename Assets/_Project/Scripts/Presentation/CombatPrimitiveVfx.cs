using System.Collections;
using Vassalia.Combat;
using Vassalia.Content;
using UnityEngine;

namespace Vassalia.Presentation
{
    public sealed class CombatPrimitiveVfx : MonoBehaviour
    {
        public void Play(CombatVisualEvent visualEvent, UnitView source, UnitView target)
        {
            if (source == null || target == null) return;
            if (visualEvent.Kind == CombatVisualEventKind.Status)
            {
                StartCoroutine(StatusBurst(target.transform.position, visualEvent.EffectType));
                return;
            }
            if (visualEvent.Kind == CombatVisualEventKind.Shield)
            {
                StartCoroutine(ShieldShell(target.transform.position));
                return;
            }
            if (visualEvent.Kind == CombatVisualEventKind.Heal)
            {
                StartCoroutine(HealPulse(target.transform.position));
                return;
            }
            if (visualEvent.Kind == CombatVisualEventKind.Control)
            {
                StartCoroutine(ControlCage(target.transform.position, visualEvent.EffectType));
                return;
            }
            var color = visualEvent.DamageType == DamageType.Magic
                ? new Color(0.20f, 0.55f, 1f, 0.90f)
                : new Color(1f, 0.72f, 0.22f, 0.90f);
            if (visualEvent.Kind == CombatVisualEventKind.BasicMelee)
                StartCoroutine(SwingWeapon(source.transform, target.transform.position, color));
            else if (visualEvent.Kind == CombatVisualEventKind.BasicProjectile)
                StartCoroutine(FlyProjectile(source.transform.position, target.transform.position, color, 0.25f, 0.15f));
            else PlaySkill(visualEvent.Delivery, source.transform.position, target.transform.position, color);
        }

        // REQ-DEMO-028 / AC-DEMO-028-STATUS-001: default-primitive status language.
        private IEnumerator StatusBurst(Vector3 center, CombatEffectType? effect)
        {
            var type = effect ?? CombatEffectType.Mark;
            if (type == CombatEffectType.Mark || type == CombatEffectType.CommandMark)
            {
                yield return RingPulse("PrimitiveMarkRing", center, new Color(1f, .05f, .85f, .9f), .8f);
                yield break;
            }

            var color = type == CombatEffectType.Burn ? new Color(1f, .28f, .02f, .92f) :
                type == CombatEffectType.Poison || type == CombatEffectType.HealingReduction ? new Color(.2f, 1f, .18f, .9f) :
                type == CombatEffectType.Bleed ? new Color(.85f, .03f, .04f, .92f) : new Color(.8f, .2f, 1f, .9f);
            var bubbles = new GameObject[6];
            for (var i = 0; i < bubbles.Length; i++)
            {
                bubbles[i] = GameObject.CreatePrimitive(type == CombatEffectType.Burn ? PrimitiveType.Capsule : PrimitiveType.Sphere);
                bubbles[i].name = type == CombatEffectType.Burn ? "PrimitiveBurnFlame" :
                    type == CombatEffectType.Poison ? "PrimitivePoisonBubble" : "PrimitiveStatusDroplet";
                bubbles[i].transform.SetParent(transform, false);
                bubbles[i].transform.position = center + new Vector3(Mathf.Cos(i * Mathf.PI / 3f) * .34f, .15f, Mathf.Sin(i * Mathf.PI / 3f) * .34f);
                bubbles[i].transform.localScale = Vector3.one * (.10f + i % 2 * .04f);
                StripCollider(bubbles[i]);
                bubbles[i].GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(color, .82f);
            }
            for (var elapsed = 0f; elapsed < .9f; elapsed += Time.deltaTime)
            {
                for (var i = 0; i < bubbles.Length; i++)
                    bubbles[i].transform.position += Vector3.up * Time.deltaTime * (.45f + i * .06f);
                yield return null;
            }
            foreach (var bubble in bubbles) Destroy(bubble);
        }

        private IEnumerator ShieldShell(Vector3 center)
        {
            var shell = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            shell.name = "PrimitiveShieldShell";
            shell.transform.SetParent(transform, false);
            shell.transform.position = center + Vector3.up * .7f;
            shell.transform.localScale = Vector3.one * .9f;
            StripCollider(shell);
            shell.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(new Color(.08f, .9f, 1f, .32f), .55f);
            yield return FadeScale(shell, .75f, 1.35f);
        }

        private IEnumerator HealPulse(Vector3 center)
        {
            yield return RingPulse("PrimitiveHealPulse", center, new Color(.15f, 1f, .25f, .88f), .65f);
        }

        private IEnumerator RingPulse(string name, Vector3 center, Color color, float duration)
        {
            var ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name = name;
            ring.transform.SetParent(transform, false);
            ring.transform.position = center + Vector3.up * .08f;
            ring.transform.localScale = new Vector3(.28f, .025f, .28f);
            StripCollider(ring);
            ring.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(color, .75f);
            yield return FadeScale(ring, duration, 4.2f);
        }

        private IEnumerator ControlCage(Vector3 center, CombatEffectType? effect)
        {
            var color = effect == CombatEffectType.Stun ? new Color(1f, .92f, .12f, .9f) :
                effect == CombatEffectType.Freeze ? new Color(.25f, .75f, 1f, .9f) : new Color(.7f, .25f, 1f, .9f);
            var bars = new GameObject[4];
            for (var i = 0; i < bars.Length; i++)
            {
                bars[i] = GameObject.CreatePrimitive(PrimitiveType.Cube);
                bars[i].name = "PrimitiveControlCage";
                bars[i].transform.SetParent(transform, false);
                bars[i].transform.position = center + new Vector3(i < 2 ? (i == 0 ? -.42f : .42f) : 0f, .7f,
                    i >= 2 ? (i == 2 ? -.42f : .42f) : 0f);
                bars[i].transform.localScale = new Vector3(.07f, 1.25f, .07f);
                StripCollider(bars[i]);
                bars[i].GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(color, .75f);
            }
            yield return new WaitForSeconds(.75f);
            foreach (var bar in bars) Destroy(bar);
        }

        private void PlaySkill(SkillDelivery delivery, Vector3 source, Vector3 target, Color color)
        {
            switch (delivery)
            {
                case SkillDelivery.Projectile: StartCoroutine(FlyProjectile(source, target, color, 0.34f, 0.28f)); break;
                case SkillDelivery.Line: StartCoroutine(LineFlash(source, target, color)); break;
                case SkillDelivery.Area: StartCoroutine(AreaPulse(target, color)); break;
                case SkillDelivery.Charge: StartCoroutine(ChargeTrail(source, target, color)); break;
                default: StartCoroutine(DirectSlash(target, color)); break;
            }
        }

        private IEnumerator SwingWeapon(Transform owner, Vector3 target, Color color)
        {
            var pivot = new GameObject("PrimitiveMeleeSwing").transform;
            pivot.SetParent(owner, false);
            pivot.localPosition = new Vector3(0f, 0.75f, 0f);
            pivot.LookAt(new Vector3(target.x, pivot.position.y, target.z));
            var weapon = GameObject.CreatePrimitive(PrimitiveType.Cube);
            weapon.transform.SetParent(pivot, false);
            weapon.transform.localPosition = new Vector3(0.38f, 0f, 0.34f);
            weapon.transform.localScale = new Vector3(0.12f, 0.12f, 0.82f);
            StripCollider(weapon);
            weapon.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(color, 0.65f);
            for (var elapsed = 0f; elapsed < 0.22f; elapsed += Time.deltaTime)
            {
                pivot.localRotation = Quaternion.Euler(0f, Mathf.Lerp(-70f, 70f, elapsed / 0.22f), 0f);
                yield return null;
            }
            Destroy(pivot.gameObject);
        }

        private IEnumerator FlyProjectile(Vector3 from, Vector3 to, Color color, float duration, float size)
        {
            var projectile = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            projectile.name = "PrimitiveProjectile";
            projectile.transform.SetParent(transform, false);
            projectile.transform.localScale = Vector3.one * size;
            StripCollider(projectile);
            projectile.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(color, 0.85f);
            from += Vector3.up * 0.75f;
            to += Vector3.up * 0.75f;
            for (var elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
            {
                var t = Mathf.Clamp01(elapsed / duration);
                projectile.transform.position = Vector3.Lerp(from, to, t) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * 0.3f);
                yield return null;
            }
            Destroy(projectile);
        }

        private IEnumerator LineFlash(Vector3 from, Vector3 to, Color color)
        {
            yield return FadeScale(CreateBeam("PrimitiveSkillLine", from, to, color, 0.12f), 0.24f, 1.8f);
        }

        private IEnumerator ChargeTrail(Vector3 from, Vector3 to, Color color)
        {
            yield return FadeScale(CreateBeam("PrimitiveChargeTrail", from, to, color, 0.24f), 0.30f, 1.35f);
        }

        private IEnumerator AreaPulse(Vector3 center, Color color)
        {
            var pulse = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pulse.name = "PrimitiveAreaPulse";
            pulse.transform.SetParent(transform, false);
            pulse.transform.position = center + Vector3.up * 0.14f;
            pulse.transform.localScale = new Vector3(0.25f, 0.035f, 0.25f);
            StripCollider(pulse);
            pulse.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(color, 0.85f);
            yield return FadeScale(pulse, 0.38f, 10f);
        }

        private IEnumerator DirectSlash(Vector3 center, Color color)
        {
            var slash = GameObject.CreatePrimitive(PrimitiveType.Cube);
            slash.name = "PrimitiveDirectSlash";
            slash.transform.SetParent(transform, false);
            slash.transform.position = center + Vector3.up * 0.75f;
            slash.transform.rotation = Quaternion.Euler(0f, 0f, 42f);
            slash.transform.localScale = new Vector3(0.10f, 1.1f, 0.18f);
            StripCollider(slash);
            slash.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(color, 0.8f);
            yield return FadeScale(slash, 0.22f, 1.8f);
        }

        private GameObject CreateBeam(string name, Vector3 from, Vector3 to, Color color, float width)
        {
            var beam = GameObject.CreatePrimitive(PrimitiveType.Cube);
            beam.name = name;
            beam.transform.SetParent(transform, false);
            from += Vector3.up * 0.65f;
            to += Vector3.up * 0.65f;
            beam.transform.position = (from + to) * 0.5f;
            beam.transform.LookAt(to);
            beam.transform.localScale = new Vector3(width, width, Vector3.Distance(from, to));
            StripCollider(beam);
            beam.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Create(color, 0.82f);
            return beam;
        }

        private IEnumerator FadeScale(GameObject target, float duration, float scaleMultiplier)
        {
            var start = target.transform.localScale;
            for (var elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
            {
                target.transform.localScale = Vector3.Lerp(start, start * scaleMultiplier, elapsed / duration);
                yield return null;
            }
            Destroy(target);
        }

        private static void StripCollider(GameObject gameObject)
        {
            var collider = gameObject.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
        }
    }
}
