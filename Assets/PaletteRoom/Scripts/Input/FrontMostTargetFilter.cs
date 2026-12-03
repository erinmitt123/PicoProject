using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Filtering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace PaletteRoom
{
    /// <summary>
    /// Orders a gaze ray's candidates front to back. Eye tracking is accurate to a degree or two, so looking
    /// at a small piece (a vase, a pillow, a chair in front of a sofa) often puts the ray just beside it and
    /// onto the bigger piece behind; XRI then always picks the piece the ray hits directly. Here every
    /// piece inside the cone is ranked by how near it comes to the eye along the ray, so the piece in front
    /// wins. Only set on hands that <see cref="GazePinch"/> is steering.
    /// </summary>
    public class FrontMostTargetFilter : IXRTargetFilter
    {
        readonly Transform m_Origin;
        readonly List<(IXRInteractable target, float depth)> m_Ranked = new List<(IXRInteractable, float)>();

        public FrontMostTargetFilter(Transform origin) => m_Origin = origin;

        public bool canProcess => m_Origin != null;

        public void Link(IXRInteractor interactor) { }

        public void Unlink(IXRInteractor interactor) { }

        public void Process(IXRInteractor interactor, List<IXRInteractable> targets, List<IXRInteractable> results)
        {
            results.Clear();
            m_Ranked.Clear();
            var origin = m_Origin.position;
            var direction = m_Origin.forward;
            foreach (var target in targets)
            {
                if (target == null || ContainsTarget(target))
                    continue;
                m_Ranked.Add((target, Depth(target, origin, direction)));
            }
            m_Ranked.Sort((a, b) => a.depth.CompareTo(b.depth));
            foreach (var (target, _) in m_Ranked)
                results.Add(target);
        }

        bool ContainsTarget(IXRInteractable target)
        {
            foreach (var (t, _) in m_Ranked)
                if (ReferenceEquals(t, target))
                    return true;
            return false;
        }

        /// <summary>
        /// How far along the ray the piece is: where the ray enters it if the ray hits it, otherwise where it
        /// comes nearest the ray. A small piece the ray just grazes then ranks ahead of the piece the ray
        /// lands on behind it.
        /// </summary>
        static float Depth(IXRInteractable target, Vector3 origin, Vector3 direction)
        {
            float best = float.MaxValue;
            var ray = new Ray(origin, direction);
            foreach (var collider in target.colliders)
            {
                if (collider == null || !collider.enabled || !collider.gameObject.activeInHierarchy)
                    continue;
                if (collider.Raycast(ray, out var hit, 1000f))
                {
                    best = Mathf.Min(best, hit.distance);
                    continue;
                }
                // Walk from the point on the ray level with the collider's centre to the collider's nearest
                // point, twice, which settles close to the part of the piece nearest the ray.
                float along = Mathf.Max(0f, Vector3.Dot(collider.bounds.center - origin, direction));
                for (int i = 0; i < 2; i++)
                {
                    var nearest = NearestPoint(collider, origin + direction * along);
                    along = Mathf.Max(0f, Vector3.Dot(nearest - origin, direction));
                }
                best = Mathf.Min(best, along);
            }
            return best;
        }

        /// <summary>Physics can only find the nearest point on convex colliders; others use their bounds.</summary>
        static Vector3 NearestPoint(Collider collider, Vector3 point) =>
            collider is MeshCollider mesh && !mesh.convex ? collider.bounds.ClosestPoint(point) : collider.ClosestPoint(point);
    }
}
